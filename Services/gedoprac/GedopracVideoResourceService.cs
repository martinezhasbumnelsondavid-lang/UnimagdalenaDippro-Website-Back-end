using AutoMapper;
using AutoMapper.QueryableExtensions;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.DTOs.Gedoprac;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.Services.Interfaces.Gedoprac;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace dippro_website_backEnd.Services
{
    public class GedopracVideoResourceService : IGedopracVideoResourceService
    {
        private readonly SliderDbContext _context;
        private readonly IMapper _mapper;

        public GedopracVideoResourceService(SliderDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<GedopracVideoResourceResponseDTO>> GetAllAsync(GedopracCardType? cardType = null)
        {
            var query = _context.GedopracVideoResources
                .AsNoTracking()
                .AsQueryable();

            if (cardType.HasValue)
                query = query.Where(v => v.CardType == cardType.Value);

            return await query
                .OrderByDescending(v => v.CreatedAt)
                .ProjectTo<GedopracVideoResourceResponseDTO>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<GedopracVideoResourceResponseDTO?> GetByIdAsync(int id)
        {
            var video = await _context.GedopracVideoResources.FindAsync(id);
            return video == null ? null : _mapper.Map<GedopracVideoResourceResponseDTO>(video);
        }

        public async Task<GedopracVideoResourceResponseDTO> CreateAsync(GedopracVideoResourceCreateDTO dto)
        {
            var video = _mapper.Map<GedopracVideoResource>(dto);

            // Normalizar URL de YouTube y generar thumbnail si es necesario
            var normalized = NormalizeYouTubeUrl(dto.FileUrl, dto.ThumbnailUrl);
            video.FileUrl = normalized.VideoUrl;
            video.ThumbnailUrl = normalized.ThumbnailUrl;

            _context.GedopracVideoResources.Add(video);
            await _context.SaveChangesAsync();

            return _mapper.Map<GedopracVideoResourceResponseDTO>(video);
        }

        public async Task<GedopracVideoResourceResponseDTO?> UpdateAsync(int id, GedopracVideoResourceUpdateDTO dto)
        {
            var video = await _context.GedopracVideoResources.FindAsync(id);
            if (video == null)
                return null;

            _mapper.Map(dto, video);

            // Normalizar URL de YouTube y generar thumbnail si es necesario
            var normalized = NormalizeYouTubeUrl(dto.FileUrl, dto.ThumbnailUrl);
            video.FileUrl = normalized.VideoUrl;
            video.ThumbnailUrl = normalized.ThumbnailUrl;
            video.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return _mapper.Map<GedopracVideoResourceResponseDTO>(video);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var video = await _context.GedopracVideoResources.FindAsync(id);
            if (video == null)
                return false;

            _context.GedopracVideoResources.Remove(video);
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

            return null;
        }

        #endregion
    }
}

