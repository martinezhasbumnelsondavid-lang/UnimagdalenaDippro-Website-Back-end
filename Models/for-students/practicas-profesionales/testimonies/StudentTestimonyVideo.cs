using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dippro_website_backEnd.Models
{
    public class StudentTestimonyVideo
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int StudentTestimonyId { get; set; }

        [Required]
        [MaxLength(500)]
        public string VideoUrl { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? VideoThumbnailUrl { get; set; }

        public int Order { get; set; } = 0;

        [ForeignKey("StudentTestimonyId")]
        public StudentTestimony StudentTestimony { get; set; } = null!;
    }
}

