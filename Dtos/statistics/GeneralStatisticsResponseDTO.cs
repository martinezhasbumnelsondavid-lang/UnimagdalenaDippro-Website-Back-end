namespace dippro_website_backEnd.DTOs
{
    public class GeneralStatisticsResponseDTO
    {
        public int Id { get; set; }
        public string EmpresasAliadas { get; set; } = string.Empty;
        public string TasaExito { get; set; } = string.Empty;
        public string EstudiantesAnio { get; set; } = string.Empty;
        public string VinculacionLaboral { get; set; } = string.Empty;
    }
}

