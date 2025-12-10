using AutoMapper;
using AutoMapper.QueryableExtensions;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.DTOs.information_general;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace dippro_website_backEnd.Services
{
    public class TeamService : ITeamService
    {
        private readonly SliderDbContext _context;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _env;

        public TeamService(SliderDbContext context, IMapper mapper, IWebHostEnvironment env)
        {
            _context = context;
            _mapper = mapper;
            _env = env;
        }

        public async Task<List<TeamMemberResponseDTO>> GetAllAsync()
        {
            return await _context.TeamMembers
                .AsNoTracking()
                .ProjectTo<TeamMemberResponseDTO>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<TeamMemberResponseDTO?> GetByIdAsync(int id)
        {
            var entity = await _context.TeamMembers.FindAsync(id);
            return entity == null ? null : _mapper.Map<TeamMemberResponseDTO>(entity);
        }

        public async Task<TeamMemberResponseDTO> CreateAsync(TeamMemberCreateDTO dto, IFormFile? imageFile)
        {
            var entity = _mapper.Map<TeamMember>(dto);

            if (imageFile != null && imageFile.Length > 0)
            {
                entity.ImageUrl = await SaveFileAsync(imageFile);
            }
            else
            {
                entity.ImageUrl = string.Empty;
            }

            _context.TeamMembers.Add(entity);
            await _context.SaveChangesAsync();

            return _mapper.Map<TeamMemberResponseDTO>(entity);
        }

        public async Task<TeamMemberResponseDTO?> UpdateAsync(int id, TeamMemberUpdateDTO dto, IFormFile? imageFile)
        {
            var existing = await _context.TeamMembers.FirstOrDefaultAsync(t => t.Id == id);
            if (existing == null)
                return null;

            _mapper.Map(dto, existing);

            if (imageFile != null && imageFile.Length > 0)
            {
                DeleteFile(existing.ImageUrl);
                existing.ImageUrl = await SaveFileAsync(imageFile);
            }

            await _context.SaveChangesAsync();

            return _mapper.Map<TeamMemberResponseDTO>(existing);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.TeamMembers.FindAsync(id);
            if (entity == null)
                return false;

            DeleteFile(entity.ImageUrl);

            _context.TeamMembers.Remove(entity);
            await _context.SaveChangesAsync();

            return true;
        }

        private async Task<string> SaveFileAsync(IFormFile file)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "team");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/uploads/team/{uniqueFileName}";
        }

        private void DeleteFile(string imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl))
                return;

            var relativePath = imageUrl.TrimStart('/');
            var fullPath = Path.Combine(_env.WebRootPath, relativePath);

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }
    }
}


