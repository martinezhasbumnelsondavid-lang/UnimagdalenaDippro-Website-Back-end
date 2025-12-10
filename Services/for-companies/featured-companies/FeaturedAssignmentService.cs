using AutoMapper;
using AutoMapper.QueryableExtensions;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.DTOs.ForCompanies.FeaturedCompanies;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.Services.Interfaces.ForCompanies.FeaturedCompanies;
using Microsoft.EntityFrameworkCore;

namespace dippro_website_backEnd.Services.ForCompanies.FeaturedCompanies
{
    public class FeaturedAssignmentService : IFeaturedAssignmentService
    {
        private readonly SliderDbContext _context;
        private readonly IMapper _mapper;

        public FeaturedAssignmentService(SliderDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<FeaturedCompaniesPublicDTO> GetByPeriodAsync(int periodId)
        {
            var top = await _context.FeaturedPeriodTopCompanies
                .Include(t => t.FeaturedPeriod)
                .Include(t => t.AllyCompany)
                .FirstOrDefaultAsync(t => t.FeaturedPeriodId == periodId);

            var allied = await _context.FeaturedPeriodCompanies
                .Include(fp => fp.AllyCompany)
                .Where(fp => fp.FeaturedPeriodId == periodId)
                .OrderBy(fp => fp.Order)
                .ProjectTo<FeaturedCompanyPublicDTO>(_mapper.ConfigurationProvider)
                .ToListAsync();

            var dto = new FeaturedCompaniesPublicDTO
            {
                TopCompany = top != null ? _mapper.Map<FeaturedTopCompanyPublicDTO>(top) : null,
                AlliedCompanies = allied
            };

            return dto;
        }

        public async Task<FeaturedCompaniesPublicDTO?> GetCurrentAsync()
        {
            var current = await _context.FeaturedPeriods
                .Where(p => p.IsActive)
                .OrderByDescending(p => p.StartDate ?? DateTime.MinValue)
                .ThenByDescending(p => p.Id)
                .FirstOrDefaultAsync();

            if (current == null)
                return null;

            return await GetByPeriodAsync(current.Id);
        }

        public async Task SetTopCompanyAsync(FeaturedTopCompanyAssignmentDTO dto)
        {
            var periodExists = await _context.FeaturedPeriods.AnyAsync(p => p.Id == dto.FeaturedPeriodId);
            var companyExists = await _context.AllyCompanies.AnyAsync(c => c.Id == dto.AllyCompanyId);

            if (!periodExists || !companyExists)
                throw new InvalidOperationException("Periodo o empresa no encontrados.");

            var existing = await _context.FeaturedPeriodTopCompanies
                .FirstOrDefaultAsync(t => t.FeaturedPeriodId == dto.FeaturedPeriodId);

            if (existing == null)
            {
                existing = new FeaturedPeriodTopCompany
                {
                    FeaturedPeriodId = dto.FeaturedPeriodId,
                    AllyCompanyId = dto.AllyCompanyId,
                    HighlightReason = dto.HighlightReason,
                    InternsCount = dto.InternsCount,
                    SatisfactionPercentage = dto.SatisfactionPercentage,
                    YearsAlliedAtPeriod = dto.YearsAlliedAtPeriod
                };

                _context.FeaturedPeriodTopCompanies.Add(existing);
            }
            else
            {
                existing.AllyCompanyId = dto.AllyCompanyId;
                existing.HighlightReason = dto.HighlightReason;
                existing.InternsCount = dto.InternsCount;
                existing.SatisfactionPercentage = dto.SatisfactionPercentage;
                existing.YearsAlliedAtPeriod = dto.YearsAlliedAtPeriod;
            }

            await _context.SaveChangesAsync();
        }

        public async Task SetFeaturedCompaniesAsync(FeaturedCompaniesAssignmentDTO dto)
        {
            var periodExists = await _context.FeaturedPeriods.AnyAsync(p => p.Id == dto.FeaturedPeriodId);
            if (!periodExists)
                throw new InvalidOperationException("Periodo no encontrado.");

            // Validar que todas las empresas existen
            var validCompanies = await _context.AllyCompanies
                .Where(c => dto.CompanyIds.Contains(c.Id))
                .Select(c => c.Id)
                .ToListAsync();

            if (validCompanies.Count != dto.CompanyIds.Distinct().Count())
                throw new InvalidOperationException("Una o más empresas no existen.");

            // Eliminar asignaciones anteriores del periodo
            var existing = await _context.FeaturedPeriodCompanies
                .Where(fp => fp.FeaturedPeriodId == dto.FeaturedPeriodId)
                .ToListAsync();

            _context.FeaturedPeriodCompanies.RemoveRange(existing);
            
            var newAssignments = dto.CompanyIds
                .Distinct()
                .Select((companyId, index) => new FeaturedPeriodCompany
                {
                    FeaturedPeriodId = dto.FeaturedPeriodId,
                    AllyCompanyId = companyId,
                    Order = index
                })
                .ToList();

            _context.FeaturedPeriodCompanies.AddRange(newAssignments);

            await _context.SaveChangesAsync();
        }
    }
}


