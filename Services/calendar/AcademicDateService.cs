using AutoMapper;
using Microsoft.EntityFrameworkCore;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.DTOs;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.Services.Interfaces;

namespace dippro_website_backEnd.Services
{
    public class AcademicDateService : IAcademicDateService
    {
        private readonly SliderDbContext _context;
        private readonly IMapper _mapper;

        public AcademicDateService(SliderDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<AcademicDateResponseDTO>> GetByTypeAsync(CalendarType type)
        {
            var dates = await _context.AcademicDates
                .AsNoTracking()
                .Where(d => d.Type == type)
                .OrderBy(d => d.Description)
                .ToListAsync();

            return _mapper.Map<List<AcademicDateResponseDTO>>(dates);
        }

        public async Task<AcademicDateResponseDTO?> GetByIdAsync(int id)
        {
            var academicDate = await _context.AcademicDates.FindAsync(id);
            
            if (academicDate == null)
                return null;

            return _mapper.Map<AcademicDateResponseDTO>(academicDate);
        }

        public async Task<AcademicDateResponseDTO> CreateAsync(AcademicDateCreateDTO dto)
        {
            var academicDate = _mapper.Map<AcademicDate>(dto);
            
            _context.AcademicDates.Add(academicDate);
            await _context.SaveChangesAsync();

            return _mapper.Map<AcademicDateResponseDTO>(academicDate);
        }

        public async Task<AcademicDateResponseDTO> UpdateAsync(int id, AcademicDateUpdateDTO dto)
        {
            var existing = await _context.AcademicDates.FindAsync(id);
            
            if (existing == null)
                throw new KeyNotFoundException($"AcademicDate with ID {id} not found.");

            _mapper.Map(dto, existing);
            existing.UpdatedAt = DateTime.UtcNow;
            
            await _context.SaveChangesAsync();

            return _mapper.Map<AcademicDateResponseDTO>(existing);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var academicDate = await _context.AcademicDates.FindAsync(id);
            
            if (academicDate == null)
                return false;

            _context.AcademicDates.Remove(academicDate);
            await _context.SaveChangesAsync();
            
            return true;
        }
    }
}

