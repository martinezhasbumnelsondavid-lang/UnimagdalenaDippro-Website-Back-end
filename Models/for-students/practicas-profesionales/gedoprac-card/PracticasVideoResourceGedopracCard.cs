using System.ComponentModel.DataAnnotations;

namespace dippro_website_backEnd.Models
{
    public class PracticasVideoResourceGedopracCard
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        public string FileUrl { get; set; } = string.Empty; // enlace embed

        public string? ThumbnailUrl { get; set; }

        public string? Duration { get; set; }

        public long? FileSize { get; set; }
    }
}

