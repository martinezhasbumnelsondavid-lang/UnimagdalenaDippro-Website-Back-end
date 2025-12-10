namespace dippro_website_backEnd.DTOs
{
    public class ConvocatoriaResponseDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public CompanyDTO Company { get; set; } = null!;
        public string Type { get; set; } = string.Empty;
        public string Status { get; set; } = "Activa";
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Location { get; set; } = string.Empty;
        public int Vacancies { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Modality { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;
        public string ModalidadVinculacion { get; set; } = string.Empty;
        public string RemuneracionEconomica { get; set; } = "Sin remuneración";
        public string PerfilProfesionalRequerido { get; set; } = string.Empty;
        public string ModalidadTrabajo { get; set; } = "Presencial";
        public string TipoPostulacion { get; set; } = "GEDOPRAC";
        public string EnlacePostulacion { get; set; } = string.Empty;
        public string PerfilVacante { get; set; } = string.Empty;
        public string Urgency { get; set; } = "Media";
        public bool Featured { get; set; } = false;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        
        public List<ConvocatoriaRequirementDTO> Requirements { get; set; } = new();
        public List<ConvocatoriaActividadDTO> Actividades { get; set; } = new();
        public List<ConvocatoriaRequisitoVacanteDTO> RequisitosVacante { get; set; } = new();
        public List<ConvocatoriaPasoPostulacionDTO> PasosPostulacion { get; set; } = new();
        public List<ProgramaRequeridoDTO> ProgramasRequeridos { get; set; } = new();
    }
}

