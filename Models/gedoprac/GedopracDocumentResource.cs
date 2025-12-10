using System.ComponentModel.DataAnnotations;

namespace dippro_website_backEnd.Models
{
    public class GedopracDocumentResource
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required]
        [MaxLength(500)]
        public string FileUrl { get; set; } = string.Empty;

        [Required]
        public GedopracCardType CardType { get; set; }
        
        public GedopracDocumentCategory Category { get; set; } = GedopracDocumentCategory.None;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}

