using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dippro_website_backEnd.Models
{
    public class Convocatoria
    {
        public int Id { get; set; }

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

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        [ForeignKey("CompanyId")]
        public Company Company { get; set; } = null!;

        public ICollection<ConvocatoriaRequirement> Requirements { get; set; } = new List<ConvocatoriaRequirement>();
        public ICollection<ConvocatoriaActividad> Actividades { get; set; } = new List<ConvocatoriaActividad>();
        public ICollection<ConvocatoriaRequisitoVacante> RequisitosVacante { get; set; } = new List<ConvocatoriaRequisitoVacante>();
        public ICollection<ConvocatoriaPasoPostulacion> PasosPostulacion { get; set; } = new List<ConvocatoriaPasoPostulacion>();
        public ICollection<ConvocatoriaProgramaRequerido> ConvocatoriaProgramas { get; set; } = new List<ConvocatoriaProgramaRequerido>();
        public ICollection<ResumeSubmission> ResumeSubmissions { get; set; } = new List<ResumeSubmission>();
    }
}

