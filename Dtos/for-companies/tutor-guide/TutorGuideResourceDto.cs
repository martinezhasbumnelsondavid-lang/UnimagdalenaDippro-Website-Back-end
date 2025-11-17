using System.ComponentModel.DataAnnotations;

namespace dippro_website_backEnd.DTOs
{
    public class TutorGuideResourceDto
    {
        public int IdDto { get; set; }

        [Required]
        public string TitleDto { get; set; } = string.Empty;

        [Required]
        public string IconNameDto { get; set; } = string.Empty;

        [Required]
        public string FilePathDto { get; set; } = string.Empty;

        [Required]
        public int ColumnNumberDto { get; set; }
    }
}

