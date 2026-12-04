using Common.Interfaces;
using Common.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Server.Components;
using Server.Components.Account;
using Server.Data;
using Server.Data.DALs;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents()
    .AddAuthenticationStateSerialization();

// Add API controllers for server-side API endpoints
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    }); 

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = IdentityConstants.ApplicationScheme;
        options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
    })
    .AddIdentityCookies();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddIdentityCore<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = true;
        options.Stores.SchemaVersion = IdentitySchemaVersions.Version3;
    })
    .AddRoles<IdentityRole>() // added this line after adding an admin role
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();
builder.Services.AddTransient<IReserveStudyService, ReserveStudyService>();
builder.Services.AddTransient<IBalanceSheetService, BalanceSheetService>();
builder.Services.AddTransient<ILineItemsDAL, LineItemsDAL>();
builder.Services.AddTransient<IRSComponentsDAL, RSComponentsDAL>();
builder.Services.AddTransient<IContactSubmissionDAL, ContactSubmissionDAL>();
builder.Services.AddTransient<IBlogPostDAL, BlogPostDAL>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(Client._Imports).Assembly);

// For API controllers
app.MapControllers()
    .RequireAuthorization(); // Require authorization for all API endpoints by default. You can override this with [AllowAnonymous] on specific controllers or actions.


// Add additional endpoints required by the Identity /Account Razor components.
app.MapAdditionalIdentityEndpoints();

// Add default admin and roles if they don't exist

using (var scope = app.Services.CreateScope())
{
    // Add roles if they don't exist
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var roleNames = new[] { "Admin" }; // Additional roles can be added later
    foreach (var roleName in roleNames)
    {
        if (!await roleManager.RoleExistsAsync(roleName))
        {
            IdentityRole role = new IdentityRole(roleName);
            await roleManager.CreateAsync(role);
        }
    }

    // Add default admin user if they don't exist
    // This portion differs slightly from the provided function in class. I was troubleshooting and ChatGPT suggested this. 
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    string? email = builder.Configuration["Admin:Email"];
    string? password = builder.Configuration["Admin:Password"];

    if (!string.IsNullOrEmpty(email) && !string.IsNullOrEmpty(password))
    {
        var user = await userManager.FindByEmailAsync(email);

        if (user == null)
        {
            user = new ApplicationUser
            {
                Email = email,
                UserName = email,
                EmailConfirmed = true
            };

            var results = await userManager.CreateAsync(user, password);
            // This check was added because, previously, I coded an invalid password into secrets.json, and it was being rejected. This was happening silently because there was no check on if creating the user succeeded or failed
            if (!results.Succeeded)
            {
                throw new Exception(
                    string.Join("; ", results.Errors.Select(e => e.Description)));
            }
        }

        // Assign the Admin role if the user isn't already in it
        if (!await userManager.IsInRoleAsync(user, "Admin"))
        {
            await userManager.AddToRoleAsync(user, "Admin");
        }
    }
    else
    {
        throw new Exception("Admin email or password is missing from User Secrets.");
    }
}

app.Run();
