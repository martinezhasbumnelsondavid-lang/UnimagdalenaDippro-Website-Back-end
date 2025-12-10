using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dippro_website_backEnd.Models
{
    public class ModalityRequirement
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ModalityId { get; set; }

        [Required]
        [MaxLength(1000)]
        public string Text { get; set; } = string.Empty;

        public int Order { get; set; } = 0;

        [ForeignKey(nameof(ModalityId))]
        public Modality Modality { get; set; } = null!;
    }
}


