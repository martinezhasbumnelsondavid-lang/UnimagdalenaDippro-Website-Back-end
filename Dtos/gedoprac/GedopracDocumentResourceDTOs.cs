using System.ComponentModel.DataAnnotations;
using dippro_website_backEnd.Models;

namespace dippro_website_backEnd.DTOs.Gedoprac
{
    public class GedopracDocumentResourceResponseDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string FileUrl { get; set; } = string.Empty;
        public GedopracCardType CardType { get; set; }
        public GedopracDocumentCategory Category { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
    
    public class GedopracDocumentResourceCreateDTO
    {
        [Required(ErrorMessage = "El título es requerido")]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "El tipo de tarjeta es requerido")]
        public GedopracCardType CardType { get; set; }
        
        public GedopracDocumentCategory Category { get; set; } = GedopracDocumentCategory.None;
    }

    // Update DTO
    public class GedopracDocumentResourceUpdateDTO
    {
        [Required(ErrorMessage = "El título es requerido")]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }
        
        public GedopracDocumentCategory Category { get; set; } = GedopracDocumentCategory.None;
    }
}

