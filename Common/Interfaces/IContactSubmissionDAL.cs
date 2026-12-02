using Common.Models;

namespace Common.Interfaces
{
    public interface IContactSubmissionDAL
    {
        Task AddSubmissionAsync(ContactSubmission submission);
        Task<List<ContactSubmission>> GetAllSubmissionsAsync();
        Task DeleteSubmissionAsync(ContactSubmission submission);
    }
}