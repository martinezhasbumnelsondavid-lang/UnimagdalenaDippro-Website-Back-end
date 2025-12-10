using AutoMapper;
using AutoMapper.QueryableExtensions;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.DTOs.PrePracticas;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.Services.Interfaces.PrePracticas;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace dippro_website_backEnd.Services.PrePracticas
{
    public class PrePracticasDocumentResourceService : IPrePracticasDocumentResourceService
    {
        private readonly SliderDbContext _context;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _env;

        public PrePracticasDocumentResourceService(SliderDbContext context, IMapper mapper, IWebHostEnvironment env)
        {
            _context = context;
            _mapper = mapper;
            _env = env;
        }

        public async Task<List<PrePracticasDocumentResourceResponseDTO>> GetAllAsync(PrePracticasDocumentResourceType? resourceType = null)
        {
            var query = _context.PrePracticasDocumentResources
                .AsNoTracking()
                .AsQueryable();

            if (resourceType.HasValue)
                query = query.Where(d => d.ResourceType == resourceType.Value);

            return await query
                .OrderBy(d => d.Title)
                .ProjectTo<PrePracticasDocumentResourceResponseDTO>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<PrePracticasDocumentResourceResponseDTO?> GetByIdAsync(int id)
        {
            var document = await _context.PrePracticasDocumentResources.FindAsync(id);
            return document == null ? null : _mapper.Map<PrePracticasDocumentResourceResponseDTO>(document);
        }

        public async Task<PrePracticasDocumentResourceResponseDTO> CreateAsync(PrePracticasDocumentResourceCreateDTO dto, IFormFile file)
        {
            var document = _mapper.Map<PrePracticasDocumentResource>(dto);

            document.FileUrl = await SaveFileAsync(file, document.ResourceType, null);

            _context.PrePracticasDocumentResources.Add(document);
            await _context.SaveChangesAsync();

            return _mapper.Map<PrePracticasDocumentResourceResponseDTO>(document);
        }

        public async Task<PrePracticasDocumentResourceResponseDTO?> UpdateAsync(int id, PrePracticasDocumentResourceUpdateDTO dto, IFormFile? file)
        {
            var document = await _context.PrePracticasDocumentResources.FindAsync(id);
            if (document == null)
                return null;
            
            var originalResourceType = document.ResourceType;

            _mapper.Map(dto, document);

            if (file != null)
            {
                document.FileUrl = await SaveFileAsync(file, originalResourceType, document.FileUrl);
            }

            document.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return _mapper.Map<PrePracticasDocumentResourceResponseDTO>(document);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var document = await _context.PrePracticasDocumentResources.FindAsync(id);
            if (document == null)
                return false;

            if (!string.IsNullOrEmpty(document.FileUrl))
            {
                DeleteFile(document.FileUrl);
            }

            _context.PrePracticasDocumentResources.Remove(document);
            await _context.SaveChangesAsync();
            return true;
        }

        private async Task<string> SaveFileAsync(IFormFile file, PrePracticasDocumentResourceType resourceType, string? existingPath)
        {
            if (!string.IsNullOrEmpty(existingPath))
            {
                DeleteFile(existingPath);
            }

            var uploadsFolder = GetUploadsFolder(resourceType);
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var uniqueFileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"{GetRelativeUploadsFolder(resourceType)}/{uniqueFileName}";
        }

        private void DeleteFile(string relativePath)
        {
            var fullPath = Path.Combine(_env.WebRootPath, relativePath.TrimStart('/'));
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }

        private string GetUploadsFolder(PrePracticasDocumentResourceType resourceType)
        {
            return Path.Combine(_env.WebRootPath, "uploads", "prePracticasSupport", GetResourceTypeFolderName(resourceType));
        }

        private string GetRelativeUploadsFolder(PrePracticasDocumentResourceType resourceType)
        {
            return $"/uploads/prePracticasSupport/{GetResourceTypeFolderName(resourceType)}";
        }

        private string GetResourceTypeFolderName(PrePracticasDocumentResourceType resourceType)
        {
            return resourceType switch
            {
                PrePracticasDocumentResourceType.Normativos => "Normativos",
                PrePracticasDocumentResourceType.Requeridos => "Requeridos",
                _ => "Documents"
            };
        }
    }
}

