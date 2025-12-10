using Microsoft.EntityFrameworkCore;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.Models.Auth;

namespace dippro_website_backEnd.Data
{
    public class SliderDbContext : DbContext
    {
        public SliderDbContext(DbContextOptions<SliderDbContext> options)
            : base(options)
        {
        }

        public DbSet<HeroImage> HeroImages { get; set; } = null!;
        public DbSet<Statistic> Statistics { get; set; } = null!;
        public DbSet<TeamMember> TeamMembers { get; set; } = null!;
        public DbSet<CalendarEvent> CalendarEvents { get; set; } = null!;
        public DbSet<AcademicDate> AcademicDates { get; set; } = null!;
        public DbSet<FeaturedPeriod> FeaturedPeriods { get; set; } = null!;
        public DbSet<AllyCompany> AllyCompanies { get; set; } = null!;
        public DbSet<FeaturedPeriodTopCompany> FeaturedPeriodTopCompanies { get; set; } = null!;
        public DbSet<FeaturedPeriodCompany> FeaturedPeriodCompanies { get; set; } = null!;
        public DbSet<StepResource> StepResources { get; set; } = null!;
        public DbSet<StepResourceDetail> StepResourceDetails { get; set; } = null!;
        public DbSet<TutorGuideResource> TutorGuideResources { get; set; } = null!;
        public DbSet<Modality> Modalities { get; set; } = null!;
        public DbSet<PrePracticasVideoResource> PrePracticasVideoResources { get; set; } = null!;
        public DbSet<PrePracticasDocumentResource> PrePracticasDocumentResources { get; set; } = null!;
        public DbSet<StudentTestimony> StudentTestimonies { get; set; } = null!;
        public DbSet<ModalityRequirement> ModalityRequirements { get; set; } = null!;
        
        // Student Testimonies
        public DbSet<TestimonyCompany> TestimonyCompanies { get; set; } = null!;
        public DbSet<Student> Students { get; set; } = null!;
        public DbSet<StudentTestimonyVideo> StudentTestimonyVideos { get; set; } = null!;
        public DbSet<StudentTestimonyGalleryImage> StudentTestimonyGalleryImages { get; set; } = null!;
        public DbSet<StudentTestimonyAchievement> StudentTestimonyAchievements { get; set; } = null!;
        public DbSet<StudentTestimonyRecommendation> StudentTestimonyRecommendations { get; set; } = null!;
        
        public DbSet<GedopracVideoResource> GedopracVideoResources { get; set; } = null!;
        public DbSet<GedopracDocumentResource> GedopracDocumentResources { get; set; } = null!;
        public DbSet<IntershipRegulation> IntershipRegulations { get; set; } = null!;
        public DbSet<AcademicProgram> AcademicPrograms { get; set; } = null!;
        public DbSet<Accreditation> Accreditations { get; set; } = null!;
        public DbSet<QualifiedRegistry> QualifiedRegistries { get; set; } = null!;
        public DbSet<OccupationalArea> OccupationalAreas { get; set; } = null!;
        public DbSet<LearningOutcome> LearningOutcomes { get; set; } = null!;
        public DbSet<ContactInfo> ContactInfos { get; set; } = null!;
        public DbSet<Faculty> Faculties { get; set; } = null!;
        
        // Convocatorias
        public DbSet<Company> Companies { get; set; } = null!;
        public DbSet<Convocatoria> Convocatorias { get; set; } = null!;
        public DbSet<ConvocatoriaRequirement> ConvocatoriaRequirements { get; set; } = null!;
        public DbSet<ConvocatoriaActividad> ConvocatoriaActividades { get; set; } = null!;
        public DbSet<ConvocatoriaRequisitoVacante> ConvocatoriaRequisitosVacante { get; set; } = null!;
        public DbSet<ConvocatoriaPasoPostulacion> ConvocatoriaPasosPostulacion { get; set; } = null!;
        public DbSet<ProgramaRequerido> ProgramasRequeridos { get; set; } = null!;
        public DbSet<ConvocatoriaProgramaRequerido> ConvocatoriaProgramasRequeridos { get; set; } = null!;
        public DbSet<ResumeSubmission> ResumeSubmissions { get; set; } = null!;
        
