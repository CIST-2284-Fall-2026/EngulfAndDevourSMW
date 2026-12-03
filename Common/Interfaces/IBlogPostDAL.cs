using Common.Models;

namespace Common.Interfaces
{
    /// <summary>
    /// Interface for Blog Post Data Access Layer. CRUD not needed per assignemnt, I made it read only
    /// </summary>
    public interface IBlogPostDAL
    {
        /// <summary>
        /// Method to return all blog posts in the database
        /// </summary>
        /// <returns>List of blog post objects</returns>
        Task<List<BlogPost>> GetAllAsync();
        /// <summary>
        /// Method to return one blog post by its GUID
        /// </summary>
        /// <param name="id">GUID of the post</param>
        /// <returns>Blog Post</returns>
        Task<BlogPost?> GetByIdAsync(Guid id);
    }
}