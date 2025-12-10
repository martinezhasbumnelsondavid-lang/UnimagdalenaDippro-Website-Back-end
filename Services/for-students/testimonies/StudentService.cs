using AutoMapper;
using Microsoft.EntityFrameworkCore;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.DTOs;
using dippro_website_backEnd.Models;

public class StudentService : IStudentService
{
    private readonly SliderDbContext _context;
    private readonly IMapper _mapper;

    public StudentService(SliderDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<StudentDTO>> GetAllAsync()
    {
        var students = await _context.Students
            .AsNoTracking()
            .OrderBy(s => s.LastName)
            .ThenBy(s => s.FirstName)
            .ToListAsync();

        return _mapper.Map<List<StudentDTO>>(students);
    }

    public async Task<StudentDTO?> GetByIdAsync(int id)
    {
        var student = await _context.Students.FindAsync(id);

        if (student == null)
            return null;

        return _mapper.Map<StudentDTO>(student);
    }

    public async Task<StudentDTO> CreateAsync(StudentCreateDTO dto)
    {
        var student = _mapper.Map<Student>(dto);
        student.ProfileImageUrl = dto.ProfileImageUrl;

        _context.Students.Add(student);
        await _context.SaveChangesAsync();

        return _mapper.Map<StudentDTO>(student);
    }

    public async Task<StudentDTO> UpdateAsync(int id, StudentUpdateDTO dto)
    {
        var student = await _context.Students.FindAsync(id);

        if (student == null)
            throw new Exception("Estudiante no encontrado.");

        student.FirstName = dto.FirstName;
        student.LastName = dto.LastName;
        student.LinkedinUrl = dto.LinkedinUrl;
        student.Email = dto.Email;
        student.ProfileImageUrl = dto.ProfileImageUrl;
        await _context.SaveChangesAsync();

        return _mapper.Map<StudentDTO>(student);
    }

    public async Task<StudentDTO> UpdateProfileImageAsync(int id, string profileImageUrl)
    {
        var student = await _context.Students.FindAsync(id);

        if (student == null)
            throw new Exception("Estudiante no encontrado.");

        student.ProfileImageUrl = profileImageUrl;
        await _context.SaveChangesAsync();

        return _mapper.Map<StudentDTO>(student);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var student = await _context.Students
            .Include(s => s.Testimonies)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (student == null)
            return false;

        // Verificar si tiene testimonios asociados
        if (student.Testimonies.Any())
            throw new Exception("No se puede eliminar el estudiante porque tiene testimonios asociados.");

        _context.Students.Remove(student);
        await _context.SaveChangesAsync();

        return true;
    }
}

