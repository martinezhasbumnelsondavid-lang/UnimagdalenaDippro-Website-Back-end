namespace dippro_website_backEnd.DTOs
{
    public class EmployabilityStatisticsResponseDTO
    {
        public int Id { get; set; }
        public string EmpresasAliadas { get; set; } = string.Empty;
        public string Empleabilidad { get; set; } = string.Empty;
        public string EstudiantesEnPracticas { get; set; } = string.Empty;
        public string SatisfaccionPromedio { get; set; } = string.Empty;
    }
}

