using Common.Models;

namespace Common.Interfaces
{
    public interface IBlogPostDAL
    {
        Task<List<BlogPost>> GetAllAsync();
        Task<BlogPost?> GetByIdAsync(Guid id);
    }
}