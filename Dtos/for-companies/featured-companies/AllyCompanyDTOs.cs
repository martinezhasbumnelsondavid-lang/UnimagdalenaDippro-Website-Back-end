using System.ComponentModel.DataAnnotations;

namespace dippro_website_backEnd.DTOs.ForCompanies.FeaturedCompanies
{
    public class AllyCompanyResponseDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? LogoUrl { get; set; }
        public int YearsAllied { get; set; }
        public string? WebsiteUrl { get; set; }
        public string? Description { get; set; }
    }

    public class AllyCompanyCreateDTO
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Range(0, 100)]
        public int YearsAllied { get; set; }

        [MaxLength(500)]
        public string? WebsiteUrl { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }
    }

    public class AllyCompanyUpdateDTO
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Range(0, 100)]
        public int YearsAllied { get; set; }

        [MaxLength(500)]
        public string? WebsiteUrl { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }
    }
}


