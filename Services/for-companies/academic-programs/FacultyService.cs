using AutoMapper;
using Microsoft.EntityFrameworkCore;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.DTOs;
using dippro_website_backEnd.Models;

public class FacultyService : IFacultyService
{
    private readonly SliderDbContext _context;
    private readonly IMapper _mapper;

    public FacultyService(SliderDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<FacultyResponseDTO>> GetAllAsync()
    {
        return _mapper.Map<List<FacultyResponseDTO>>(await _context.Faculties
            .AsNoTracking()
            .ToListAsync());
    }

    public async Task<FacultyResponseDTO?> GetByIdAsync(int id)
    {
        var faculty = await _context.Faculties.FindAsync(id);
        return faculty == null ? null : _mapper.Map<FacultyResponseDTO>(faculty);
    }

    public async Task<FacultyResponseDTO> CreateAsync(FacultyCreateDTO dto)
    {
        var faculty = _mapper.Map<Faculty>(dto);

        _context.Faculties.Add(faculty);
        await _context.SaveChangesAsync();

        return _mapper.Map<FacultyResponseDTO>(faculty);
    }

    public async Task<FacultyResponseDTO> UpdateAsync(int id, FacultyUpdateDTO dto)
    {
        var faculty = await _context.Faculties.FindAsync(id);
        if (faculty == null)
            throw new Exception("Facultad no encontrada");

        _mapper.Map(dto, faculty);
        await _context.SaveChangesAsync();

        return _mapper.Map<FacultyResponseDTO>(faculty);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var faculty = await _context.Faculties
            .Include(f => f.Programs)
            .Include(f => f.ProgramasRequeridos)
            .FirstOrDefaultAsync(f => f.Id == id);
        
        if (faculty == null)
            return false;

        // Verificar si tiene programas académicos asociados
        if (faculty.Programs != null && faculty.Programs.Any())
            throw new Exception("No se puede eliminar la facultad porque tiene programas académicos asociados.");

        // Verificar si tiene programas requeridos asociados
        if (faculty.ProgramasRequeridos != null && faculty.ProgramasRequeridos.Any())
            throw new Exception("No se puede eliminar la facultad porque tiene programas requeridos asociados.");

        _context.Faculties.Remove(faculty);
        await _context.SaveChangesAsync();
        return true;
    }
}