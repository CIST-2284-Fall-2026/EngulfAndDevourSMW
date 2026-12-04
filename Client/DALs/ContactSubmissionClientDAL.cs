using System.Net;
using System.Net.Http.Json;
using Common.Interfaces;
using Common.Models;
 
namespace Client.DALs
{
    // Data Access Layer for the client side Contact Submission Forms
    public class ContactSubmissionClientDAL : IContactSubmissionDAL
    {
        // Injecting httpClient to go to API endpoints
        private readonly HttpClient httpClient;
 
        public ContactSubmissionClientDAL(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }
        // Gets the list of contact submissions
        public async Task<List<ContactSubmission>> GetAllSubmissionsAsync()
        {
            return await this.httpClient.GetFromJsonAsync<List<ContactSubmission>>("api/ContactSubmissions") ?? new List<ContactSubmission>(); // Creates an empty list if null is returned
        }
        // Gets a submission by ID
        public async Task<ContactSubmission?> GetSubmissionByIdAsync(Guid id)
        {
            var response = await this.httpClient.GetAsync($"api/ContactSubmissions/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }
 
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<ContactSubmission>();
        }
        // Adds a submission to the database
        public async Task AddSubmissionAsync(ContactSubmission submission)
        {
            var response = await this.httpClient.PostAsJsonAsync("api/ContactSubmissions", submission);
            response.EnsureSuccessStatusCode();
        }
        // Deletes a submission from the database
        public async Task DeleteSubmissionAsync(ContactSubmission submission)
        {
            var id = submission.Id;
            var response = await this.httpClient.DeleteAsync($"api/ContactSubmissions/{id}");
            response.EnsureSuccessStatusCode();
        }
    }
}