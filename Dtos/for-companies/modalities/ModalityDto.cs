namespace dippro_website_backEnd.DTOs
{
    public class ModalityDTO
    {
        public int IdDto { get; set; }

        public string TitleDto { get; set; } = string.Empty;

        public string DurationDto { get; set; } = string.Empty;

        public string DescriptionDto { get; set; } = string.Empty;

        public string RequirementsDto { get; set; } = string.Empty;

        public string ColorDto { get; set; } = "blue";

        public string IconNameDto { get; set; } = "FileText";

        public string FullDescriptionDto { get; set; } = string.Empty;

        public string? FilePathDto { get; set; }
    }
}