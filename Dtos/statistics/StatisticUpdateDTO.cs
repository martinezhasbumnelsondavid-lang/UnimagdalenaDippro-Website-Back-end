using System.ComponentModel.DataAnnotations;

namespace dippro_website_backEnd.DTOs
{
    public class StatisticUpdateDTO
    {
        [Required]
        [MaxLength(500)]
        public string Value { get; set; } = string.Empty;
        
        [MaxLength(100)]
        public string? DisplayName { get; set; }
    }
}
