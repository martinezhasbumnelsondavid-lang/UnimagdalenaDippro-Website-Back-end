using System.ComponentModel.DataAnnotations;

namespace dippro_website_backEnd.Models
{
    public class ProfessionalPracticeModality
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public string Duration { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Requirements { get; set; } = string.Empty;

        public string Color { get; set; } = "blue";

        public string IconName { get; set; } = "FileText";

        public string FullDescription { get; set; } = string.Empty;

        public string? FilePath { get; set; }
    }
}