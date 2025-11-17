namespace dippro_website_backEnd.DTOs
{
    public class PrePracticasResourceDto
    {
        public int IdDto { get; set; }

        public int StepNumberDto { get; set; }

        public string TitleDto { get; set; } = string.Empty;

        public string FileUrlDto { get; set; } = string.Empty;

        public string? IconNameDto { get; set; } = "FileText";
    }
}