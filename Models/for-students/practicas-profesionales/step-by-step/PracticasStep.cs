namespace dippro_website_backEnd.Models
{
    public class PracticasStep
    {
        public int Id { get; set; }
        public int StepNumber { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Subtitle { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Tips { get; set; } = string.Empty;
        public string Color { get; set; } = "blue";
        public string Actions { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
    }
}