        // Authentication
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Role> Roles { get; set; } = null!;
        public DbSet<Permission> Permissions { get; set; } = null!;
        public DbSet<UserRole> UserRoles { get; set; } = null!;
        public DbSet<RolePermission> RolePermissions { get; set; } = null!;
        public DbSet<LoginAuditLog> LoginAuditLogs { get; set; } = null!;
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Accreditation>()
                .HasOne<AcademicProgram>()
                .WithMany(p => p.Accreditations)
                .HasForeignKey(a => a.AcademicProgramId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<AcademicProgram>()
                .HasOne(p => p.QualifiedRegistry)
                .WithOne()
                .HasForeignKey<QualifiedRegistry>(qr => qr.AcademicProgramId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OccupationalArea>()
                .HasOne<AcademicProgram>()
                .WithMany(p => p.OccupationalProfile)
                .HasForeignKey(o => o.AcademicProgramId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<LearningOutcome>()
                .HasOne<AcademicProgram>()
                .WithMany(p => p.LearningOutcomes)
                .HasForeignKey(lo => lo.AcademicProgramId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<AcademicProgram>()
                .HasOne(p => p.Contact)
                .WithOne()
                .HasForeignKey<ContactInfo>(c => c.AcademicProgramId)
                .OnDelete(DeleteBehavior.Cascade);
            
            modelBuilder.Entity<AcademicProgram>()
                .HasOne(p => p.Faculty)
                .WithMany(f => f.Programs)
                .HasForeignKey(p => p.FacultyId)
                .OnDelete(DeleteBehavior.Restrict);
            
            modelBuilder.Entity<Convocatoria>()
                .HasOne(c => c.Company)
                .WithMany(comp => comp.Convocatorias)
                .HasForeignKey(c => c.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
            
            modelBuilder.Entity<Convocatoria>()
                .HasIndex(c => new { c.Status, c.EndDate });
            
            modelBuilder.Entity<Convocatoria>()
                .HasIndex(c => c.Status);

            modelBuilder.Entity<ConvocatoriaRequirement>()
                .HasOne(r => r.Convocatoria)
                .WithMany(c => c.Requirements)
                .HasForeignKey(r => r.ConvocatoriaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ConvocatoriaActividad>()
                .HasOne(a => a.Convocatoria)
                .WithMany(c => c.Actividades)
                .HasForeignKey(a => a.ConvocatoriaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ConvocatoriaRequisitoVacante>()
                .HasOne(r => r.Convocatoria)
                .WithMany(c => c.RequisitosVacante)
                .HasForeignKey(r => r.ConvocatoriaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ConvocatoriaPasoPostulacion>()
                .HasOne(p => p.Convocatoria)
                .WithMany(c => c.PasosPostulacion)
                .HasForeignKey(p => p.ConvocatoriaId)
                .OnDelete(DeleteBehavior.Cascade);
            
            modelBuilder.Entity<ConvocatoriaProgramaRequerido>()
                .HasKey(cp => cp.Id);

            modelBuilder.Entity<ConvocatoriaProgramaRequerido>()
                .HasOne(cp => cp.Convocatoria)
                .WithMany(c => c.ConvocatoriaProgramas)
                .HasForeignKey(cp => cp.ConvocatoriaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ConvocatoriaProgramaRequerido>()
                .HasOne(cp => cp.ProgramaRequerido)
                .WithMany(p => p.ConvocatoriaProgramas)
                .HasForeignKey(cp => cp.ProgramaRequeridoId)
                .OnDelete(DeleteBehavior.Restrict);
            
            modelBuilder.Entity<ConvocatoriaProgramaRequerido>()
                .HasIndex(cp => new { cp.ConvocatoriaId, cp.ProgramaRequeridoId })
                .IsUnique();
            
            modelBuilder.Entity<ResumeSubmission>()
                .HasOne(r => r.Convocatoria)
                .WithMany(c => c.ResumeSubmissions)
                .HasForeignKey(r => r.ConvocatoriaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ResumeSubmission>()
                .Property(r => r.StudentName)
                .HasMaxLength(200)
                .IsRequired();

            modelBuilder.Entity<ResumeSubmission>()
                .Property(r => r.StudentCode)
                .HasMaxLength(50);

            modelBuilder.Entity<ResumeSubmission>()
                .Property(r => r.IdentificationNumber)
                .HasMaxLength(50);

            modelBuilder.Entity<ResumeSubmission>()
                .Property(r => r.ResumeFilePath)
                .HasMaxLength(500)
                .IsRequired();
            
            modelBuilder.Entity<ResumeSubmission>()
                .HasIndex(r => r.ConvocatoriaId);
            
            modelBuilder.Entity<ResumeSubmission>()
                .HasIndex(r => new { r.ConvocatoriaId, r.CreatedAt });
            
            modelBuilder.Entity<ProgramaRequerido>()
                .HasOne(p => p.Faculty)
                .WithMany(f => f.ProgramasRequeridos)
                .HasForeignKey(p => p.FacultyId)
                .OnDelete(DeleteBehavior.Restrict);
            
            modelBuilder.Entity<ModalityRequirement>()
                .HasOne(r => r.Modality)
                .WithMany(m => m.Requirements)
                .HasForeignKey(r => r.ModalityId)
                .OnDelete(DeleteBehavior.Cascade);
            
            modelBuilder.Entity<Modality>()
                .Property(m => m.Type)
                .HasConversion<int>();

            modelBuilder.Entity<Modality>()
                .HasIndex(m => m.Type);
            
            modelBuilder.Entity<StudentTestimony>()
                .HasOne(t => t.Student)
                .WithMany(s => s.Testimonies)
                .HasForeignKey(t => t.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StudentTestimony>()
                .HasOne(t => t.ProgramaRequerido)
                .WithMany()
                .HasForeignKey(t => t.ProgramaRequeridoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StudentTestimony>()
                .HasOne(t => t.TestimonyCompany)
                .WithMany(c => c.Testimonies)
                .HasForeignKey(t => t.TestimonyCompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StudentTestimonyVideo>()
                .HasOne(v => v.StudentTestimony)
                .WithMany(t => t.Videos)
                .HasForeignKey(v => v.StudentTestimonyId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<StudentTestimonyGalleryImage>()
                .HasOne(g => g.StudentTestimony)
                .WithMany(t => t.GalleryImages)
                .HasForeignKey(g => g.StudentTestimonyId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<StudentTestimonyAchievement>()
                .HasOne(a => a.StudentTestimony)
                .WithMany(t => t.Achievements)
                .HasForeignKey(a => a.StudentTestimonyId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<StudentTestimonyRecommendation>()
                .HasOne(r => r.StudentTestimony)
                .WithMany(t => t.Recommendations)
                .HasForeignKey(r => r.StudentTestimonyId)
                .OnDelete(DeleteBehavior.Cascade);
            
            modelBuilder.Entity<Statistic>()
                .HasIndex(s => new { s.Type, s.Key })
                .IsUnique();
            
            modelBuilder.Entity<Statistic>()
                .Property(s => s.Type)
                .HasConversion<int>();
            
            modelBuilder.Entity<CalendarEvent>()
                .HasIndex(c => c.Type);
            
            modelBuilder.Entity<AcademicDate>()
                .HasIndex(a => a.Type);
            
            modelBuilder.Entity<CalendarEvent>()
                .Property(c => c.Type)
                .HasConversion<int>();
            
            modelBuilder.Entity<AcademicDate>()
                .Property(a => a.Type)
                .HasConversion<int>();
            
            modelBuilder.Entity<Modality>()
                .Property(m => m.Title)
                .HasMaxLength(200);
            
            modelBuilder.Entity<Modality>()
                .Property(m => m.Duration)
                .HasMaxLength(100);
            
            modelBuilder.Entity<Modality>()
                .Property(m => m.Description)
                .HasMaxLength(500);
            
            modelBuilder.Entity<Modality>()
                .Property(m => m.Color)
                .HasMaxLength(50);
            
            modelBuilder.Entity<Modality>()
                .Property(m => m.IconName)
                .HasMaxLength(100);
            
            modelBuilder.Entity<Modality>()
                .Property(m => m.FullDescription)
                .HasMaxLength(5000);
            
            modelBuilder.Entity<Modality>()
                .Property(m => m.FilePath)
                .HasMaxLength(500);
            
            modelBuilder.Entity<Modality>()
                .Property(m => m.Type)
                .HasConversion<int>();
            
            modelBuilder.Entity<TeamMember>()
                .Property(t => t.Name)
                .HasMaxLength(200)
                .IsRequired();
            
            modelBuilder.Entity<TeamMember>()
                .Property(t => t.Role)
                .HasMaxLength(200)
                .IsRequired();
            
            modelBuilder.Entity<TeamMember>()
                .Property(t => t.Description)
                .HasMaxLength(1000);
            
            modelBuilder.Entity<TeamMember>()
                .Property(t => t.ImageUrl)
                .HasMaxLength(500);
            
            modelBuilder.Entity<FeaturedPeriod>()
                .Property(p => p.Name)
                .HasMaxLength(100)
                .IsRequired();

            modelBuilder.Entity<FeaturedPeriod>()
                .HasIndex(p => p.Name)
                .IsUnique();

            modelBuilder.Entity<AllyCompany>()
                .Property(c => c.Name)
                .HasMaxLength(200)
                .IsRequired();

            modelBuilder.Entity<AllyCompany>()
                .Property(c => c.LogoUrl)
                .HasMaxLength(500);

            modelBuilder.Entity<AllyCompany>()
                .Property(c => c.WebsiteUrl)
                .HasMaxLength(500);

            modelBuilder.Entity<AllyCompany>()
                .Property(c => c.Description)
                .HasMaxLength(500);

            modelBuilder.Entity<AllyCompany>()
                .HasIndex(c => c.Name)
                .IsUnique();

            modelBuilder.Entity<FeaturedPeriodTopCompany>()
                .HasOne(tp => tp.FeaturedPeriod)
                .WithMany(p => p.TopCompanies)
                .HasForeignKey(tp => tp.FeaturedPeriodId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<FeaturedPeriodTopCompany>()
                .HasOne(tp => tp.AllyCompany)
                .WithMany(c => c.TopCompanyPeriods)
                .HasForeignKey(tp => tp.AllyCompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<FeaturedPeriodTopCompany>()
                .HasIndex(tp => tp.FeaturedPeriodId)
                .IsUnique();

            modelBuilder.Entity<FeaturedPeriodCompany>()
                .HasOne(fp => fp.FeaturedPeriod)
                .WithMany(p => p.FeaturedCompanies)
                .HasForeignKey(fp => fp.FeaturedPeriodId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<FeaturedPeriodCompany>()
                .HasOne(fp => fp.AllyCompany)
                .WithMany(c => c.FeaturedPeriods)
                .HasForeignKey(fp => fp.AllyCompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<FeaturedPeriodCompany>()
                .HasIndex(fp => new { fp.FeaturedPeriodId, fp.AllyCompanyId })
                .IsUnique();
            
            modelBuilder.Entity<TutorGuideResource>()
                .Property(r => r.Title)
                .HasMaxLength(200)
                .IsRequired();

            modelBuilder.Entity<TutorGuideResource>()
                .Property(r => r.IconName)
                .HasMaxLength(50);

            modelBuilder.Entity<TutorGuideResource>()
                .Property(r => r.FilePath)
                .HasMaxLength(500);

            modelBuilder.Entity<TutorGuideResource>()
                .Property(r => r.VideoUrl)
                .HasMaxLength(500);
            
            modelBuilder.Entity<TutorGuideResource>()
                .Property(r => r.ResourceType)
                .HasConversion<int>();
            
            modelBuilder.Entity<TutorGuideResource>()
                .HasIndex(r => new { r.ColumnNumber, r.ResourceType });
            
            modelBuilder.Entity<GedopracVideoResource>()
                .Property(v => v.Title)
                .HasMaxLength(200)
                .IsRequired();

            modelBuilder.Entity<GedopracVideoResource>()
                .Property(v => v.Description)
                .HasMaxLength(500);

            modelBuilder.Entity<GedopracVideoResource>()
                .Property(v => v.FileUrl)
                .HasMaxLength(500)
                .IsRequired();

            modelBuilder.Entity<GedopracVideoResource>()
                .Property(v => v.ThumbnailUrl)
                .HasMaxLength(500);

            modelBuilder.Entity<GedopracVideoResource>()
                .Property(v => v.Duration)
                .HasMaxLength(50);
            
            modelBuilder.Entity<GedopracVideoResource>()
                .Property(v => v.CardType)
                .HasConversion<int>();
            
            modelBuilder.Entity<GedopracVideoResource>()
                .HasIndex(v => v.CardType);
            
            modelBuilder.Entity<GedopracDocumentResource>()
                .Property(d => d.Title)
                .HasMaxLength(200)
                .IsRequired();

            modelBuilder.Entity<GedopracDocumentResource>()
                .Property(d => d.Description)
                .HasMaxLength(500);

            modelBuilder.Entity<GedopracDocumentResource>()
                .Property(d => d.FileUrl)
                .HasMaxLength(500)
                .IsRequired();
            
            modelBuilder.Entity<GedopracDocumentResource>()
                .Property(d => d.CardType)
                .HasConversion<int>();

            modelBuilder.Entity<GedopracDocumentResource>()
                .Property(d => d.Category)
                .HasConversion<int>();
            
            modelBuilder.Entity<GedopracDocumentResource>()
                .HasIndex(d => new { d.CardType, d.Category });
            
            modelBuilder.Entity<IntershipRegulation>()
                .Property(r => r.Title)
                .HasMaxLength(200)
                .IsRequired();

            modelBuilder.Entity<IntershipRegulation>()
                .Property(r => r.IconName)
                .HasMaxLength(100)
                .IsRequired();

            modelBuilder.Entity<IntershipRegulation>()
                .Property(r => r.FilePath)
                .HasMaxLength(500)
                .IsRequired();
            
            modelBuilder.Entity<IntershipRegulation>()
                .HasIndex(r => r.ColumnNumber);
            
            modelBuilder.Entity<User>()
                .Property(u => u.Username)
                .HasMaxLength(200)
                .IsRequired();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<User>()
                .Property(u => u.Email)
                .HasMaxLength(200)
                .IsRequired();

            modelBuilder.Entity<User>()
                .Property(u => u.RefreshTokenHash)
                .HasMaxLength(500);
            
            modelBuilder.Entity<Role>()
                .Property(r => r.Name)
                .HasMaxLength(100)
                .IsRequired();

            modelBuilder.Entity<Role>()
                .HasIndex(r => r.Name)
                .IsUnique();

            modelBuilder.Entity<Role>()
                .Property(r => r.Description)
                .HasMaxLength(500);
            
            modelBuilder.Entity<Permission>()
                .Property(p => p.Name)
                .HasMaxLength(100)
                .IsRequired();

            modelBuilder.Entity<Permission>()
                .HasIndex(p => p.Name)
                .IsUnique();

            modelBuilder.Entity<Permission>()
                .Property(p => p.Description)
                .HasMaxLength(500);
            
            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(ur => ur.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.Role)
                .WithMany(r => r.UserRoles)
                .HasForeignKey(ur => ur.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UserRole>()
                .HasIndex(ur => new { ur.UserId, ur.RoleId })
                .IsUnique();
            
            modelBuilder.Entity<RolePermission>()
                .HasOne(rp => rp.Role)
                .WithMany(r => r.RolePermissions)
                .HasForeignKey(rp => rp.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RolePermission>()
                .HasOne(rp => rp.Permission)
                .WithMany(p => p.RolePermissions)
                .HasForeignKey(rp => rp.PermissionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RolePermission>()
                .HasIndex(rp => new { rp.RoleId, rp.PermissionId })
                .IsUnique();
            
            modelBuilder.Entity<LoginAuditLog>()
                .Property(l => l.Username)
                .HasMaxLength(200)
                .IsRequired();

            modelBuilder.Entity<LoginAuditLog>()
                .Property(l => l.IpAddress)
                .HasMaxLength(50)
                .IsRequired();

            modelBuilder.Entity<LoginAuditLog>()
                .Property(l => l.UserAgent)
                .HasMaxLength(500);

            modelBuilder.Entity<LoginAuditLog>()
                .Property(l => l.FailureReason)
                .HasMaxLength(500);

            modelBuilder.Entity<LoginAuditLog>()
                .HasOne(l => l.User)
                .WithMany(u => u.LoginAuditLogs)
                .HasForeignKey(l => l.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<LoginAuditLog>()
                .HasIndex(l => l.Timestamp);

            modelBuilder.Entity<LoginAuditLog>()
                .HasIndex(l => new { l.Username, l.Timestamp });
            
            modelBuilder.Entity<PrePracticasVideoResource>()
                .Property(v => v.Title)
                .HasMaxLength(200)
                .IsRequired();

            modelBuilder.Entity<PrePracticasVideoResource>()
                .Property(v => v.Description)
                .HasMaxLength(500);

            modelBuilder.Entity<PrePracticasVideoResource>()
                .Property(v => v.VideoUrl)
                .HasMaxLength(500)
                .IsRequired();

            modelBuilder.Entity<PrePracticasVideoResource>()
                .Property(v => v.ThumbnailUrl)
                .HasMaxLength(500);

            modelBuilder.Entity<PrePracticasVideoResource>()
                .Property(v => v.Duration)
                .HasMaxLength(50);
            
            modelBuilder.Entity<PrePracticasDocumentResource>()
                .Property(d => d.Title)
                .HasMaxLength(200)
                .IsRequired();

            modelBuilder.Entity<PrePracticasDocumentResource>()
                .Property(d => d.Description)
                .HasMaxLength(500);

            modelBuilder.Entity<PrePracticasDocumentResource>()
                .Property(d => d.FileUrl)
                .HasMaxLength(500)
                .IsRequired();
            
            modelBuilder.Entity<PrePracticasDocumentResource>()
                .Property(d => d.ResourceType)
                .HasConversion<int>();
            
            modelBuilder.Entity<PrePracticasDocumentResource>()
                .HasIndex(d => d.ResourceType);
            
            modelBuilder.Entity<StepResource>()
                .Property(r => r.Title)
                .HasMaxLength(150)
                .IsRequired();

            modelBuilder.Entity<StepResource>()
                .Property(r => r.FileUrl)
                .HasMaxLength(500)
                .IsRequired();

            modelBuilder.Entity<StepResource>()
                .Property(r => r.IconName)
                .HasMaxLength(100);
            
            modelBuilder.Entity<StepResource>()
                .Property(r => r.ResourceType)
                .HasConversion<int>();
            
            modelBuilder.Entity<StepResource>()
                .HasIndex(r => new { r.ResourceType, r.StepNumber });
            
            modelBuilder.Entity<StepResourceDetail>()
                .Property(d => d.Subtitle)
                .HasMaxLength(200);

            modelBuilder.Entity<StepResourceDetail>()
                .Property(d => d.Description)
                .HasMaxLength(2000);

            modelBuilder.Entity<StepResourceDetail>()
                .Property(d => d.Tips)
                .HasMaxLength(1000);

            modelBuilder.Entity<StepResourceDetail>()
                .Property(d => d.Color)
                .HasMaxLength(50);

            modelBuilder.Entity<StepResourceDetail>()
                .Property(d => d.Actions)
                .HasMaxLength(1000);
            
            modelBuilder.Entity<StepResourceDetail>()
                .HasOne(d => d.StepResource)
                .WithOne(r => r.Detail)
                .HasForeignKey<StepResourceDetail>(d => d.StepResourceId)
                .OnDelete(DeleteBehavior.Cascade);
            
            modelBuilder.Entity<HeroImage>()
                .Property(h => h.ImageUrl)
                .HasMaxLength(500)
                .IsRequired();

            modelBuilder.Entity<HeroImage>()
                .Property(h => h.Title)
                .HasMaxLength(200);
            
            modelBuilder.Entity<HeroImage>()
                .Property(h => h.Type)
                .HasConversion<int>();
            
            modelBuilder.Entity<HeroImage>()
                .HasIndex(h => h.Type);
            
            modelBuilder.Entity<HeroImage>()
                .HasIndex(h => new { h.Type, h.Order });
        }
    }
}
