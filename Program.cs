using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.Middleware;
using dippro_website_backEnd.Services;
using dippro_website_backEnd.Services.Auth;
using dippro_website_backEnd.Services.Interfaces;
using dippro_website_backEnd.Services.Interfaces.Auth;
using dippro_website_backEnd.Services.ForCompanies.FeaturedCompanies;
using dippro_website_backEnd.Services.Interfaces.ForCompanies.FeaturedCompanies;
using dippro_website_backEnd.Services.Interfaces.ForCompanies.TutorGuide;
using dippro_website_backEnd.Services.Interfaces.Gedoprac;
using dippro_website_backEnd.Services.Interfaces.PrePracticas;
using dippro_website_backEnd.Services.PrePracticas;
using dippro_website_backEnd.Services.Interfaces.Shared.StepResources;
using dippro_website_backEnd.Services.Shared.StepResources;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IAcademicProgramService, AcademicProgramService>();
builder.Services.AddScoped<IFacultyService, FacultyService>();
builder.Services.AddScoped<IConvocatoriaService, ConvocatoriaService>();
builder.Services.AddScoped<ICompanyService, CompanyService>();
builder.Services.AddScoped<IProgramaRequeridoService, ProgramaRequeridoService>();
builder.Services.AddScoped<IModalityService, ModalityService>();
builder.Services.AddScoped<ITeamService, TeamService>();

// Featured companies services
builder.Services.AddScoped<IFeaturedPeriodService, FeaturedPeriodService>();
builder.Services.AddScoped<IAllyCompanyService, AllyCompanyService>();
builder.Services.AddScoped<IFeaturedAssignmentService, FeaturedAssignmentService>();

// Statistics Services
builder.Services.AddScoped<IStatisticService, StatisticService>();

// Calendar Services
builder.Services.AddScoped<ICalendarEventService, CalendarEventService>();
builder.Services.AddScoped<IAcademicDateService, AcademicDateService>();

// Student Testimonies Services
builder.Services.AddScoped<IStudentTestimonyService, StudentTestimonyService>();
builder.Services.AddScoped<ITestimonyCompanyService, TestimonyCompanyService>();
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<IStudentTestimonyVideoService, StudentTestimonyVideoService>();
builder.Services.AddScoped<IStudentTestimonyGalleryImageService, StudentTestimonyGalleryImageService>();

// Tutor Guide Services
builder.Services.AddScoped<ITutorGuideResourceService, TutorGuideResourceService>();

// Gedoprac Services
builder.Services.AddScoped<IGedopracVideoResourceService, GedopracVideoResourceService>();
builder.Services.AddScoped<IGedopracDocumentResourceService, GedopracDocumentResourceService>();

// PrePracticas Services
builder.Services.AddScoped<IPrePracticasVideoResourceService, PrePracticasVideoResourceService>();
builder.Services.AddScoped<IPrePracticasDocumentResourceService, PrePracticasDocumentResourceService>();

// Step Resources Service (Unified)
builder.Services.AddScoped<IStepResourceService, StepResourceService>();

// Hero Images Service (Unified)
builder.Services.AddScoped<dippro_website_backEnd.Services.Interfaces.Shared.HeroImages.IHeroImageService, dippro_website_backEnd.Services.Shared.HeroImages.HeroImageService>();

// Intership Regulation Service
builder.Services.AddScoped<dippro_website_backEnd.Services.Interfaces.ForStudents.IntershipRegulation.IIntershipRegulationService, dippro_website_backEnd.Services.ForStudents.IntershipRegulation.IntershipRegulationService>();

// Resume Submission Service
builder.Services.AddScoped<dippro_website_backEnd.Services.Interfaces.Convocatorias.ResumeSubmissions.IResumeSubmissionService, dippro_website_backEnd.Services.Convocatorias.ResumeSubmissions.ResumeSubmissionService>();

// Authentication Services
builder.Services.AddHttpClient<IUnimagdalenaAuthService, UnimagdalenaAuthService>();
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();

// Configuration
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));
builder.Services.Configure<UnimagdalenaAuthSettings>(builder.Configuration.GetSection("UnimagdalenaAuth"));
builder.Services.Configure<SecuritySettings>(builder.Configuration.GetSection("Security"));

builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy =>
        {
            policy.WithOrigins(
                    "http://localhost:3000",  // Desarrollo local
                    "https://dippro-website-ijqi6dwzq-nelsonmartinezdh-9320s-projects.vercel.app",  // Producción Vercel (anterior)
                    "https://dippro-website-8mvrro5ys-nelsonmartinezdh-9320s-projects.vercel.app"  // Producción Vercel (actual)
                )
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
        });
});

// DbContext Pooling
builder.Services.AddDbContextPool<SliderDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")),
    poolSize: 128);

var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>();
if (jwtSettings == null || string.IsNullOrEmpty(jwtSettings.SecretKey))
{
    throw new InvalidOperationException("JWT SecretKey no está configurado. Por favor configúralo en appsettings.json");
}

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
        ValidateIssuer = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidateAudience = true,
        ValidAudience = jwtSettings.Audience,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero,
        RoleClaimType = ClaimTypes.Role,
        NameClaimType = ClaimTypes.Name
    };
    
    options.Events = new Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerEvents
    {
        OnTokenValidated = context =>
        {
            if (context.Principal?.Identity is ClaimsIdentity identity)
            {
                var roleClaimsFromJwt = context.Principal.FindAll("role").ToList();
                foreach (var roleClaim in roleClaimsFromJwt)
                {
                    if (!identity.HasClaim(ClaimTypes.Role, roleClaim.Value))
                    {
                        identity.AddClaim(new Claim(ClaimTypes.Role, roleClaim.Value));
                    }
                }
                
                var roleClaimsFromSystem = context.Principal.FindAll(ClaimTypes.Role).ToList();
                foreach (var roleClaim in roleClaimsFromSystem)
                {
                    if (!identity.HasClaim("role", roleClaim.Value))
                    {
                        identity.AddClaim(new Claim("role", roleClaim.Value));
                    }
                }
            }
            return Task.CompletedTask;
        }
    };
});

builder.Services.AddAuthorization();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.WriteIndented = true;
    });

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddControllers();

builder.WebHost.UseWebRoot("wwwroot");

var app = builder.Build();

app.UseCors("AllowReactApp");

// Middleware de seguridad
app.UseMiddleware<dippro_website_backEnd.Middleware.SecurityHeadersMiddleware>();
app.UseMiddleware<dippro_website_backEnd.Middleware.AuditLoggingMiddleware>();

app.UseStaticFiles();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapControllers();

// Seed database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<SliderDbContext>();
        await SeedData.SeedAsync(context);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Error al inicializar la base de datos");
    }
}

app.Run();
