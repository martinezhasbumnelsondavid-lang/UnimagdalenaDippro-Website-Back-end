using System.ComponentModel.DataAnnotations;

namespace dippro_website_backEnd.DTOs
{
    public class StudentTestimonyVideoDTO
    {
        public int Id { get; set; }
        public string VideoUrl { get; set; } = string.Empty;
        public string? VideoThumbnailUrl { get; set; }
        public int Order { get; set; }
    }

    public class StudentTestimonyVideoCreateDTO
    {
        [Required]
        [MaxLength(500)]
        public string VideoUrl { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? VideoThumbnailUrl { get; set; }

        public int Order { get; set; } = 0;
    }
}

