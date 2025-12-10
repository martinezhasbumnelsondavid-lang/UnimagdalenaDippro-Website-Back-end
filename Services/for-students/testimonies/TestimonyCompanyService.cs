using AutoMapper;
using Microsoft.EntityFrameworkCore;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.DTOs;
using dippro_website_backEnd.Models;

public class TestimonyCompanyService : ITestimonyCompanyService
{
    private readonly SliderDbContext _context;
    private readonly IMapper _mapper;

    public TestimonyCompanyService(SliderDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<TestimonyCompanyDTO>> GetAllAsync()
    {
        var companies = await _context.TestimonyCompanies
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync();

        return _mapper.Map<List<TestimonyCompanyDTO>>(companies);
    }

    public async Task<TestimonyCompanyDTO?> GetByIdAsync(int id)
    {
        var company = await _context.TestimonyCompanies.FindAsync(id);

        if (company == null)
            return null;

        return _mapper.Map<TestimonyCompanyDTO>(company);
    }

    public async Task<TestimonyCompanyDTO> CreateAsync(TestimonyCompanyCreateDTO dto)
    {
        var company = _mapper.Map<TestimonyCompany>(dto);

        _context.TestimonyCompanies.Add(company);
        await _context.SaveChangesAsync();

        return _mapper.Map<TestimonyCompanyDTO>(company);
    }

    public async Task<TestimonyCompanyDTO> UpdateAsync(int id, TestimonyCompanyUpdateDTO dto)
    {
        var company = await _context.TestimonyCompanies.FindAsync(id);

        if (company == null)
            throw new Exception("Compañía no encontrada.");

        company.Name = dto.Name;
        company.Location = dto.Location;
        company.CompanyWebsite = dto.CompanyWebsite;
        await _context.SaveChangesAsync();

        return _mapper.Map<TestimonyCompanyDTO>(company);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var company = await _context.TestimonyCompanies
            .Include(c => c.Testimonies)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (company == null)
            return false;

        // Verificar si tiene testimonios asociados
        if (company.Testimonies.Any())
            throw new Exception("No se puede eliminar la compañía porque tiene testimonios asociados.");

        _context.TestimonyCompanies.Remove(company);
        await _context.SaveChangesAsync();

        return true;
    }
}

