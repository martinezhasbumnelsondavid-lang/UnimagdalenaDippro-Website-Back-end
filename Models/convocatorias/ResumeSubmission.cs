using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dippro_website_backEnd.Models
{
    public class ResumeSubmission
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ConvocatoriaId { get; set; }

        [Required]
        [MaxLength(200)]
        public string StudentName { get; set; } = string.Empty;
        
        [MaxLength(50)]
        public string? StudentCode { get; set; }
        
        [MaxLength(50)]
        public string? IdentificationNumber { get; set; }

        [Required]
        [MaxLength(500)]
        public string ResumeFilePath { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        [ForeignKey("ConvocatoriaId")]
        public Convocatoria Convocatoria { get; set; } = null!;
    }
}

