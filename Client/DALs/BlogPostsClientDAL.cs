using System.Net;
using System.Net.Http.Json;
using Common.Interfaces;
using Common.Models;
 
namespace Client.DALs
{
    // Data access layer for client-side blog post page
    public class BlogPostsClientDAL : IBlogPostDAL
    {
        // Injecting the httpClient to check API endpoints
        private readonly HttpClient httpClient;
 
        public BlogPostsClientDAL(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }
        // Gets the list of blog posts from the API endpoint
        public async Task<List<BlogPost>> GetAllAsync()
        {
            return await this.httpClient.GetFromJsonAsync<List<BlogPost>>("api/BlogPosts") ?? new List<BlogPost>(); // If the client returns a null response, an empty list is created
        }
        // Gets a blog post by its ID
        public async Task<BlogPost?> GetByIdAsync(Guid id)
        {
            var response = await this.httpClient.GetAsync($"api/BlogPosts/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }
 
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<BlogPost>();
        }
    }
}