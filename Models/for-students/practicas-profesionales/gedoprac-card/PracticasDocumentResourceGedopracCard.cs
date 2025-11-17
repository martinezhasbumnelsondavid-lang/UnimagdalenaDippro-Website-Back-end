using System.ComponentModel.DataAnnotations;

namespace dippro_website_backEnd.Models
{
    public class PracticasDocumentResourceGedopracCard
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        public string ResourceType { get; set; } = string.Empty; // "manual" o "documento"

        public string? FileUrl { get; set; }

        public string? Category { get; set; } // “Manuales de usuario” o “Documentos”
    }
}