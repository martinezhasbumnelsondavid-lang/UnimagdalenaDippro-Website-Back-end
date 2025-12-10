using AutoMapper;
using Microsoft.EntityFrameworkCore;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.DTOs;
using dippro_website_backEnd.Models;

public class StudentTestimonyService : IStudentTestimonyService
{
    private readonly SliderDbContext _context;
    private readonly IMapper _mapper;

    public StudentTestimonyService(SliderDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<StudentTestimonyResponseDTO>> GetAllAsync()
    {
        var testimonies = await _context.StudentTestimonies
            .AsNoTracking()
            .Include(t => t.Student)
            .Include(t => t.ProgramaRequerido)
                .ThenInclude(p => p.Faculty)
            .Include(t => t.TestimonyCompany)
            .Include(t => t.Videos)
            .Include(t => t.GalleryImages)
            .Include(t => t.Achievements)
            .Include(t => t.Recommendations)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

        return _mapper.Map<List<StudentTestimonyResponseDTO>>(testimonies);
    }

    public async Task<StudentTestimonyResponseDTO?> GetByIdAsync(int id)
    {
        var testimony = await _context.StudentTestimonies
            .AsNoTracking()
            .Include(t => t.Student)
            .Include(t => t.ProgramaRequerido)
                .ThenInclude(p => p.Faculty)
            .Include(t => t.TestimonyCompany)
            .Include(t => t.Videos)
            .Include(t => t.GalleryImages)
            .Include(t => t.Achievements)
            .Include(t => t.Recommendations)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (testimony == null)
            return null;

        return _mapper.Map<StudentTestimonyResponseDTO>(testimony);
    }

    public async Task<StudentTestimonyResponseDTO> CreateAsync(StudentTestimonyCreateDTO dto)
    {
        // Validar que el estudiante existe
        var student = await _context.Students.FindAsync(dto.StudentId);
        if (student == null)
            throw new Exception("El estudiante no existe.");

        // Validar que el programa requerido existe
        var programa = await _context.ProgramasRequeridos.FindAsync(dto.ProgramaRequeridoId);
        if (programa == null)
            throw new Exception("El programa requerido no existe.");

        // Validar que la compañía existe
        var company = await _context.TestimonyCompanies.FindAsync(dto.TestimonyCompanyId);
        if (company == null)
            throw new Exception("La compañía no existe.");

        var testimony = _mapper.Map<StudentTestimony>(dto);
        
        testimony.Videos.Clear();
        testimony.GalleryImages.Clear();
        testimony.Achievements.Clear();
        testimony.Recommendations.Clear();

        _context.StudentTestimonies.Add(testimony);
        await _context.SaveChangesAsync();

        // Procesar y agregar videos con normalización de URLs de YouTube
        if (dto.Videos != null && dto.Videos.Any())
        {
            foreach (var videoDto in dto.Videos)
            {
                var normalizedVideo = NormalizeYouTubeUrl(videoDto.VideoUrl, videoDto.VideoThumbnailUrl);
                var video = new StudentTestimonyVideo
                {
                    VideoUrl = normalizedVideo.VideoUrl,
                    VideoThumbnailUrl = normalizedVideo.ThumbnailUrl,
                    Order = videoDto.Order,
                    StudentTestimonyId = testimony.Id
                };
                _context.StudentTestimonyVideos.Add(video);
            }
        }
        
        if (dto.GalleryImages != null && dto.GalleryImages.Any())
        {
            foreach (var imageDto in dto.GalleryImages)
            {
                var galleryImage = new StudentTestimonyGalleryImage
                {
                    ImageUrl = imageDto.ImageUrl,
                    Order = imageDto.Order,
                    StudentTestimonyId = testimony.Id
                };
                _context.StudentTestimonyGalleryImages.Add(galleryImage);
            }
        }
        
        if (dto.Achievements != null && dto.Achievements.Any())
        {
            foreach (var achievementDto in dto.Achievements)
            {
                var achievement = new StudentTestimonyAchievement
                {
                    Description = achievementDto.Description,
                    Order = achievementDto.Order,
                    StudentTestimonyId = testimony.Id
                };
                _context.StudentTestimonyAchievements.Add(achievement);
            }
        }
        
        if (dto.Recommendations != null && dto.Recommendations.Any())
        {
            foreach (var recommendationDto in dto.Recommendations)
            {
                var recommendation = new StudentTestimonyRecommendation
                {
                    Description = recommendationDto.Description,
                    Order = recommendationDto.Order,
                    StudentTestimonyId = testimony.Id
                };
                _context.StudentTestimonyRecommendations.Add(recommendation);
            }
        }

        await _context.SaveChangesAsync();
        
        await ReloadTestimonyRelationsAsync(testimony);

        return _mapper.Map<StudentTestimonyResponseDTO>(testimony);
    }

    public async Task<StudentTestimonyResponseDTO> UpdateAsync(int id, StudentTestimonyUpdateDTO dto)
    {
        var testimony = await _context.StudentTestimonies
            .Include(t => t.Videos)
            .Include(t => t.GalleryImages)
            .Include(t => t.Achievements)
            .Include(t => t.Recommendations)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (testimony == null)
            throw new Exception("Testimonio no encontrado.");

        // Validar que el estudiante existe
        var student = await _context.Students.FindAsync(dto.StudentId);
        if (student == null)
            throw new Exception("El estudiante no existe.");

        // Validar que el programa requerido existe
        var programa = await _context.ProgramasRequeridos.FindAsync(dto.ProgramaRequeridoId);
        if (programa == null)
            throw new Exception("El programa requerido no existe.");

        // Validar que la compañía existe
        var company = await _context.TestimonyCompanies.FindAsync(dto.TestimonyCompanyId);
        if (company == null)
            throw new Exception("La compañía no existe.");

        // Actualizar propiedades básicas
        testimony.StudentId = dto.StudentId;
        testimony.ProgramaRequeridoId = dto.ProgramaRequeridoId;
        testimony.TestimonyCompanyId = dto.TestimonyCompanyId;
        testimony.Duration = dto.Duration;
        testimony.ShortText = dto.ShortText;
        testimony.FullText = dto.FullText;
        testimony.UpdatedAt = DateTime.UtcNow;

        // Actualizar Videos - Eliminar existentes y agregar nuevos
        var existingVideos = await _context.StudentTestimonyVideos
            .Where(v => v.StudentTestimonyId == id)
            .ToListAsync();
        _context.StudentTestimonyVideos.RemoveRange(existingVideos);
        
        if (dto.Videos != null && dto.Videos.Any())
        {
            foreach (var videoDto in dto.Videos)
            {
                var normalizedVideo = NormalizeYouTubeUrl(videoDto.VideoUrl, videoDto.VideoThumbnailUrl);
                var video = new StudentTestimonyVideo
                {
                    VideoUrl = normalizedVideo.VideoUrl,
                    VideoThumbnailUrl = normalizedVideo.ThumbnailUrl,
                    Order = videoDto.Order,
                    StudentTestimonyId = testimony.Id
                };
                _context.StudentTestimonyVideos.Add(video);
            }
        }

        // Eliminar existentes y agregar nuevos
        var existingGalleryImages = await _context.StudentTestimonyGalleryImages
            .Where(g => g.StudentTestimonyId == id)
            .ToListAsync();
        _context.StudentTestimonyGalleryImages.RemoveRange(existingGalleryImages);
        
        if (dto.GalleryImages != null && dto.GalleryImages.Any())
        {
            foreach (var imageDto in dto.GalleryImages)
            {
                var galleryImage = new StudentTestimonyGalleryImage
                {
                    ImageUrl = imageDto.ImageUrl,
                    Order = imageDto.Order,
                    StudentTestimonyId = testimony.Id
                };
                _context.StudentTestimonyGalleryImages.Add(galleryImage);
            }
        }

        var existingAchievements = await _context.StudentTestimonyAchievements
            .Where(a => a.StudentTestimonyId == id)
            .ToListAsync();
        _context.StudentTestimonyAchievements.RemoveRange(existingAchievements);
        
        if (dto.Achievements != null && dto.Achievements.Any())
        {
            foreach (var achievementDto in dto.Achievements)
            {
                var achievement = new StudentTestimonyAchievement
                {
                    Description = achievementDto.Description,
                    Order = achievementDto.Order,
                    StudentTestimonyId = testimony.Id
                };
                _context.StudentTestimonyAchievements.Add(achievement);
            }
        }

        var existingRecommendations = await _context.StudentTestimonyRecommendations
            .Where(r => r.StudentTestimonyId == id)
            .ToListAsync();
        _context.StudentTestimonyRecommendations.RemoveRange(existingRecommendations);
        
        if (dto.Recommendations != null && dto.Recommendations.Any())
        {
            foreach (var recommendationDto in dto.Recommendations)
            {
                var recommendation = new StudentTestimonyRecommendation
                {
                    Description = recommendationDto.Description,
                    Order = recommendationDto.Order,
                    StudentTestimonyId = testimony.Id
                };
                _context.StudentTestimonyRecommendations.Add(recommendation);
            }
        }

        await _context.SaveChangesAsync();
        
        await ReloadTestimonyRelationsAsync(testimony);

        return _mapper.Map<StudentTestimonyResponseDTO>(testimony);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var testimony = await _context.StudentTestimonies
            .Include(t => t.GalleryImages)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (testimony == null)
            return false;

        _context.StudentTestimonies.Remove(testimony);
        await _context.SaveChangesAsync();

        return true;
    }

    private async Task ReloadTestimonyRelationsAsync(StudentTestimony testimony)
    {
        await _context.Entry(testimony)
            .Reference(t => t.Student)
            .LoadAsync();
        await _context.Entry(testimony)
            .Reference(t => t.ProgramaRequerido)
            .LoadAsync();
        await _context.Entry(testimony)
            .Reference(t => t.TestimonyCompany)
            .LoadAsync();
        await _context.Entry(testimony)
            .Collection(t => t.Videos)
            .LoadAsync();
        await _context.Entry(testimony)
            .Collection(t => t.GalleryImages)
            .LoadAsync();
        await _context.Entry(testimony)
            .Collection(t => t.Achievements)
            .LoadAsync();
        await _context.Entry(testimony)
            .Collection(t => t.Recommendations)
            .LoadAsync();
        
        await _context.Entry(testimony.ProgramaRequerido)
            .Reference(p => p.Faculty)
            .LoadAsync();
    }

    private (string VideoUrl, string? ThumbnailUrl) NormalizeYouTubeUrl(string videoUrl, string? providedThumbnail = null)
    {
        if (string.IsNullOrEmpty(videoUrl))
            return (videoUrl, providedThumbnail);

        string? videoId = null;
        string? finalThumbnail = providedThumbnail;

        // Detectar el ID según el formato
        if (videoUrl.Contains("watch?v="))
            videoId = videoUrl.Split("watch?v=").Last().Split('&').First();
        else if (videoUrl.Contains("youtu.be/"))
            videoId = videoUrl.Split("youtu.be/").Last().Split('?').First();
        else if (videoUrl.Contains("/embed/"))
            videoId = videoUrl.Split("/embed/").Last().Split('?').First();

        if (!string.IsNullOrEmpty(videoId))
        {
            // Normalizar la URL
            videoUrl = $"https://www.youtube.com/embed/{videoId}";

            // Si no viene miniatura, generarla automáticamente
            if (string.IsNullOrEmpty(finalThumbnail))
                finalThumbnail = $"https://img.youtube.com/vi/{videoId}/maxresdefault.jpg";
        }

        return (videoUrl, finalThumbnail);
    }
}

