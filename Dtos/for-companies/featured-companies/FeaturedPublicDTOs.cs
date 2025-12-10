namespace dippro_website_backEnd.DTOs.ForCompanies.FeaturedCompanies
{
    public class FeaturedTopCompanyPublicDTO
    {
        public int PeriodId { get; set; }
        public string PeriodName { get; set; } = string.Empty;

        public int CompanyId { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public string? LogoUrl { get; set; }

        public string? HighlightReason { get; set; }
        public int InternsCount { get; set; }
        public int SatisfactionPercentage { get; set; }
        public int YearsAlliedAtPeriod { get; set; }
    }

    public class FeaturedCompanyPublicDTO
    {
        public int CompanyId { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public string? LogoUrl { get; set; }
    }

    public class FeaturedCompaniesPublicDTO
    {
        public FeaturedTopCompanyPublicDTO? TopCompany { get; set; }
        public List<FeaturedCompanyPublicDTO> AlliedCompanies { get; set; } = new();
    }
}


