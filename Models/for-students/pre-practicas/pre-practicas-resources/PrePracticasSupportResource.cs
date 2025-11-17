using System.ComponentModel.DataAnnotations;

namespace dippro_website_backEnd.Models
{
    public class PrePracticasSupportResource
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        public string ResourceType { get; set; } = string.Empty; 

        public string? FileUrl { get; set; }

        public string? ThumbnailUrl { get; set; }

        public string? Duration { get; set; }

        public string? Category { get; set; }

        public long? FileSize { get; set; }
    }
}