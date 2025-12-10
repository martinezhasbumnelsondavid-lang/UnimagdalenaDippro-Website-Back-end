using System.ComponentModel.DataAnnotations;
using dippro_website_backEnd.Models;

namespace dippro_website_backEnd.DTOs.Gedoprac
{
    public class GedopracVideoResourceResponseDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string FileUrl { get; set; } = string.Empty;
        public string? ThumbnailUrl { get; set; }
        public string? Duration { get; set; }
        public GedopracCardType CardType { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class GedopracVideoResourceCreateDTO
    {
        [Required(ErrorMessage = "El título es requerido")]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "La URL del video es requerida")]
        [MaxLength(500)]
        public string FileUrl { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? ThumbnailUrl { get; set; }

        [MaxLength(50)]
        public string? Duration { get; set; }

        [Required(ErrorMessage = "El tipo de tarjeta es requerido")]
        public GedopracCardType CardType { get; set; }
    }

    public class GedopracVideoResourceUpdateDTO
    {
        [Required(ErrorMessage = "El título es requerido")]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "La URL del video es requerida")]
        [MaxLength(500)]
        public string FileUrl { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? ThumbnailUrl { get; set; }

        [MaxLength(50)]
        public string? Duration { get; set; }
    }
}

