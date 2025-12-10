using AutoMapper;
using Microsoft.EntityFrameworkCore;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.DTOs;
using dippro_website_backEnd.Models;

public class AcademicProgramService : IAcademicProgramService
{
    private readonly SliderDbContext _context;
    private readonly IMapper _mapper;

    public AcademicProgramService(SliderDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    // GET ALL
    public async Task<List<AcademicProgramResponseDTO>> GetAllAsync()
    {
        var programs = await _context.AcademicPrograms
            .Include(x => x.Faculty)
            .Include(x => x.Accreditations)
            .Include(x => x.QualifiedRegistry)
            .Include(x => x.OccupationalProfile)
            .Include(x => x.LearningOutcomes)
            .Include(x => x.Contact)
            .ToListAsync();

        return _mapper.Map<List<AcademicProgramResponseDTO>>(programs);
    }
    
    // GET BY ID
    public async Task<AcademicProgramResponseDTO?> GetByIdAsync(int id)
    {
        var program = await _context.AcademicPrograms
            .Include(x => x.Faculty)
            .Include(x => x.Accreditations)
            .Include(x => x.QualifiedRegistry)
            .Include(x => x.OccupationalProfile)
            .Include(x => x.LearningOutcomes)
            .Include(x => x.Contact)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (program == null)
            return null;

        return _mapper.Map<AcademicProgramResponseDTO>(program);
    }
    
    // CREATE
    public async Task<AcademicProgramResponseDTO> CreateAsync(AcademicProgramCreateDTO dto)
    {
        var program = _mapper.Map<AcademicProgram>(dto);
        
        var faculty = await _context.Faculties.FindAsync(dto.FacultyId);
        if (faculty == null)
            throw new Exception("La facultad no existe.");

        program.FacultyId = dto.FacultyId;

        _context.AcademicPrograms.Add(program);
        await _context.SaveChangesAsync();

        return _mapper.Map<AcademicProgramResponseDTO>(program);
    }
    
    // UPDATE
    public async Task<AcademicProgramResponseDTO> UpdateAsync(int id, AcademicProgramUpdateDTO dto)
    {
        var program = await _context.AcademicPrograms
            .Include(x => x.Accreditations)
            .Include(x => x.QualifiedRegistry)
            .Include(x => x.OccupationalProfile)
            .Include(x => x.LearningOutcomes)
            .Include(x => x.Contact)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (program == null)
            throw new Exception("Programa no encontrado.");
        
        program.Name = dto.Name;
        program.SniesCode = dto.SniesCode;
        program.Description = dto.Description;
        program.Mission = dto.Mission;
        program.ProfessionalProfile = dto.ProfessionalProfile;
        program.FeaturedProgram = dto.FeaturedProgram;
        program.IsHighQualityAccredited = dto.IsHighQualityAccredited;
        program.IsRequestableViaGedoprac = dto.IsRequestableViaGedoprac;

        program.FacultyId = dto.FacultyId;
        
        program.Accreditations.Clear();
        foreach (var acc in dto.Accreditations)
        {
            program.Accreditations.Add(_mapper.Map<Accreditation>(acc));
        }

        if (program.QualifiedRegistry == null)
            program.QualifiedRegistry = new QualifiedRegistry();

        _mapper.Map(dto.QualifiedRegistry, program.QualifiedRegistry);

        program.OccupationalProfile.Clear();
        foreach (var occ in dto.OccupationalProfile)
        {
            program.OccupationalProfile.Add(_mapper.Map<OccupationalArea>(occ));
        }
        
        program.LearningOutcomes.Clear();
        foreach (var lo in dto.LearningOutcomes)
        {
            program.LearningOutcomes.Add(_mapper.Map<LearningOutcome>(lo));
        }
     
        if (program.Contact == null)
            program.Contact = new ContactInfo();

        _mapper.Map(dto.Contact, program.Contact);

        await _context.SaveChangesAsync();

        return _mapper.Map<AcademicProgramResponseDTO>(program);
    }
    
    // DELETE
    public async Task<bool> DeleteAsync(int id)
    {
        var program = await _context.AcademicPrograms.FindAsync(id);

        if (program == null)
            return false;

        _context.AcademicPrograms.Remove(program);
        await _context.SaveChangesAsync();

        return true;
    }
}