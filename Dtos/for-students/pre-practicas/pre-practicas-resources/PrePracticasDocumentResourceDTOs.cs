using System.ComponentModel.DataAnnotations;
using dippro_website_backEnd.Models;

namespace dippro_website_backEnd.DTOs.PrePracticas
{
    public class PrePracticasDocumentResourceResponseDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string FileUrl { get; set; } = string.Empty;
        public PrePracticasDocumentResourceType ResourceType { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class PrePracticasDocumentResourceCreateDTO
    {
        [Required(ErrorMessage = "El título es requerido")]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "El tipo de recurso es requerido")]
        public PrePracticasDocumentResourceType ResourceType { get; set; }
    }

    public class PrePracticasDocumentResourceUpdateDTO
    {
        [Required(ErrorMessage = "El título es requerido")]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "El tipo de recurso es requerido")]
        public PrePracticasDocumentResourceType ResourceType { get; set; }

    }
}

