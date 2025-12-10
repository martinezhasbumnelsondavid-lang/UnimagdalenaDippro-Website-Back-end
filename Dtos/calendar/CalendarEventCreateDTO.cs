using System.ComponentModel.DataAnnotations;
using dippro_website_backEnd.Models;

namespace dippro_website_backEnd.DTOs
{
    public class CalendarEventCreateDTO
    {
        [Required]
        public CalendarType Type { get; set; }
        
        [Required]
        [Range(1, 31)]
        public int Day { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string Month { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;
        
        [MaxLength(50)]
        public string Color { get; set; } = "teal";
    }
}

