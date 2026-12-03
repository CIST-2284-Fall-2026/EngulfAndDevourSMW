using Common.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Server.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<LineItem> LineItems { get; set; }
    public DbSet<RSComponent> ReserveStudyComponents { get; set; }
    public DbSet<ContactSubmission> ContactSubmissions { get; set; }
    public DbSet<BlogPost> BlogPosts { get; set; }
}
