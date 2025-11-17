namespace dippro_website_backEnd.DTOs
{
    public class CalendarEventPrePracticasDto
    {
        public int IdDto { get; set; }

        public int DayDto { get; set; }

        public string MonthDto { get; set; } = string.Empty;

        public string TitleDto { get; set; } = string.Empty;

        public string DescriptionDto { get; set; } = string.Empty;

        public string ColorDto { get; set; } = "teal";
    }
}