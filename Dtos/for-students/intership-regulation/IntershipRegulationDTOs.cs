using System.ComponentModel.DataAnnotations;

namespace dippro_website_backEnd.DTOs.ForStudents.IntershipRegulations
{
    public class IntershipRegulationResponseDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string IconName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public int ColumnNumber { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class IntershipRegulationCreateDTO
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(100)]
        public string IconName { get; set; } = "FileText";

        [Required]
        [Range(1, 2, ErrorMessage = "ColumnNumber debe ser 1 o 2")]
        public int ColumnNumber { get; set; }
    }

    public class IntershipRegulationUpdateDTO
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(100)]
        public string IconName { get; set; } = "FileText";

        [Required]
        [Range(1, 2, ErrorMessage = "ColumnNumber debe ser 1 o 2")]
        public int ColumnNumber { get; set; }
    }
}

