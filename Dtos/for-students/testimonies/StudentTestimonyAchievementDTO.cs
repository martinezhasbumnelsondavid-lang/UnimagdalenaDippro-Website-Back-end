using System.ComponentModel.DataAnnotations;

namespace dippro_website_backEnd.DTOs
{
    public class StudentTestimonyAchievementDTO
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public int Order { get; set; }
    }

    public class StudentTestimonyAchievementCreateDTO
    {
        [Required]
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        public int Order { get; set; } = 0;
    }
}

