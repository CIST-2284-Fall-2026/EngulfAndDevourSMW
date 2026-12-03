using Common.Interfaces;
using Common.Models;
using Microsoft.EntityFrameworkCore;

namespace Server.Data.DALs
{
    // Data access layer for blog posts - inherits from IBlogPostDAL
    public class BlogPostDAL : IBlogPostDAL
    {
        // Injecting database context
        private readonly ApplicationDbContext context;

        public BlogPostDAL(ApplicationDbContext context) 
        {
            this.context = context;
        }
        // Returns the list of blog posts in descending order
        public async Task<List<BlogPost>> GetAllAsync()
        {
            return await this.context.BlogPosts.OrderByDescending(p => p.DatePosted).ToListAsync();
        }
        // Returns a blog post by id. I was having some issues with it not matching the GUIDs properly, eventually ChatGPT suggested this line, which worked.
        public async Task<BlogPost?> GetByIdAsync(Guid id)
        {
            return await this.context.BlogPosts.AsNoTracking().FirstOrDefaultAsync(p => p.ID.ToString() == id.ToString());
        }
    }
}