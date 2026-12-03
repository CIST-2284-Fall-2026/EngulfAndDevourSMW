using System.ComponentModel.DataAnnotations;

namespace Common.Models
{
    public class BlogPost
    {
        public Guid ID { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Author { get; set; } = string.Empty;

        public DateTime DatePosted { get; set; }
    }
}