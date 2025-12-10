using dippro_website_backEnd.Models;

namespace dippro_website_backEnd.DTOs
{
    public class ModalityResponseDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Color { get; set; } = "blue";
        public string IconName { get; set; } = "FileText";
        public string FullDescription { get; set; } = string.Empty;
        public string? FilePath { get; set; }
        public ModalityType Type { get; set; }
        public List<ModalityRequirementItemDTO> Requirements { get; set; } = new();
    }
}


