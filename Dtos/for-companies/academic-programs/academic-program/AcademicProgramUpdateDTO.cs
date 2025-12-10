using System.ComponentModel.DataAnnotations;
public class AcademicProgramUpdateDTO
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

    public List<AccreditationUpdateDTO> Accreditations { get; set; }

    public QualifiedRegistryUpdateDTO QualifiedRegistry { get; set; }

    [Required]
    public string Description { get; set; }

    [Required]
    public string Mission { get; set; }

    [Required]
    public string ProfessionalProfile { get; set; }

    public List<OccupationalAreaUpdateDTO> OccupationalProfile { get; set; }

    public List<LearningOutcomeUpdateDTO> LearningOutcomes { get; set; }

    public ContactInfoUpdateDTO Contact { get; set; }
}