using System.ComponentModel.DataAnnotations;

namespace dippro_website_backEnd.DTOs
{
    public class ConvocatoriaCreateDTO
    {
        [Required]
        [MaxLength(300)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public int CompanyId { get; set; }

        [MaxLength(100)]
        public string Type { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Status { get; set; } = "Activa";

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [MaxLength(200)]
        public string Location { get; set; } = string.Empty;

        public int Vacancies { get; set; }

        public string Description { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Modality { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Duration { get; set; } = string.Empty;

        [MaxLength(100)]
        public string ModalidadVinculacion { get; set; } = string.Empty;

        [MaxLength(200)]
        public string RemuneracionEconomica { get; set; } = "Sin remuneración";

        public string PerfilProfesionalRequerido { get; set; } = string.Empty;

        [MaxLength(50)]
        public string ModalidadTrabajo { get; set; } = "Presencial";

        [MaxLength(50)]
        public string TipoPostulacion { get; set; } = "GEDOPRAC";

        [MaxLength(500)]
        public string EnlacePostulacion { get; set; } = string.Empty;

        [MaxLength(200)]
        public string PerfilVacante { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Urgency { get; set; } = "Media";

        public bool Featured { get; set; } = false;
        
        public List<ConvocatoriaRequirementCreateDTO> Requirements { get; set; } = new();
        public List<ConvocatoriaActividadCreateDTO> Actividades { get; set; } = new();
        public List<ConvocatoriaRequisitoVacanteCreateDTO> RequisitosVacante { get; set; } = new();
        public List<int> ProgramaRequeridoIds { get; set; } = new(); 
    }
}

