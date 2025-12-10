using AutoMapper;
using AutoMapper.QueryableExtensions;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.DTOs.ForCompanies.TutorGuide;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.Services.Interfaces.ForCompanies.TutorGuide;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace dippro_website_backEnd.Services
{
    public class TutorGuideResourceService : ITutorGuideResourceService
    {
        private readonly SliderDbContext _context;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _env;
        private const string UPLOAD_FOLDER = "uploads/tutor-guide";

        public TutorGuideResourceService(
            SliderDbContext context,
            IMapper mapper,
            IWebHostEnvironment env)
        {
            _context = context;
            _mapper = mapper;
            _env = env;
        }

        public async Task<List<TutorGuideResourceResponseDTO>> GetAllAsync(int? columnNumber = null, ResourceType? resourceType = null)
        {
            var query = _context.TutorGuideResources
                .AsNoTracking()
                .AsQueryable();

            if (columnNumber.HasValue)
                query = query.Where(r => r.ColumnNumber == columnNumber.Value);

            if (resourceType.HasValue)
                query = query.Where(r => r.ResourceType == resourceType.Value);

            return await query
                .OrderBy(r => r.ColumnNumber)
                .ThenBy(r => r.ResourceType)
                .ThenByDescending(r => r.CreatedAt)
                .ProjectTo<TutorGuideResourceResponseDTO>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<TutorGuideResourceResponseDTO?> GetByIdAsync(int id)
        {
            var resource = await _context.TutorGuideResources.FindAsync(id);
            return resource == null ? null : _mapper.Map<TutorGuideResourceResponseDTO>(resource);
        }

        #region Document Operations

        public async Task<TutorGuideResourceResponseDTO> CreateDocumentAsync(TutorGuideDocumentCreateDTO dto, IFormFile file)
        {
            var resource = _mapper.Map<TutorGuideResource>(dto);
            
            // Guardar archivo físico
            resource.FilePath = await SaveFileAsync(file);

            _context.TutorGuideResources.Add(resource);
            await _context.SaveChangesAsync();

            return _mapper.Map<TutorGuideResourceResponseDTO>(resource);
        }

        public async Task<TutorGuideResourceResponseDTO?> UpdateDocumentAsync(int id, TutorGuideDocumentUpdateDTO dto, IFormFile? file)
        {
            var resource = await _context.TutorGuideResources.FindAsync(id);
            if (resource == null || resource.ResourceType != ResourceType.Document)
                return null;

            var oldFilePath = resource.FilePath;

            _mapper.Map(dto, resource);
            resource.UpdatedAt = DateTime.UtcNow;

            // Si hay un nuevo archivo, eliminar el viejo y guardar el nuevo
            if (file != null)
            {
                if (!string.IsNullOrEmpty(oldFilePath))
                    DeletePhysicalFile(oldFilePath);

                resource.FilePath = await SaveFileAsync(file);
            }

            await _context.SaveChangesAsync();
            return _mapper.Map<TutorGuideResourceResponseDTO>(resource);
        }

        public async Task<bool> DeleteDocumentAsync(int id)
        {
            var resource = await _context.TutorGuideResources.FindAsync(id);
            if (resource == null || resource.ResourceType != ResourceType.Document)
                return false;

            // Eliminar archivo físico
            if (!string.IsNullOrEmpty(resource.FilePath))
                DeletePhysicalFile(resource.FilePath);

            _context.TutorGuideResources.Remove(resource);
            await _context.SaveChangesAsync();
            return true;
        }

        #endregion

        #region Video Operations

        public async Task<TutorGuideResourceResponseDTO> CreateVideoAsync(TutorGuideVideoCreateDTO dto)
        {
            var resource = _mapper.Map<TutorGuideResource>(dto);
            
            // Normalizar URL de YouTube a formato embed
            resource.VideoUrl = NormalizeYouTubeUrl(dto.VideoUrl);

            _context.TutorGuideResources.Add(resource);
            await _context.SaveChangesAsync();

            return _mapper.Map<TutorGuideResourceResponseDTO>(resource);
        }

        public async Task<TutorGuideResourceResponseDTO?> UpdateVideoAsync(int id, TutorGuideVideoUpdateDTO dto)
        {
            var resource = await _context.TutorGuideResources.FindAsync(id);
            if (resource == null || resource.ResourceType != ResourceType.Video)
                return null;

            _mapper.Map(dto, resource);
            resource.VideoUrl = NormalizeYouTubeUrl(dto.VideoUrl);
            resource.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return _mapper.Map<TutorGuideResourceResponseDTO>(resource);
        }

        public async Task<bool> DeleteVideoAsync(int id)
        {
            var resource = await _context.TutorGuideResources.FindAsync(id);
            if (resource == null || resource.ResourceType != ResourceType.Video)
                return false;

            _context.TutorGuideResources.Remove(resource);
            await _context.SaveChangesAsync();
            return true;
        }

        #endregion

        #region Helper Methods

        private async Task<string> SaveFileAsync(IFormFile file)
        {
            var uploadsPath = Path.Combine(_env.WebRootPath, UPLOAD_FOLDER);
            if (!Directory.Exists(uploadsPath))
                Directory.CreateDirectory(uploadsPath);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(uploadsPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/{UPLOAD_FOLDER}/{fileName}";
        }

        private void DeletePhysicalFile(string relativePath)
        {
            try
            {
                var fullPath = Path.Combine(_env.WebRootPath, relativePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                if (File.Exists(fullPath))
                    File.Delete(fullPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar archivo: {ex.Message}");
            }
        }

        private string NormalizeYouTubeUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return url;

            var videoId = ExtractYouTubeVideoId(url);
            if (string.IsNullOrEmpty(videoId))
                return url; // Si no se puede extraer, retornar URL original

            return $"https://www.youtube.com/embed/{videoId}";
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


