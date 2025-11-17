namespace dippro_website_backEnd.Dtos
{
    public class FeaturedCompanyDto
    {
        public int Id { get; set; }
        public string PeriodNameDto { get; set; } = string.Empty;
        public string CompanyNameDto { get; set; } = string.Empty;
        public string? LogoUrlDto { get; set; }
    }
}