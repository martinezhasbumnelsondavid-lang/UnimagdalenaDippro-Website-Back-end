using System.ComponentModel.DataAnnotations;

namespace dippro_website_backEnd.Models
{
    public class AllyCompany
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? LogoUrl { get; set; }
        
        public int YearsAllied { get; set; }

        [MaxLength(500)]
        public string? WebsiteUrl { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        public ICollection<FeaturedPeriodTopCompany> TopCompanyPeriods { get; set; } = new List<FeaturedPeriodTopCompany>();

        public ICollection<FeaturedPeriodCompany> FeaturedPeriods { get; set; } = new List<FeaturedPeriodCompany>();
    }
}


