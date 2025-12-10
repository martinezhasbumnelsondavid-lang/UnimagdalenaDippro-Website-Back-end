namespace dippro_website_backEnd.DTOs
{
    public class CalendarEventResponseDTO
    {
        public int Id { get; set; }
        public int Day { get; set; }
        public string Month { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
    }
}

