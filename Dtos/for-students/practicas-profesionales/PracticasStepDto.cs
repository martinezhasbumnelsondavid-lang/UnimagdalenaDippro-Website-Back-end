namespace dippro_website_backEnd.DTOs
{
    public class PracticasStepDto
    {
        public int IdDto { get; set; }
        public int StepNumberDto { get; set; }
        public string TitleDto { get; set; } = string.Empty;
        public string SubtitleDto { get; set; } = string.Empty;
        public string DescriptionDto { get; set; } = string.Empty;
        public string TipsDto { get; set; } = string.Empty;
        public string ColorDto { get; set; } = "blue";
        public string ActionsDto { get; set; } = string.Empty;
        public string ImageUrlDto { get; set; } = string.Empty;
    }
}
