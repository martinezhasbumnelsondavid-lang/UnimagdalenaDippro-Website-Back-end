using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dippro_website_backEnd.Models
{
    public class ProgramaRequerido
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public int FacultyId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        [ForeignKey("FacultyId")]
        public Faculty Faculty { get; set; } = null!;
        
        public ICollection<ConvocatoriaProgramaRequerido> ConvocatoriaProgramas { get; set; } = new List<ConvocatoriaProgramaRequerido>();
    }
}

