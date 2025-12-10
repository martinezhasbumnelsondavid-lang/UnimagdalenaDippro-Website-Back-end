using AutoMapper;
using AutoMapper.QueryableExtensions;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.DTOs.ForCompanies.FeaturedCompanies;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.Services.Interfaces.ForCompanies.FeaturedCompanies;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace dippro_website_backEnd.Services.ForCompanies.FeaturedCompanies
{
    public class AllyCompanyService : IAllyCompanyService
    {
        private readonly SliderDbContext _context;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _env;

        public AllyCompanyService(SliderDbContext context, IMapper mapper, IWebHostEnvironment env)
        {
            _context = context;
            _mapper = mapper;
            _env = env;
        }

        public async Task<List<AllyCompanyResponseDTO>> GetAllAsync()
        {
            return await _context.AllyCompanies
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ProjectTo<AllyCompanyResponseDTO>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<AllyCompanyResponseDTO?> GetByIdAsync(int id)
        {
            var entity = await _context.AllyCompanies.FindAsync(id);
            return entity == null ? null : _mapper.Map<AllyCompanyResponseDTO>(entity);
        }

        public async Task<AllyCompanyResponseDTO> CreateAsync(AllyCompanyCreateDTO dto, IFormFile? logoFile)
        {
            var entity = _mapper.Map<AllyCompany>(dto);

            if (logoFile != null)
            {
                entity.LogoUrl = await SaveLogoAsync(logoFile, null);
            }

            _context.AllyCompanies.Add(entity);
            await _context.SaveChangesAsync();

            return _mapper.Map<AllyCompanyResponseDTO>(entity);
        }

        public async Task<AllyCompanyResponseDTO?> UpdateAsync(int id, AllyCompanyUpdateDTO dto, IFormFile? logoFile)
        {
            var entity = await _context.AllyCompanies.FindAsync(id);
            if (entity == null)
                return null;

            _mapper.Map(dto, entity);

            if (logoFile != null)
            {
                entity.LogoUrl = await SaveLogoAsync(logoFile, entity.LogoUrl);
            }

            await _context.SaveChangesAsync();
            return _mapper.Map<AllyCompanyResponseDTO>(entity);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.AllyCompanies.FindAsync(id);
            if (entity == null)
                return false;

            // Validar que la empresa no esté siendo usada en periodos top o aliados
            var hasTopAssignments = await _context.FeaturedPeriodTopCompanies
                .AnyAsync(t => t.AllyCompanyId == id);

            var hasFeaturedAssignments = await _context.FeaturedPeriodCompanies
                .AnyAsync(fp => fp.AllyCompanyId == id);

            if (hasTopAssignments || hasFeaturedAssignments)
            {
                throw new InvalidOperationException("No se puede eliminar la empresa aliada porque está vinculada a uno o más periodos destacados. Elimine o reemplace esas asignaciones antes de borrar la empresa.");
            }

            if (!string.IsNullOrEmpty(entity.LogoUrl))
            {
                DeleteLogo(entity.LogoUrl);
            }

            _context.AllyCompanies.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        private async Task<string> SaveLogoAsync(IFormFile file, string? existingPath)
        {
            if (!string.IsNullOrEmpty(existingPath))
            {
                DeleteLogo(existingPath);
            }

            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "ally-companies");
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

            return $"/uploads/ally-companies/{uniqueFileName}";
        }

        private void DeleteLogo(string relativePath)
        {
            var fullPath = Path.Combine(_env.WebRootPath, relativePath.TrimStart('/'));
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }
    }
}


