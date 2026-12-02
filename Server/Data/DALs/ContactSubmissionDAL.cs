using Common.Interfaces;
using Common.Models;
using Microsoft.EntityFrameworkCore;

namespace Server.Data.DALs
{
    public class ContactSubmissionDAL : IContactSubmissionDAL
    {
        private readonly ApplicationDbContext context;
        public ContactSubmissionDAL(ApplicationDbContext context)
        {
            this.context = context;
        }
        public async Task AddSubmissionAsync(ContactSubmission submission)
        {
            this.context.ContactSubmissions.Add(submission);
            await this.context.SaveChangesAsync();
        }

        public async Task DeleteSubmissionAsync(ContactSubmission submission)
        {
            this.context.ContactSubmissions.Remove(submission);
            await this.context.SaveChangesAsync();
        }

        public async Task<List<ContactSubmission>> GetAllSubmissionsAsync()
        {
            return await this.context.ContactSubmissions.ToListAsync();
        }
    }
}
