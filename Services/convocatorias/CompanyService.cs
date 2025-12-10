using AutoMapper;
using Microsoft.EntityFrameworkCore;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.DTOs;
using dippro_website_backEnd.Models;

public class CompanyService : ICompanyService
    {
        private readonly SliderDbContext _context;
        private readonly IMapper _mapper;

        public CompanyService(SliderDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<CompanyDTO>> GetAllAsync()
        {
            var companies = await _context.Companies
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ToListAsync();

            return _mapper.Map<List<CompanyDTO>>(companies);
        }

        public async Task<CompanyDTO?> GetByIdAsync(int id)
        {
            var company = await _context.Companies.FindAsync(id);

            if (company == null)
                return null;

            return _mapper.Map<CompanyDTO>(company);
        }

        public async Task<CompanyDTO> CreateAsync(CompanyCreateDTO dto)
        {
            var company = _mapper.Map<Company>(dto);
            company.CreatedAt = DateTime.UtcNow;

            _context.Companies.Add(company);
            await _context.SaveChangesAsync();

            return _mapper.Map<CompanyDTO>(company);
        }

        public async Task<CompanyDTO> UpdateAsync(int id, CompanyUpdateDTO dto)
        {
            var company = await _context.Companies.FindAsync(id);

            if (company == null)
                throw new Exception("Compañía no encontrada.");

            company.Name = dto.Name;
            await _context.SaveChangesAsync();

            return _mapper.Map<CompanyDTO>(company);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var company = await _context.Companies
                .Include(c => c.Convocatorias)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (company == null)
                return false;

            // Verificar si tiene convocatorias asociadas
            if (company.Convocatorias.Any())
                throw new Exception("No se puede eliminar la compañía porque tiene convocatorias asociadas.");

            _context.Companies.Remove(company);
            await _context.SaveChangesAsync();

            return true;
        }
    }

