using System.ComponentModel.DataAnnotations;

namespace dippro_website_backEnd.DTOs
{
    public class AcademicDateUpdateDTO
    {
        [Required]
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(100)]
        public string DateValue { get; set; } = string.Empty;
    }
}

