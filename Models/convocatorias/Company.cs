using System.ComponentModel.DataAnnotations;

namespace dippro_website_backEnd.Models
{
    public class Company
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public ICollection<Convocatoria> Convocatorias { get; set; } = new List<Convocatoria>();
    }
}

