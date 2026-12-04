using System.Net;
using System.Net.Http.Json;
using Common.Interfaces;
using Common.Models;
 
namespace Client.DALs
{
    public class ContactSubmissionClientDAL : IContactSubmissionDAL
    {
        private readonly HttpClient httpClient;
 
        public ContactSubmissionClientDAL(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }
 
        public async Task<List<ContactSubmission>> GetAllSubmissionsAsync()
        {
            return await this.httpClient.GetFromJsonAsync<List<ContactSubmission>>("api/ContactSubmissions") ?? new List<ContactSubmission>(); // Creates an empty list if null is returned
        }
 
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
 
        public async Task AddSubmissionAsync(ContactSubmission submission)
        {
            var response = await this.httpClient.PostAsJsonAsync("api/ContactSubmissions", submission);
            response.EnsureSuccessStatusCode();
        }
        public async Task DeleteSubmissionAsync(ContactSubmission submission)
        {
            var id = submission.Id;
            var response = await this.httpClient.DeleteAsync($"api/ContactSubmissions/{id}");
            response.EnsureSuccessStatusCode();
        }
    }
}