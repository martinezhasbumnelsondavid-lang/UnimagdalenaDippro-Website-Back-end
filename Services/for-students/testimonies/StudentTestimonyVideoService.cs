using AutoMapper;
using Microsoft.EntityFrameworkCore;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.DTOs;
using dippro_website_backEnd.Models;

public class StudentTestimonyVideoService : IStudentTestimonyVideoService
{
    private readonly SliderDbContext _context;
    private readonly IMapper _mapper;

    public StudentTestimonyVideoService(SliderDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<StudentTestimonyVideoDTO>> GetAllByTestimonyIdAsync(int testimonyId)
    {
        var videos = await _context.StudentTestimonyVideos
            .Where(v => v.StudentTestimonyId == testimonyId)
            .OrderBy(v => v.Order)
            .ToListAsync();

        return _mapper.Map<List<StudentTestimonyVideoDTO>>(videos);
    }

    public async Task<StudentTestimonyVideoDTO?> GetByIdAsync(int id)
    {
        var video = await _context.StudentTestimonyVideos.FindAsync(id);

        if (video == null)
            return null;

        return _mapper.Map<StudentTestimonyVideoDTO>(video);
    }

    public async Task<StudentTestimonyVideoDTO> CreateAsync(int testimonyId, StudentTestimonyVideoCreateDTO dto)
    {
        // Validar que el testimonio existe
        var testimony = await _context.StudentTestimonies.FindAsync(testimonyId);
        if (testimony == null)
            throw new Exception("El testimonio no existe.");

        // Normalizar URL de YouTube
        var normalizedVideo = NormalizeYouTubeUrl(dto.VideoUrl, dto.VideoThumbnailUrl);

        var video = new StudentTestimonyVideo
        {
            StudentTestimonyId = testimonyId,
            VideoUrl = normalizedVideo.VideoUrl,
            VideoThumbnailUrl = normalizedVideo.ThumbnailUrl,
            Order = dto.Order
        };

        _context.StudentTestimonyVideos.Add(video);
        await _context.SaveChangesAsync();

        return _mapper.Map<StudentTestimonyVideoDTO>(video);
    }

    public async Task<StudentTestimonyVideoDTO> UpdateAsync(int id, StudentTestimonyVideoCreateDTO dto)
    {
        var video = await _context.StudentTestimonyVideos.FindAsync(id);

        if (video == null)
            throw new Exception("Video no encontrado.");

        // Normalizar URL de YouTube
        var normalizedVideo = NormalizeYouTubeUrl(dto.VideoUrl, dto.VideoThumbnailUrl);

        video.VideoUrl = normalizedVideo.VideoUrl;
        video.VideoThumbnailUrl = normalizedVideo.ThumbnailUrl;
        video.Order = dto.Order;

        await _context.SaveChangesAsync();

        return _mapper.Map<StudentTestimonyVideoDTO>(video);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var video = await _context.StudentTestimonyVideos.FindAsync(id);

        if (video == null)
            return false;

        _context.StudentTestimonyVideos.Remove(video);
        await _context.SaveChangesAsync();

        return true;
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
            // Normalizar la URL a formato embed
            videoUrl = $"https://www.youtube.com/embed/{videoId}";

            // Si no viene miniatura, generarla automáticamente
            if (string.IsNullOrEmpty(finalThumbnail))
                finalThumbnail = $"https://img.youtube.com/vi/{videoId}/maxresdefault.jpg";
        }

        return (videoUrl, finalThumbnail);
    }
}

