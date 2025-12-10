using AutoMapper;
using AutoMapper.QueryableExtensions;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.DTOs;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace dippro_website_backEnd.Services
{
    public class ModalityService : IModalityService
    {
        private readonly SliderDbContext _context;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _env;

        public ModalityService(SliderDbContext context, IMapper mapper, IWebHostEnvironment env)
        {
            _context = context;
            _mapper = mapper;
            _env = env;
        }

        public async Task<List<ModalityResponseDTO>> GetByTypeAsync(ModalityType type)
        {
            return await _context.Modalities
                .AsNoTracking()
                .Include(m => m.Requirements)
                .Where(m => m.Type == type)
                .ProjectTo<ModalityResponseDTO>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<ModalityResponseDTO?> GetByIdAsync(int id)
        {
            var modality = await _context.Modalities
                .AsNoTracking()
                .Include(m => m.Requirements)
                .FirstOrDefaultAsync(m => m.Id == id);

            return modality == null ? null : _mapper.Map<ModalityResponseDTO>(modality);
        }

        public async Task<ModalityResponseDTO> CreateAsync(ModalityCreateDTO dto, IFormFile? file)
        {
            var modality = _mapper.Map<Modality>(dto);

            if (file != null)
            {
                modality.FilePath = await SaveFileAsync(file, null);
            }

            _context.Modalities.Add(modality);
            await _context.SaveChangesAsync();

            if (dto.Requirements != null && dto.Requirements.Count > 0)
            {
                var requirements = dto.Requirements
                    .OrderBy(r => r.Order)
                    .Select(r => new ModalityRequirement
                    {
                        ModalityId = modality.Id,
                        Text = r.Text,
                        Order = r.Order
                    }).ToList();

                _context.ModalityRequirements.AddRange(requirements);
                await _context.SaveChangesAsync();
            }

            return await GetRequiredResponseAsync(modality.Id);
        }

        public async Task<ModalityResponseDTO?> UpdateAsync(int id, ModalityUpdateDTO dto, IFormFile? file)
        {
            var modality = await _context.Modalities
                .Include(m => m.Requirements)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (modality == null)
                return null;

            _mapper.Map(dto, modality);

            if (file != null)
            {
                modality.FilePath = await SaveFileAsync(file, modality.FilePath);
            }
            
            var existingRequirements = _context.ModalityRequirements
                .Where(r => r.ModalityId == modality.Id);

            _context.ModalityRequirements.RemoveRange(existingRequirements);

            if (dto.Requirements != null && dto.Requirements.Count > 0)
            {
                var requirements = dto.Requirements
                    .OrderBy(r => r.Order)
                    .Select(r => new ModalityRequirement
                    {
                        ModalityId = modality.Id,
                        Text = r.Text,
                        Order = r.Order
                    }).ToList();

                _context.ModalityRequirements.AddRange(requirements);
            }

            await _context.SaveChangesAsync();

            return await GetRequiredResponseAsync(modality.Id);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var modality = await _context.Modalities.FindAsync(id);
            if (modality == null)
                return false;

            if (!string.IsNullOrEmpty(modality.FilePath))
            {
                DeleteFile(modality.FilePath);
            }

            var requirements = _context.ModalityRequirements.Where(r => r.ModalityId == id);
            _context.ModalityRequirements.RemoveRange(requirements);

            _context.Modalities.Remove(modality);
            await _context.SaveChangesAsync();

            return true;
        }

        private async Task<string> SaveFileAsync(IFormFile file, string? existingPath)
        {
            if (!string.IsNullOrEmpty(existingPath))
            {
                DeleteFile(existingPath);
            }

            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads/modalities");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var fileName = $"{Guid.NewGuid()}_{file.FileName}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/uploads/modalities/{fileName}";
        }

        private void DeleteFile(string relativePath)
        {
            var fullPath = Path.Combine(_env.WebRootPath, relativePath.TrimStart('/'));
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }

        private async Task<ModalityResponseDTO> GetRequiredResponseAsync(int id)
        {
            var result = await GetByIdAsync(id);
            if (result == null)
            {
                throw new InvalidOperationException("Modality not found after persistence.");
            }

            return result;
        }
    }
}


