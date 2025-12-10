using System.ComponentModel.DataAnnotations;
using dippro_website_backEnd.Models;

namespace dippro_website_backEnd.DTOs
{
    public class AcademicDateCreateDTO
    {
        [Required]
        public CalendarType Type { get; set; }
        
        [Required]
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(100)]
        public string DateValue { get; set; } = string.Empty;
    }
}

