using System.ComponentModel.DataAnnotations;
public class AcademicProgramCreateDTO
{
    [Required]
    [MaxLength(150)]
    public string Name { get; set; }

    [Required]
    public int FacultyId { get; set; }

    [Required]
    [MaxLength(20)]
    public string SniesCode { get; set; }

    public bool FeaturedProgram { get; set; }

    public bool IsHighQualityAccredited { get; set; }

    public bool IsRequestableViaGedoprac { get; set; } = false;

    public List<AccreditationCreateDTO> Accreditations { get; set; }

    public QualifiedRegistryCreateDTO QualifiedRegistry { get; set; }

    [Required]
    public string Description { get; set; }

    [Required]
    public string Mission { get; set; }

    [Required]
    public string ProfessionalProfile { get; set; }

    public List<OccupationalAreaCreateDTO> OccupationalProfile { get; set; }

    public List<LearningOutcomeCreateDTO> LearningOutcomes { get; set; }

    public ContactInfoCreateDTO Contact { get; set; }
}