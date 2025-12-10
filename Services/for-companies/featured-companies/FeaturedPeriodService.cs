using AutoMapper;
using AutoMapper.QueryableExtensions;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.DTOs.ForCompanies.FeaturedCompanies;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.Services.Interfaces.ForCompanies.FeaturedCompanies;
using Microsoft.EntityFrameworkCore;

namespace dippro_website_backEnd.Services.ForCompanies.FeaturedCompanies
{
    public class FeaturedPeriodService : IFeaturedPeriodService
    {
        private readonly SliderDbContext _context;
        private readonly IMapper _mapper;

        public FeaturedPeriodService(SliderDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<FeaturedPeriodResponseDTO>> GetAllAsync()
        {
            return await _context.FeaturedPeriods
                .AsNoTracking()
                .OrderByDescending(p => p.StartDate ?? DateTime.MinValue)
                .ThenByDescending(p => p.Id)
                .ProjectTo<FeaturedPeriodResponseDTO>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<FeaturedPeriodResponseDTO?> GetByIdAsync(int id)
        {
            var period = await _context.FeaturedPeriods.FindAsync(id);
            return period == null ? null : _mapper.Map<FeaturedPeriodResponseDTO>(period);
        }

        public async Task<FeaturedPeriodResponseDTO> CreateAsync(FeaturedPeriodCreateDTO dto)
        {
            var period = _mapper.Map<FeaturedPeriod>(dto);

            // Si es el primer periodo, podemos marcarlo como activo
            if (!await _context.FeaturedPeriods.AnyAsync())
            {
                period.IsActive = true;
            }

            _context.FeaturedPeriods.Add(period);
            await _context.SaveChangesAsync();

            return _mapper.Map<FeaturedPeriodResponseDTO>(period);
        }

        public async Task<FeaturedPeriodResponseDTO?> UpdateAsync(int id, FeaturedPeriodUpdateDTO dto)
        {
            var period = await _context.FeaturedPeriods.FindAsync(id);
            if (period == null)
                return null;

            var wasActive = period.IsActive;

            _mapper.Map(dto, period);

            // Si este periodo se marca activo, desactivar los demás
            if (!wasActive && period.IsActive)
            {
                var others = await _context.FeaturedPeriods
                    .Where(p => p.Id != period.Id && p.IsActive)
                    .ToListAsync();

                foreach (var other in others)
                {
                    other.IsActive = false;
                }
            }

            await _context.SaveChangesAsync();
            return _mapper.Map<FeaturedPeriodResponseDTO>(period);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var period = await _context.FeaturedPeriods
                .Include(p => p.TopCompanies)
                .Include(p => p.FeaturedCompanies)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (period == null)
                return false;

            if (period.TopCompanies.Any() || period.FeaturedCompanies.Any())
            {
                throw new InvalidOperationException("No se puede eliminar el periodo porque tiene asignadas una empresa top o empresas aliadas. Elimine primero esas asignaciones.");
            }

            _context.FeaturedPeriods.Remove(period);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<FeaturedPeriodResponseDTO?> GetCurrentAsync()
        {
            var current = await _context.FeaturedPeriods
                .Where(p => p.IsActive)
                .OrderByDescending(p => p.StartDate ?? DateTime.MinValue)
                .ThenByDescending(p => p.Id)
                .FirstOrDefaultAsync();

            if (current == null)
                return null;

            return _mapper.Map<FeaturedPeriodResponseDTO>(current);
        }
    }
}


