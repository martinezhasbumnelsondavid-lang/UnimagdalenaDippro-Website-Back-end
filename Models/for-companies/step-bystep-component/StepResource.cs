using System.ComponentModel.DataAnnotations;

namespace dippro_website_backEnd.Models
{
    public class StepResource
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int StepNumber { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string ButtonLabel { get; set; } = string.Empty;

        [Required]
        public string IconName { get; set; } = string.Empty;

        [Required]
        public string FileUrl { get; set; } = string.Empty;
    }
}