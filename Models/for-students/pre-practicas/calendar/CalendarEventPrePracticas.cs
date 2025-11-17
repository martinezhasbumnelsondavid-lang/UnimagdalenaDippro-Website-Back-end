namespace dippro_website_backEnd.Models
{
    public class CalendarEventPrePracticas
    {
        public int Id { get; set; }
        
        public int Day { get; set; }
        
        public string Month { get; set; } = string.Empty;
        
        public string Title { get; set; } = string.Empty;
        
        public string Description { get; set; } = string.Empty;
        
        public string Color { get; set; } = "teal";
    }
}