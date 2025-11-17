using System.ComponentModel.DataAnnotations.Schema;

namespace dippro_website_backEnd.Models
{
    public class CallHeroImage
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; } = 1;
        
        public string ImageUrl { get; set; } = string.Empty;
    }
}