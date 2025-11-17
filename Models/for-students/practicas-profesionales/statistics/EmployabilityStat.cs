using System.ComponentModel.DataAnnotations.Schema;

namespace dippro_website_backEnd.Models
{
    public class EmployabilityStat
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; } = 1;
        
        public string EmpresasAliadas { get; set; } = "150+";
        public string Empleabilidad { get; set; } = "87%";
        public string EstudiantesEnPracticas { get; set; } = "1,000+";
        public string SatisfaccionPromedio { get; set; } = "4.8/5";
    }
}