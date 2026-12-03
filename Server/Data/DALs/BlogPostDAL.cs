using Common.Interfaces;
using Common.Models;
using Microsoft.EntityFrameworkCore;

namespace Server.Data.DALs
{
    public class BlogPostDAL : IBlogPostDAL
    {
        private readonly ApplicationDbContext context;

        public BlogPostDAL(ApplicationDbContext context) 
        {
            this.context = context;
        }
        public async Task<List<BlogPost>> GetAllAsync()
        {
            return await this.context.BlogPosts.OrderByDescending(p => p.DatePosted).ToListAsync();
        }

        public async Task<BlogPost?> GetByIdAsync(Guid id)
        {
            return await this.context.BlogPosts.AsNoTracking().FirstOrDefaultAsync(p => p.ID.ToString() == id.ToString());
        }
    }
}