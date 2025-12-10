using System.ComponentModel.DataAnnotations;

namespace dippro_website_backEnd.DTOs.ForCompanies.FeaturedCompanies
{
    public class FeaturedTopCompanyAssignmentDTO
    {
        [Required]
        public int FeaturedPeriodId { get; set; }

        [Required]
        public int AllyCompanyId { get; set; }

        [MaxLength(500)]
        public string? HighlightReason { get; set; }

        [Range(0, int.MaxValue)]
        public int InternsCount { get; set; }

        [Range(0, 100)]
        public int SatisfactionPercentage { get; set; }

        [Range(0, 100)]
        public int YearsAlliedAtPeriod { get; set; }
    }

    public class FeaturedCompaniesAssignmentDTO
    {
        [Required]
        public int FeaturedPeriodId { get; set; }

        [Required]
        public List<int> CompanyIds { get; set; } = new();
    }
}


