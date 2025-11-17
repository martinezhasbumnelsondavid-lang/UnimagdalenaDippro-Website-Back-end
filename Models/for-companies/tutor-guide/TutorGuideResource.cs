using System.ComponentModel.DataAnnotations;

namespace Api.Models
{
    public class TutorGuideResource
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string IconName { get; set; }

        [Required]
        public string FilePath { get; set; }

        [Required]
        public int ColumnNumber { get; set; }
    }
}