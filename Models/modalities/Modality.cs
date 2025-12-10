using System.ComponentModel.DataAnnotations;

namespace dippro_website_backEnd.Models
{
    public class Modality
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Duration { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        public ModalityType Type { get; set; } = ModalityType.Companies;

        [MaxLength(50)]
        public string Color { get; set; } = "blue";

        [MaxLength(100)]
        public string IconName { get; set; } = "FileText";

        [MaxLength(5000)]
        public string FullDescription { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? FilePath { get; set; }

        public ICollection<ModalityRequirement> Requirements { get; set; } = new List<ModalityRequirement>();
    }
}


