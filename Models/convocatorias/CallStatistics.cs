using System.ComponentModel.DataAnnotations.Schema;

namespace dippro_website_backEnd.Models
{
    public class CallStatistics
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; } = 1;
        
        public string ConvocatoriasActivas { get; set; } = "15+";
        public string EmpresasAliadas { get; set; } = "200+";
        public string EstudiantesEnPractica { get; set; } = "300+";
    }
}

