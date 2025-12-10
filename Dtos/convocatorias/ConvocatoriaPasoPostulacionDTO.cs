using System.ComponentModel.DataAnnotations;

namespace dippro_website_backEnd.DTOs
{
    public class ConvocatoriaPasoPostulacionDTO
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public int Order { get; set; } = 0;
    }

    public class ConvocatoriaPasoPostulacionCreateDTO
    {
        [Required]
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public int Order { get; set; } = 0;
    }
}

