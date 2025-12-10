using System.ComponentModel.DataAnnotations;
using dippro_website_backEnd.Models;

namespace dippro_website_backEnd.DTOs
{
    public class StatisticCreateDTO
    {
        [Required]
        public StatisticType Type { get; set; }
        
        [Required]
        [MaxLength(200)]
        public string Key { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(500)]
        public string Value { get; set; } = string.Empty;
        
        [MaxLength(100)]
        public string? DisplayName { get; set; }
    }
}
