using AutoMapper;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.DTOs.ForStudents.IntershipRegulations;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.Services.Interfaces.ForStudents.IntershipRegulation;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace dippro_website_backEnd.Services.ForStudents.IntershipRegulation
{
    public class IntershipRegulationService : IIntershipRegulationService
    {
        private readonly SliderDbContext _context;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _env;
        private const string UPLOAD_FOLDER = "intership-regulations";

        public IntershipRegulationService(SliderDbContext context, IMapper mapper, IWebHostEnvironment env)
        {
            _context = context;
            _mapper = mapper;
            _env = env;
        }

        public async Task<List<IntershipRegulationResponseDTO>> GetAllAsync(int? columnNumber = null)
        {
            var query = _context.IntershipRegulations
                .AsNoTracking()
                .AsQueryable();

            if (columnNumber.HasValue)
                query = query.Where(r => r.ColumnNumber == columnNumber.Value);

            var regulations = await query
                .OrderBy(r => r.ColumnNumber)
                .ThenBy(r => r.Id)
                .ToListAsync();

            return regulations.Select(r => _mapper.Map<IntershipRegulationResponseDTO>(r)).ToList();
        }

        public async Task<IntershipRegulationResponseDTO?> GetByIdAsync(int id)
        {
            var regulation = await _context.IntershipRegulations
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == id);
            
            return regulation == null ? null : _mapper.Map<IntershipRegulationResponseDTO>(regulation);
        }

        public async Task<IntershipRegulationResponseDTO> CreateAsync(IntershipRegulationCreateDTO dto, IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("Debe subir un archivo.");

            var regulation = _mapper.Map<Models.IntershipRegulation>(dto);
            regulation.FilePath = await SaveFileAsync(file, null);

            _context.IntershipRegulations.Add(regulation);
            await _context.SaveChangesAsync();

            return _mapper.Map<IntershipRegulationResponseDTO>(regulation);
        }

        public async Task<IntershipRegulationResponseDTO?> UpdateAsync(int id, IntershipRegulationUpdateDTO dto, IFormFile? file)
        {
            var regulation = await _context.IntershipRegulations.FindAsync(id);
            if (regulation == null)
                return null;

            _mapper.Map(dto, regulation);

            if (file != null && file.Length > 0)
            {
                regulation.FilePath = await SaveFileAsync(file, regulation.FilePath);
            }

            regulation.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return _mapper.Map<IntershipRegulationResponseDTO>(regulation);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var regulation = await _context.IntershipRegulations.FindAsync(id);
            if (regulation == null)
                return false;

            if (!string.IsNullOrEmpty(regulation.FilePath))
            {
                DeleteFile(regulation.FilePath);
            }

            _context.IntershipRegulations.Remove(regulation);
            await _context.SaveChangesAsync();
            return true;
        }

        #region Helper Methods

        private async Task<string> SaveFileAsync(IFormFile file, string? existingPath)
        {
            if (!string.IsNullOrEmpty(existingPath))
            {
                DeleteFile(existingPath);
            }

            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", UPLOAD_FOLDER);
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

            return $"/uploads/{UPLOAD_FOLDER}/{uniqueFileName}";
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

        #endregion
    }
}

