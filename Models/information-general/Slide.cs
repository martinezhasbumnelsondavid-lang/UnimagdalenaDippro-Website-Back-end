namespace dippro_website_backEnd.Models
{
    public class Slide
    {
        public int Id { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string? Title { get; set; } = string.Empty;
    }
}