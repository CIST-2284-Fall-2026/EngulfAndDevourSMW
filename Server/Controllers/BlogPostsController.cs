using Common.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Server.Controllers
{
    // Api controller for blog posts
    [ApiController]
    [Route("api/[controller]")]
    public class BlogPostsController : ControllerBase
    {
        // Injecting the DAL
        private readonly IBlogPostDAL dal;
 
        public BlogPostsController(IBlogPostDAL dal)
        {
            this.dal = dal;
        }

        // 
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllAsync()
        {
            var posts = await this.dal.GetAllAsync();
            return Ok(posts);
        }
 
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var post = await this.dal.GetByIdAsync(id);
            if (post == null)
            {
                return NotFound();
            }
 
            return Ok(post);
        }
    }
}