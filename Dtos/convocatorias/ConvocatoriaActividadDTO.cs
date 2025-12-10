using System.ComponentModel.DataAnnotations;

namespace dippro_website_backEnd.DTOs
{
    public class ConvocatoriaActividadDTO
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        public int Order { get; set; } = 0;
    }

    public class ConvocatoriaActividadCreateDTO
    {
        [Required]
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        public int Order { get; set; } = 0;
    }
}

