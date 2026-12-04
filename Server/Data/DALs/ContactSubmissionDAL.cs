using Common.Interfaces;
using Common.Models;
using Microsoft.EntityFrameworkCore;

namespace Server.Data.DALs
{
    // Contact Submission Data Access Layer, implements IContactSubmissionDAL
    public class ContactSubmissionDAL : IContactSubmissionDAL
    {
        // Injecting database context
        private readonly ApplicationDbContext context;
        public ContactSubmissionDAL(ApplicationDbContext context)
        {
            this.context = context;
        }
        // Adds a submission to the database
        public async Task AddSubmissionAsync(ContactSubmission submission)
        {
            this.context.ContactSubmissions.Add(submission);
            await this.context.SaveChangesAsync();
        }
        // Deletes a submission from the database
        public async Task DeleteSubmissionAsync(ContactSubmission submission)
        {
            this.context.ContactSubmissions.Remove(submission);
            await this.context.SaveChangesAsync();
        }
        // Returns a list of submissions from the database
        public async Task<List<ContactSubmission>> GetAllSubmissionsAsync()
        {
            return await this.context.ContactSubmissions.ToListAsync();
        }
        // Returns a submission matching the porvided GUID
        public async Task<ContactSubmission?> GetSubmissionByIdAsync(Guid id)
        {
            return await this.context.ContactSubmissions.FirstOrDefaultAsync(s => s.Id == id);
        }
    }
}
