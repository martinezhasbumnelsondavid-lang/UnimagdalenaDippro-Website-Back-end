using System.ComponentModel.DataAnnotations;

namespace dippro_website_backEnd.DTOs
{
    public class ConvocatoriaRequirementDTO
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        public int Order { get; set; } = 0;
    }

    public class ConvocatoriaRequirementCreateDTO
    {
        [Required]
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        public int Order { get; set; } = 0;
    }
}

