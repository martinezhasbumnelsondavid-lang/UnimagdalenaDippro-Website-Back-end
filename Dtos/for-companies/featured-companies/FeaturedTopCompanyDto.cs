namespace dippro_website_backEnd.Dtos
{
    public class FeaturedTopCompanyDto
    {
        public int Id { get; set; }
        public string PeriodNameDto { get; set; } = string.Empty;
        public string CompanyNameDto { get; set; } = string.Empty;
        public string? LogoUrlDto { get; set; }

        public string? HighlightReasonDto { get; set; }
        public int InternsCountDto { get; set; }
        public int SatisfactionPercentageDto { get; set; }
        public int YearsAlliedDto { get; set; }
    }
}