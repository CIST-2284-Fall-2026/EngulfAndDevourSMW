using Client.DALs;
using Common.Interfaces;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthenticationStateDeserialization();
// Adding HttpClient for API calls
builder.Services.AddScoped(_ => new HttpClient
{
    BaseAddress = new Uri(builder.HostEnvironment.BaseAddress),
});
// Registering Client DALs
builder.Services.AddScoped<IBlogPostDAL, BlogPostsClientDAL>();
builder.Services.AddScoped<IContactSubmissionDAL, ContactSubmissionClientDAL>();

await builder.Build().RunAsync();
