using System.ComponentModel.DataAnnotations;

namespace dippro_website_backEnd.DTOs
{
    public class CompanyDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class CompanyCreateDTO
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;
    }

    public class CompanyUpdateDTO
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;
    }
}

