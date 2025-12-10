using System.ComponentModel.DataAnnotations;
using dippro_website_backEnd.Models;

namespace dippro_website_backEnd.DTOs.ForCompanies.TutorGuide
{
    public class TutorGuideResourceResponseDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int ColumnNumber { get; set; }
        public ResourceType ResourceType { get; set; }
        public string? IconName { get; set; }
        public string? FilePath { get; set; }
        public string? VideoUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    // DTOs para Documentos
    public class TutorGuideDocumentCreateDTO
    {
        [Required(ErrorMessage = "El título es requerido")]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "El número de columna es requerido")]
        [Range(1, 2, ErrorMessage = "El número de columna debe ser 1 o 2")]
        public int ColumnNumber { get; set; }

        [Required(ErrorMessage = "El nombre del ícono es requerido")]
        [MaxLength(50)]
        public string IconName { get; set; } = string.Empty;
    }

    public class TutorGuideDocumentUpdateDTO
    {
        [Required(ErrorMessage = "El título es requerido")]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "El número de columna es requerido")]
        [Range(1, 2, ErrorMessage = "El número de columna debe ser 1 o 2")]
        public int ColumnNumber { get; set; }

        [Required(ErrorMessage = "El nombre del ícono es requerido")]
        [MaxLength(50)]
        public string IconName { get; set; } = string.Empty;
    }

    // DTOs para Videos
    public class TutorGuideVideoCreateDTO
    {
        [Required(ErrorMessage = "El título es requerido")]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "El número de columna es requerido")]
        [Range(1, 2, ErrorMessage = "El número de columna debe ser 1 o 2")]
        public int ColumnNumber { get; set; }

        [Required(ErrorMessage = "La URL del video es requerida")]
        [MaxLength(500)]
        public string VideoUrl { get; set; } = string.Empty;
    }

    public class TutorGuideVideoUpdateDTO
    {
        [Required(ErrorMessage = "El título es requerido")]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "El número de columna es requerido")]
        [Range(1, 2, ErrorMessage = "El número de columna debe ser 1 o 2")]
        public int ColumnNumber { get; set; }

        [Required(ErrorMessage = "La URL del video es requerida")]
        [MaxLength(500)]
        public string VideoUrl { get; set; } = string.Empty;
    }
}


