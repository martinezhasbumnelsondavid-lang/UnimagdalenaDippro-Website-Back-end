using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dippro_website_backEnd.Models
{
    public class StepResourceDetail
    {
        [Key]
        [ForeignKey("StepResource")]
        public int StepResourceId { get; set; }

        [MaxLength(200)]
        public string? Subtitle { get; set; }

        [MaxLength(2000)]
        public string? Description { get; set; }

        [MaxLength(1000)]
        public string? Tips { get; set; }

        [MaxLength(50)]
        public string Color { get; set; } = "blue";

        [MaxLength(1000)]
        public string? Actions { get; set; }
        
        public virtual StepResource StepResource { get; set; } = null!;
    }
}

