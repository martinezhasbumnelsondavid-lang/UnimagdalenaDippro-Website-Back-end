using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dippro_website_backEnd.Models
{
    public class Statistic
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        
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
        
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
