using System.ComponentModel.DataAnnotations;

namespace Common.Models
{
    /// <summary>
    /// Class Representing a Blog Post
    /// </summary>
    public class BlogPost
    {
        /// <summary>
        /// Primary key in the database
        /// </summary>
        public Guid ID { get; set; }
        /// <summary>
        /// Title of the post - required, up to 100 characters
        /// </summary>
        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;
        /// <summary>
        /// Content of the post - required
        /// </summary>
        [Required]
        public string Content { get; set; } = string.Empty;
        /// <summary>
        /// Author of the post - required, up to 100 characters
        /// </summary>
        [Required]
        [StringLength(100)]
        public string Author { get; set; } = string.Empty;
        /// <summary>
        /// Date/Time the post was submitted
        /// </summary>
        public DateTime DatePosted { get; set; }
    }
}