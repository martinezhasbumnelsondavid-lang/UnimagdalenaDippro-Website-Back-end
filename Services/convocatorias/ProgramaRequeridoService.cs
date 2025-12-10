using AutoMapper;
using Microsoft.EntityFrameworkCore;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.DTOs;
using dippro_website_backEnd.Models;

public class ProgramaRequeridoService : IProgramaRequeridoService
{
    private readonly SliderDbContext _context;
    private readonly IMapper _mapper;

    public ProgramaRequeridoService(SliderDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<ProgramaRequeridoDTO>> GetAllAsync()
    {
        var programas = await _context.ProgramasRequeridos
            .AsNoTracking()
            .Include(p => p.Faculty)
            .OrderBy(p => p.Name)
            .ToListAsync();

        return _mapper.Map<List<ProgramaRequeridoDTO>>(programas);
    }

    public async Task<ProgramaRequeridoDTO?> GetByIdAsync(int id)
    {
        var programa = await _context.ProgramasRequeridos
            .AsNoTracking()
            .Include(p => p.Faculty)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (programa == null)
            return null;

        return _mapper.Map<ProgramaRequeridoDTO>(programa);
    }

    public async Task<ProgramaRequeridoDTO> CreateAsync(ProgramaRequeridoCreateDTO dto)
    {
        var faculty = await _context.Faculties.FindAsync(dto.FacultyId);
        if (faculty == null)
            throw new Exception("La facultad no existe.");

        var programa = _mapper.Map<ProgramaRequerido>(dto);
        programa.CreatedAt = DateTime.UtcNow;

        _context.ProgramasRequeridos.Add(programa);
        await _context.SaveChangesAsync();
        
        await _context.Entry(programa)
            .Reference(p => p.Faculty)
            .LoadAsync();

        return _mapper.Map<ProgramaRequeridoDTO>(programa);
    }

    public async Task<ProgramaRequeridoDTO> UpdateAsync(int id, ProgramaRequeridoUpdateDTO dto)
    {
        var programa = await _context.ProgramasRequeridos.FindAsync(id);

        if (programa == null)
            throw new Exception("Programa requerido no encontrado.");
        
        var faculty = await _context.Faculties.FindAsync(dto.FacultyId);
        if (faculty == null)
            throw new Exception("La facultad no existe.");

        programa.Name = dto.Name;
        programa.FacultyId = dto.FacultyId;
        await _context.SaveChangesAsync();
        
        await _context.Entry(programa)
            .Reference(p => p.Faculty)
            .LoadAsync();

        return _mapper.Map<ProgramaRequeridoDTO>(programa);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var programa = await _context.ProgramasRequeridos
            .Include(p => p.ConvocatoriaProgramas)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (programa == null)
            return false;
        
        if (programa.ConvocatoriaProgramas.Any())
            throw new Exception("No se puede eliminar el programa porque está asociado a convocatorias.");

        _context.ProgramasRequeridos.Remove(programa);
        await _context.SaveChangesAsync();

        return true;
    }
}

