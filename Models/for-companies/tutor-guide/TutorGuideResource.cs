using System.ComponentModel.DataAnnotations;

namespace dippro_website_backEnd.Models
{
    public class TutorGuideResource
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public int ColumnNumber { get; set; } // 1 = Herramientas Pedagógicas, 2 = Seguimiento y Evaluación

        [Required]
        public ResourceType ResourceType { get; set; }

        // Para documentos
        [MaxLength(50)]
        public string? IconName { get; set; }

        [MaxLength(500)]
        public string? FilePath { get; set; }

        // Para videos de YouTube
        [MaxLength(500)]
        public string? VideoUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}


