using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dippro_website_backEnd.Models
{
    public class Convocatoria
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Company { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        public string Status { get; set; } = "Activa"; 

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        public string Location { get; set; } = string.Empty;

        public int Vacancies { get; set; }

        public string Description { get; set; } = string.Empty;
        
        public string RequirementsJson { get; set; } = "[]"; 
        public string ActividadesDesarrollarJson { get; set; } = "[]"; 
        public string RequisitosVacanteJson { get; set; } = "[]"; 
        public string PasosPostulacionJson { get; set; } = "[]"; 

        public string Modality { get; set; } = string.Empty; 
        public string Duration { get; set; } = string.Empty;
        public string ModalidadVinculacion { get; set; } = string.Empty;

        public string RemuneracionEconomica { get; set; } = "Sin remuneración";

        public string PerfilProfesionalRequerido { get; set; } = string.Empty;

        public string ModalidadTrabajo { get; set; } = "Presencial";

        public string ProgramaRequerido { get; set; } = string.Empty;

        public string TipoPostulacion { get; set; } = "GEDOPRAC";

        public string EnlacePostulacion { get; set; } = string.Empty;

        public string PerfilVacante { get; set; } = string.Empty;

        public string Urgency { get; set; } = "Media";

        // Propiedades opcionales/estadísticas
        public string? CompanyLogo { get; set; }
        public bool Featured { get; set; } = false;
        public int ApplicationCount { get; set; } = 0;
        public int SuccessRate { get; set; } = 0;
    }
}

