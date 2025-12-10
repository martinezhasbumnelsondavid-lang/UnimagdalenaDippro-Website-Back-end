using System.ComponentModel.DataAnnotations;

namespace dippro_website_backEnd.Models
{
    public class FeaturedPeriodTopCompany
    {
        public int Id { get; set; }

        [Required]
        public int FeaturedPeriodId { get; set; }

        [Required]
        public int AllyCompanyId { get; set; }

        [MaxLength(500)]
        public string? HighlightReason { get; set; }

        public int InternsCount { get; set; }

        public int SatisfactionPercentage { get; set; }
        
        public int YearsAlliedAtPeriod { get; set; }

        public FeaturedPeriod FeaturedPeriod { get; set; } = null!;

        public AllyCompany AllyCompany { get; set; } = null!;
    }
}


