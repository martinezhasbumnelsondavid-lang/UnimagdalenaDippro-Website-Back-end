using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dippro_website_backEnd.Models
{
    public class ConvocatoriaPasoPostulacion
    {
        public int Id { get; set; }

        [Required]
        public int ConvocatoriaId { get; set; }

        [Required]
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public int Order { get; set; } = 0;
        
        [ForeignKey("ConvocatoriaId")]
        public Convocatoria Convocatoria { get; set; } = null!;
    }
}

