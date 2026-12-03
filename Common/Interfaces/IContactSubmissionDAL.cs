using Common.Models;

namespace Common.Interfaces
{
    /// <summary>
    /// Interface for Contact Submission Data Access Layer
    /// </summary>
    public interface IContactSubmissionDAL
    {
        /// <summary>
        /// Adds a submission to the database
        /// </summary>
        /// <param name="submission"></param>
        /// <returns>Async task</returns>
        Task AddSubmissionAsync(ContactSubmission submission);
        /// <summary>
        /// Returns a list of submissions
        /// </summary>
        /// <returns>Submission</returns>
        Task<List<ContactSubmission>> GetAllSubmissionsAsync();
        /// <summary>
        /// Deletes a submission
        /// </summary>
        /// <param name="submission">Submission to delete</param>
        /// <returns>Async task</returns>
        Task DeleteSubmissionAsync(ContactSubmission submission);
    }
}