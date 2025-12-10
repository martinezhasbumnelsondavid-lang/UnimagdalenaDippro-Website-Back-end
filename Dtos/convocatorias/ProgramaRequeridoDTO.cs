using System.ComponentModel.DataAnnotations;

namespace dippro_website_backEnd.DTOs
{
    public class ProgramaRequeridoDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public FacultyResponseDTO Faculty { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }

    public class ProgramaRequeridoCreateDTO
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public int FacultyId { get; set; }
    }

    public class ProgramaRequeridoUpdateDTO
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public int FacultyId { get; set; }
    }
}

