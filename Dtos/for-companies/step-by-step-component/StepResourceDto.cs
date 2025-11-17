namespace dippro_website_backEnd.Dtos
{
    public class StepResourceDto
    {
        public int Id { get; set; }

        public int StepNumberDto { get; set; }

        public string TitleDto { get; set; } = string.Empty;

        public string ButtonLabelDto { get; set; } = string.Empty;

        public string IconNameDto { get; set; } = string.Empty;

        public string FileUrlDto { get; set; } = string.Empty;
    }
}