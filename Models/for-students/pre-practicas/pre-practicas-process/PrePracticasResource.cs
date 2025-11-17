using System.ComponentModel.DataAnnotations;

namespace dippro_website_backEnd.Models
{
    public class PrePracticasResource
    {
        [Key]
        public int Id { get; set; }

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
    }
}

