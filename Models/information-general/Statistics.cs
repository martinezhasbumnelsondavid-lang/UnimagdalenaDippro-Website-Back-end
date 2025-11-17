using System.ComponentModel.DataAnnotations.Schema;

namespace dippro_website_backEnd.Models
{
    public class Statistics
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; } = 1;
        
        public string EmpresasAliadas { get; set; } = "700+";
        public string TasaExito { get; set; } = "95%";
        public string EstudiantesAnio { get; set; } = "1,200+";
        public string VinculacionLaboral { get; set; } = "86%";
    }
}