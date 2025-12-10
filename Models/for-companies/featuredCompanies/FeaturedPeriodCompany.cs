using System.ComponentModel.DataAnnotations;

namespace dippro_website_backEnd.Models
{
    public class FeaturedPeriodCompany
    {
        public int Id { get; set; }

        [Required]
        public int FeaturedPeriodId { get; set; }

        [Required]
        public int AllyCompanyId { get; set; }

        public int Order { get; set; } = 0;

        public FeaturedPeriod FeaturedPeriod { get; set; } = null!;

        public AllyCompany AllyCompany { get; set; } = null!;
    }
}


