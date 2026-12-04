using Common.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
 
namespace Server.Controllers
{
    // API controller for contact submissions
    [ApiController]
    [Route("api/[controller]")]
    public class ContactSubmissionsController : ControllerBase
    {
        // Injecting the DAL
        private readonly IContactSubmissionDAL dal;
        public ContactSubmissionsController(IContactSubmissionDAL dal)
        {
            this.dal = dal;
        }
        // Gets the submissions from the database and provides them at the URL as JSON
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllAsync()
        {
            var submissions = await this.dal.GetAllSubmissionsAsync();
            return Ok(submissions);
        }
        // Adds a submission to the database
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> AddAsync([FromBody] Common.Models.ContactSubmission submission)
        {
            await this.dal.AddSubmissionAsync(submission);
            return Ok();
        }
        // Deletes a submission from the database
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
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