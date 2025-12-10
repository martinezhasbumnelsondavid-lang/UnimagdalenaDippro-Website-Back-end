using System.ComponentModel.DataAnnotations;

namespace dippro_website_backEnd.DTOs
{
    public class StudentTestimonyGalleryImageDTO
    {
        public int Id { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public int Order { get; set; }
    }

    public class StudentTestimonyGalleryImageCreateDTO
    {
        [Required]
        [MaxLength(500)]
        public string ImageUrl { get; set; } = string.Empty;

        public int Order { get; set; } = 0;
    }
}

