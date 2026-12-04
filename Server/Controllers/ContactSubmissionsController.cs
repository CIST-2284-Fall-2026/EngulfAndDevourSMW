using Common.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
 
namespace Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContactSubmissionsController : ControllerBase
    {
        private readonly IContactSubmissionDAL dal;
 
        public ContactSubmissionsController(IContactSubmissionDAL dal)
        {
            this.dal = dal;
        }
 
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllAsync()
        {
            var submissions = await this.dal.GetAllSubmissionsAsync();
            return Ok(submissions);
        }
 
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> AddAsync([FromBody] Common.Models.ContactSubmission submission)
        {
            await this.dal.AddSubmissionAsync(submission);
            return Ok();
        }
 
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var submission = await this.dal.GetSubmissionByIdAsync(id);

            if (submission == null)
            {
                return NotFound();
            }

            await this.dal.DeleteSubmissionAsync(submission);

            return Ok();
        }
    }
}