using AutoMapper;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.DTOs.Shared.HeroImages;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.Services.Interfaces.Shared.HeroImages;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace dippro_website_backEnd.Services.Shared.HeroImages
{
    public class HeroImageService : IHeroImageService
    {
        private readonly SliderDbContext _context;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _env;

        public HeroImageService(SliderDbContext context, IMapper mapper, IWebHostEnvironment env)
        {
            _context = context;
            _mapper = mapper;
            _env = env;
        }

        public async Task<List<HeroImageResponseDTO>> GetAllAsync(HeroImageType? type = null)
        {
            var query = _context.HeroImages
                .AsNoTracking()
                .AsQueryable();

            if (type.HasValue)
                query = query.Where(h => h.Type == type.Value);

            var images = await query
                .OrderBy(h => h.Order)
                .ThenBy(h => h.Id)
                .ToListAsync();

            return images.Select(h => _mapper.Map<HeroImageResponseDTO>(h)).ToList();
        }

        public async Task<HeroImageResponseDTO?> GetByIdAsync(int id)
        {
            var image = await _context.HeroImages
                .AsNoTracking()
                .FirstOrDefaultAsync(h => h.Id == id);
            
            return image == null ? null : _mapper.Map<HeroImageResponseDTO>(image);
        }

        public async Task<HeroImageResponseDTO?> GetByTypeAsync(HeroImageType type)
        {
            // Para Convocatorias, solo debe haber un registro
            var image = await _context.HeroImages
                .AsNoTracking()
                .FirstOrDefaultAsync(h => h.Type == type);
            
            return image == null ? null : _mapper.Map<HeroImageResponseDTO>(image);
        }

        public async Task<HeroImageResponseDTO> CreateAsync(HeroImageCreateDTO dto, IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("Debe subir un archivo.");
            
            if (dto.Type == HeroImageType.Convocatorias)
            {
                var existing = await _context.HeroImages
                    .FirstOrDefaultAsync(h => h.Type == HeroImageType.Convocatorias);
                
                if (existing != null)
                    throw new InvalidOperationException("Ya existe una imagen de hero para Convocatorias. Use el endpoint de actualización.");
            }

            var image = _mapper.Map<HeroImage>(dto);
            image.ImageUrl = await SaveFileAsync(file, dto.Type, null);
            
            if (dto.Type == HeroImageType.Slider && !dto.Order.HasValue)
            {
                var maxOrderNullable = await _context.HeroImages
                    .Where(h => h.Type == HeroImageType.Slider && h.Order.HasValue)
                    .MaxAsync(h => (int?)h.Order);
                
                image.Order = (maxOrderNullable ?? 0) + 1;
            }

            _context.HeroImages.Add(image);
            await _context.SaveChangesAsync();

            return _mapper.Map<HeroImageResponseDTO>(image);
        }

        public async Task<HeroImageResponseDTO?> UpdateAsync(int id, HeroImageUpdateDTO dto, IFormFile? file)
        {
            var image = await _context.HeroImages.FindAsync(id);
            if (image == null)
                return null;

            _mapper.Map(dto, image);

            if (file != null && file.Length > 0)
            {
                image.ImageUrl = await SaveFileAsync(file, image.Type, image.ImageUrl);
            }

            image.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return _mapper.Map<HeroImageResponseDTO>(image);
        }
        
        //"eliminar" la imagen de Convocatorias sin borrar el registro
        public async Task<HeroImageResponseDTO?> ClearImageUrlAsync(int id)
        {
            var image = await _context.HeroImages.FindAsync(id);
            if (image == null)
                return null;

            if (!string.IsNullOrEmpty(image.ImageUrl))
            {
                DeleteFile(image.ImageUrl);
                image.ImageUrl = string.Empty;
            }

            image.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return _mapper.Map<HeroImageResponseDTO>(image);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var image = await _context.HeroImages.FindAsync(id);
            if (image == null)
                return false;
            
            if (image.Type == HeroImageType.Convocatorias)
            {
                var count = await _context.HeroImages
                    .CountAsync(h => h.Type == HeroImageType.Convocatorias);
                
                if (count <= 1)
                    throw new InvalidOperationException("No se puede eliminar la única imagen de hero de Convocatorias. Use el endpoint de actualización para reemplazarla.");
            }

            if (!string.IsNullOrEmpty(image.ImageUrl))
            {
                DeleteFile(image.ImageUrl);
            }

            _context.HeroImages.Remove(image);
            await _context.SaveChangesAsync();
            return true;
        }

        #region Helper Methods

        private async Task<string> SaveFileAsync(IFormFile file, HeroImageType type, string? existingPath)
        {
            if (!string.IsNullOrEmpty(existingPath))
            {
                DeleteFile(existingPath);
            }

            var folderName = GetFolderName(type);
            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", folderName);
            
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

            return $"/uploads/{folderName}/{uniqueFileName}";
        }

        private void DeleteFile(string relativePath)
        {
            if (string.IsNullOrEmpty(relativePath))
                return;

            var fullPath = Path.Combine(_env.WebRootPath, relativePath.TrimStart('/'));
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }

        private string GetFolderName(HeroImageType type)
        {
            return type switch
            {
                HeroImageType.Slider => "slider",
                HeroImageType.Convocatorias => "call-hero-images",
                _ => "hero-images"
            };
        }

        #endregion
    }
}

