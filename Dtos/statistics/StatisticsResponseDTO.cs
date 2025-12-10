using dippro_website_backEnd.Models;

namespace dippro_website_backEnd.DTOs
{
    public class StatisticsResponseDTO
    {
        public int Id { get; set; }
        public StatisticType Type { get; set; }
        public Dictionary<string, string> Values { get; set; } = new();
    }
}

