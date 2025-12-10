using System.ComponentModel.DataAnnotations;

namespace dippro_website_backEnd.Models
{
    public class FeaturedPeriod
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public bool IsActive { get; set; } = false;

        public ICollection<FeaturedPeriodTopCompany> TopCompanies { get; set; } = new List<FeaturedPeriodTopCompany>();

        public ICollection<FeaturedPeriodCompany> FeaturedCompanies { get; set; } = new List<FeaturedPeriodCompany>();
    }
}


