using System.ComponentModel.DataAnnotations;

namespace dippro_website_backEnd.DTOs.Convocatorias.ResumeSubmissions
{
    public class ResumeSubmissionResponseDTO
    {
        public int Id { get; set; }
        public int ConvocatoriaId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string? StudentCode { get; set; }
        public string? IdentificationNumber { get; set; }
        public string ResumeFilePath { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public ConvocatoriaBasicInfoDTO? Convocatoria { get; set; }
    }

    public class ConvocatoriaBasicInfoDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
    }

    public class ResumeSubmissionCreateDTO
    {
        [Required]
        public int ConvocatoriaId { get; set; }

        [Required]
        [MaxLength(200)]
        public string StudentName { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? StudentCode { get; set; }

        [MaxLength(50)]
        public string? IdentificationNumber { get; set; }
    }

    public class ResumeSubmissionUpdateDTO
    {
        [MaxLength(200)]
        public string? StudentName { get; set; }

        [MaxLength(50)]
        public string? StudentCode { get; set; }

        [MaxLength(50)]
        public string? IdentificationNumber { get; set; }
    }
}

