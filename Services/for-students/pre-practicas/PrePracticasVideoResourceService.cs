using AutoMapper;
using AutoMapper.QueryableExtensions;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.DTOs.PrePracticas;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.Services.Interfaces.PrePracticas;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace dippro_website_backEnd.Services.PrePracticas
{
    public class PrePracticasVideoResourceService : IPrePracticasVideoResourceService
    {
        private readonly SliderDbContext _context;
        private readonly IMapper _mapper;

        public PrePracticasVideoResourceService(SliderDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<PrePracticasVideoResourceResponseDTO>> GetAllAsync()
        {
            return await _context.PrePracticasVideoResources
                .AsNoTracking()
                .OrderByDescending(v => v.CreatedAt)
                .ProjectTo<PrePracticasVideoResourceResponseDTO>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<PrePracticasVideoResourceResponseDTO?> GetByIdAsync(int id)
        {
            var video = await _context.PrePracticasVideoResources.FindAsync(id);
            return video == null ? null : _mapper.Map<PrePracticasVideoResourceResponseDTO>(video);
        }

        public async Task<PrePracticasVideoResourceResponseDTO> CreateAsync(PrePracticasVideoResourceCreateDTO dto)
        {
            var video = _mapper.Map<PrePracticasVideoResource>(dto);

            // Normalizar URL de YouTube y generar thumbnail si es necesario
            var normalized = NormalizeYouTubeUrl(dto.VideoUrl, dto.ThumbnailUrl);
            video.VideoUrl = normalized.VideoUrl;
            video.ThumbnailUrl = normalized.ThumbnailUrl;

            _context.PrePracticasVideoResources.Add(video);
            await _context.SaveChangesAsync();

            return _mapper.Map<PrePracticasVideoResourceResponseDTO>(video);
        }

        public async Task<PrePracticasVideoResourceResponseDTO?> UpdateAsync(int id, PrePracticasVideoResourceUpdateDTO dto)
        {
            var video = await _context.PrePracticasVideoResources.FindAsync(id);
            if (video == null)
                return null;

            _mapper.Map(dto, video);

            // Normalizar URL de YouTube y generar thumbnail si es necesario
            var normalized = NormalizeYouTubeUrl(dto.VideoUrl, dto.ThumbnailUrl);
            video.VideoUrl = normalized.VideoUrl;
            video.ThumbnailUrl = normalized.ThumbnailUrl;
            video.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return _mapper.Map<PrePracticasVideoResourceResponseDTO>(video);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var video = await _context.PrePracticasVideoResources.FindAsync(id);
            if (video == null)
                return false;

            _context.PrePracticasVideoResources.Remove(video);
            await _context.SaveChangesAsync();
            return true;
        }

        #region Helper Methods

        private (string VideoUrl, string? ThumbnailUrl) NormalizeYouTubeUrl(string videoUrl, string? providedThumbnail = null)
        {
            if (string.IsNullOrWhiteSpace(videoUrl))
                return (videoUrl, providedThumbnail);

            var videoId = ExtractYouTubeVideoId(videoUrl);
            if (string.IsNullOrEmpty(videoId))
                return (videoUrl, providedThumbnail); // Si no se puede extraer, retornar URL original

            // Normalizar la URL a formato embed
            var normalizedUrl = $"https://www.youtube.com/embed/{videoId}";

            // Si no viene miniatura, generarla automáticamente
            var thumbnail = providedThumbnail;
            if (string.IsNullOrEmpty(thumbnail))
                thumbnail = $"https://img.youtube.com/vi/{videoId}/maxresdefault.jpg";

            return (normalizedUrl, thumbnail);
        }

        private string? ExtractYouTubeVideoId(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return null;

            // Formato: https://www.youtube.com/watch?v=VIDEO_ID
            var watchMatch = Regex.Match(url, @"[?&]v=([^&]+)");
            if (watchMatch.Success)
                return watchMatch.Groups[1].Value;

            // Formato: https://www.youtube.com/embed/VIDEO_ID
            var embedMatch = Regex.Match(url, @"/embed/([^?&/]+)");
            if (embedMatch.Success)
                return embedMatch.Groups[1].Value;

            // Formato: https://youtu.be/VIDEO_ID
            var shortMatch = Regex.Match(url, @"youtu\.be/([^?&/]+)");
            if (shortMatch.Success)
                return shortMatch.Groups[1].Value;

            // Formato: https://www.youtube.com/v/VIDEO_ID
            var vMatch = Regex.Match(url, @"/v/([^?&/]+)");
            if (vMatch.Success)
                return vMatch.Groups[1].Value;

            // Formato: https://www.youtube.com/shorts/VIDEO_ID
            var shortsMatch = Regex.Match(url, @"youtube\.com/shorts/([^?&/]+)");
            if (shortsMatch.Success)
                return shortsMatch.Groups[1].Value;

            return null;
        }

        #endregion
    }
}

