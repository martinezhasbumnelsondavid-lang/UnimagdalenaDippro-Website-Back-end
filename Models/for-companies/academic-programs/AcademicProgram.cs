using System.ComponentModel.DataAnnotations;

namespace dippro_website_backEnd.Models
{
    public class AcademicProgram
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Name { get; set; }
        
        public int FacultyId { get; set; }
        public Faculty Faculty { get; set; }

        [Required]
        [MaxLength(20)]
        public string SniesCode { get; set; }

        public bool FeaturedProgram { get; set; }
        
        public bool IsHighQualityAccredited { get; set; }

        public bool IsRequestableViaGedoprac { get; set; } = false;
        
        public List<Accreditation> Accreditations { get; set; }
        
        public QualifiedRegistry QualifiedRegistry { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public string Mission { get; set; }

        [Required]
        public string ProfessionalProfile { get; set; }

        public List<OccupationalArea> OccupationalProfile { get; set; }

        public List<LearningOutcome> LearningOutcomes { get; set; }

        public ContactInfo Contact { get; set; }
    }
    
    public class Faculty
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Name { get; set; }

        public List<AcademicProgram> Programs { get; set; }
        
        public ICollection<ProgramaRequerido> ProgramasRequeridos { get; set; } = new List<ProgramaRequerido>();
    }

    public class Accreditation
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Type { get; set; }

        [Required]
        [MaxLength(150)]
        public string Entity { get; set; }

        [MaxLength(100)]
        public string Resolution { get; set; }

        [MaxLength(10)]
        public string Year { get; set; }

        [MaxLength(20)]
        public string Validity { get; set; }

        public int AcademicProgramId { get; set; }
    }

    public class QualifiedRegistry
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(120)]
        public string Resolution { get; set; }

        [Required]
        [MaxLength(20)]
        public string Validity { get; set; }

        public int AcademicProgramId { get; set; }
    }

    public class OccupationalArea
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Area { get; set; }

        [Required]
        public string Description { get; set; }

        public int AcademicProgramId { get; set; }
    }

    public class LearningOutcome
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(10)]
        public string Code { get; set; }

        [Required]
        public string Description { get; set; }

        public int AcademicProgramId { get; set; }
    }

    public class ContactInfo
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Director { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; }

        [MaxLength(50)]
        public string Phone { get; set; }

        [Required]
        public string Location { get; set; }

        public int AcademicProgramId { get; set; }
    }
}

