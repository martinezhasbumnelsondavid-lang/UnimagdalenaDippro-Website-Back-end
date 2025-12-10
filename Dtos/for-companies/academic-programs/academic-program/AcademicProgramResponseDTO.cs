public class AcademicProgramResponseDTO
{
    public int Id { get; set; }
    public string Name { get; set; }

    public FacultyResponseDTO Faculty { get; set; }

    public string SniesCode { get; set; }
    public bool FeaturedProgram { get; set; }
    public bool IsHighQualityAccredited { get; set; }
    
    public bool IsRequestableViaGedoprac { get; set; }

    public List<AccreditationResponseDTO> Accreditations { get; set; }
    public QualifiedRegistryResponseDTO QualifiedRegistry { get; set; }

    public string Description { get; set; }
    public string Mission { get; set; }
    public string ProfessionalProfile { get; set; }

    public List<OccupationalAreaResponseDTO> OccupationalProfile { get; set; }
    public List<LearningOutcomeResponseDTO> LearningOutcomes { get; set; }

    public ContactInfoResponseDTO Contact { get; set; }
}
