using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dippro_website_backEnd.Models
{
    public class ConvocatoriaProgramaRequerido
    {
        public int Id { get; set; }

        [Required]
        public int ConvocatoriaId { get; set; }

        [Required]
        public int ProgramaRequeridoId { get; set; }
        
        [ForeignKey("ConvocatoriaId")]
        public Convocatoria Convocatoria { get; set; } = null!;

        [ForeignKey("ProgramaRequeridoId")]
        public ProgramaRequerido ProgramaRequerido { get; set; } = null!;
    }
}

