using System.ComponentModel.DataAnnotations;

namespace Common.Models
{
    /// <summary>
    /// Model class for contact us submissions
    /// </summary>
    public class ContactSubmission
    {
        /// <summary>
        /// GUID for the primary key
        /// </summary>
        public Guid Id { get; set; }
        /// <summary>
        /// Name of the person making contact
        /// </summary>
        [Required]
        public string Name { get; set; } = string.Empty;
        /// <summary>
        /// Email of the person making contact
        /// </summary>
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        /// <summary>
        /// Subject of the message
        /// </summary>
        [Required]
        public string Subject { get; set; } = string.Empty;
        /// <summary>
        /// Contents of the message
        /// </summary>
        [Required]
        public string Message { get; set; }= string.Empty;
    }
}