using Api.Models;
using Microsoft.EntityFrameworkCore;
using dippro_website_backEnd.Models;

namespace dippro_website_backEnd.Data
{
    public class SliderDbContext : DbContext
    {
        public SliderDbContext(DbContextOptions<SliderDbContext> options)
            : base(options)
        {
        }

        public DbSet<Slide> Slides { get; set; } = null!;
        public DbSet<Statistics> Statistics { get; set; } = null!;
        public DbSet<TeamMember> TeamMembers { get; set; } = null!;
        public DbSet<CallStatistics> CallStatistics { get; set; } = null!;
        public DbSet<CallHeroImage> CallHeroImage { get; set; } = null!;
        public DbSet<Convocatoria> Convocatorias { get; set; } = null!;
        public DbSet<CalendarEvent> CalendarEvents { get; set; } = null!;
        public DbSet<AcademicDate> AcademicDates { get; set; } = null!;
        public DbSet<FeaturedTopCompany> FeaturedTopCompanies { get; set; } = null!;
        public DbSet<FeaturedCompany> FeaturedCompanies { get; set; } = null!;
        public DbSet<StepResource> StepResources { get; set; } = null!;
        public DbSet<TutorGuideResource> TutorGuideResources { get; set; } = null!;
        public DbSet<Modality> Modalities { get; set; } = null!;
        public DbSet<PrePracticasResource> PrePracticasResources { get; set; } = null!;
        public DbSet<AcademicDatePrePracticas> AcademicDatesPrePracticas { get; set; } = null!;
        public DbSet<CalendarEventPrePracticas> CalendarEventsPrePracticas { get; set; } = null!;
        public DbSet<PrePracticasSupportResource> PrePracticasSupportResources { get; set; } = null!;
        public DbSet<PracticasStep> PracticasSteps { get; set; } = null!;
        public DbSet<PracticasVideoResourceGedopracCard> PracticasVideoResourceGedopracCards { get; set; } = null!;
        public DbSet<PracticasDocumentResourceGedopracCard> PracticasDocumentResourceGedopracCards { get; set; } =
            null!;
        public DbSet<ProfessionalPracticeModality> ProfessionalPracticeModalities { get; set; } = null!;
        public DbSet<EmployabilityStat> EmployabilityStatistics { get; set; } = null!;
        public DbSet<StudentTestimony> StudentTestimonies { get; set; } = null!;
    }
}
