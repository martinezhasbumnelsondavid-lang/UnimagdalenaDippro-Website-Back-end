using System.ComponentModel.DataAnnotations;

namespace dippro_website_backEnd.Models
{
    public class FeaturedCompany
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string PeriodName { get; set; } = string.Empty;

        [Required]
        public string CompanyName { get; set; } = string.Empty;

        public string? LogoUrl { get; set; }
    }
}