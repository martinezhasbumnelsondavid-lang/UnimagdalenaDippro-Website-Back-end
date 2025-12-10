using System.ComponentModel.DataAnnotations;
using dippro_website_backEnd.Models;

namespace dippro_website_backEnd.DTOs.Shared.HeroImages
{
    public class HeroImageResponseDTO
    {
        public int Id { get; set; }
        public HeroImageType Type { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string? Title { get; set; }
        public int? Order { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class HeroImageCreateDTO
    {
        [Required]
        public HeroImageType Type { get; set; }

        [MaxLength(200)]
        public string? Title { get; set; }
        
        public int? Order { get; set; }
    }

    public class HeroImageUpdateDTO
    {
        [MaxLength(200)]
        public string? Title { get; set; }
        
        public int? Order { get; set; }
    }
}

