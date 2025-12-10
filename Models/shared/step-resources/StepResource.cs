using System.ComponentModel.DataAnnotations;

namespace dippro_website_backEnd.Models
{
    public class StepResource
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public StepResourceType ResourceType { get; set; }

        [Required]
        public int StepNumber { get; set; }

        [Required]
        [MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string FileUrl { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? IconName { get; set; } = "FileText";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Solo para PracticasProfesionales
        public virtual StepResourceDetail? Detail { get; set; }
    }
}

