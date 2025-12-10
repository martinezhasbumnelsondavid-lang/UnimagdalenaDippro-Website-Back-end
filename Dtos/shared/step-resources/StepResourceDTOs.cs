using System.ComponentModel.DataAnnotations;
using dippro_website_backEnd.Models;

namespace dippro_website_backEnd.DTOs.Shared.StepResources
{
    public class StepResourceDetailResponseDTO
    {
        public string? Subtitle { get; set; }
        public string? Description { get; set; }
        public string? Tips { get; set; }
        public string Color { get; set; } = "blue";
        public string? Actions { get; set; }
    }
    
    public class StepResourceResponseDTO
    {
        public int Id { get; set; }
        public StepResourceType ResourceType { get; set; }
        public int StepNumber { get; set; }
        public string Title { get; set; } = string.Empty;
        public string FileUrl { get; set; } = string.Empty;
        public string? IconName { get; set; }
        public StepResourceDetailResponseDTO? Detail { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
    
    public class StepResourceCreateDTO
    {
        [Required(ErrorMessage = "El tipo de recurso es requerido")]
        public StepResourceType ResourceType { get; set; }

        [Required(ErrorMessage = "El número de paso es requerido")]
        [Range(1, 10, ErrorMessage = "El número de paso debe estar entre 1 y 10")]
        public int StepNumber { get; set; }

        [Required(ErrorMessage = "El título es requerido")]
        [MaxLength(150, ErrorMessage = "El título no puede exceder 150 caracteres")]
        public string Title { get; set; } = string.Empty;

        [MaxLength(100, ErrorMessage = "El nombre del ícono no puede exceder 100 caracteres")]
        public string? IconName { get; set; } = "FileText";
    }

    // Update DTO
    public class StepResourceUpdateDTO
    {
        [Required(ErrorMessage = "El tipo de recurso es requerido")]
        public StepResourceType ResourceType { get; set; }

        [Required(ErrorMessage = "El número de paso es requerido")]
        [Range(1, 10, ErrorMessage = "El número de paso debe estar entre 1 y 10")]
        public int StepNumber { get; set; }

        [Required(ErrorMessage = "El título es requerido")]
        [MaxLength(150, ErrorMessage = "El título no puede exceder 150 caracteres")]
        public string Title { get; set; } = string.Empty;

        [MaxLength(100, ErrorMessage = "El nombre del ícono no puede exceder 100 caracteres")]
        public string? IconName { get; set; }
    }
    
    public class StepResourceDetailCreateDTO
    {
        [MaxLength(200, ErrorMessage = "El subtítulo no puede exceder 200 caracteres")]
        public string? Subtitle { get; set; }

        [MaxLength(2000, ErrorMessage = "La descripción no puede exceder 2000 caracteres")]
        public string? Description { get; set; }

        [MaxLength(1000, ErrorMessage = "Los consejos no pueden exceder 1000 caracteres")]
        public string? Tips { get; set; }

        [MaxLength(50, ErrorMessage = "El color no puede exceder 50 caracteres")]
        public string Color { get; set; } = "blue";

        [MaxLength(1000, ErrorMessage = "Las acciones no pueden exceder 1000 caracteres")]
        public string? Actions { get; set; }
    }
    
    public class StepResourceDetailUpdateDTO
    {
        [MaxLength(200, ErrorMessage = "El subtítulo no puede exceder 200 caracteres")]
        public string? Subtitle { get; set; }

        [MaxLength(2000, ErrorMessage = "La descripción no puede exceder 2000 caracteres")]
        public string? Description { get; set; }

        [MaxLength(1000, ErrorMessage = "Los consejos no pueden exceder 1000 caracteres")]
        public string? Tips { get; set; }

        [MaxLength(50, ErrorMessage = "El color no puede exceder 50 caracteres")]
        public string Color { get; set; } = "blue";

        [MaxLength(1000, ErrorMessage = "Las acciones no pueden exceder 1000 caracteres")]
        public string? Actions { get; set; }
    }
}

