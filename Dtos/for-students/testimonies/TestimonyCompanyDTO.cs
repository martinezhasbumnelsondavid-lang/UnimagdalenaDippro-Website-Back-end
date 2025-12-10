using System.ComponentModel.DataAnnotations;

namespace dippro_website_backEnd.DTOs
{
    public class TestimonyCompanyDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Location { get; set; }
        public string? CompanyWebsite { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class TestimonyCompanyCreateDTO
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Location { get; set; }

        [MaxLength(500)]
        public string? CompanyWebsite { get; set; }
    }

    public class TestimonyCompanyUpdateDTO
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Location { get; set; }

        [MaxLength(500)]
        public string? CompanyWebsite { get; set; }
    }
}

