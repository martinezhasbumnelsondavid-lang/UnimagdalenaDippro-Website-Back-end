using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.Dtos;

namespace dippro_website_backEnd.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TeamController : ControllerBase
    {
        private readonly SliderDbContext _context;
        private readonly IWebHostEnvironment _env;
        
        public TeamController(SliderDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        
        private async Task<string> SaveFile(IFormFile file)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "team");
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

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
            if (string.IsNullOrEmpty(imageUrl)) return;

            var relativePath = imageUrl.TrimStart('/');
            var fullPath = Path.Combine(_env.WebRootPath, relativePath);

            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }
        }
        
        private static TeamMemberDto ToDto(TeamMember member) => new()
        {
            IdDto = member.Id,
            NameDto = member.Name,
            RoleDto = member.Role,
            DescriptionDto = member.Description,
            ImageUrlDto = member.ImageUrl
        };
        
        private static TeamMember ToEntity(TeamMemberDto dto) => new()
        {
            Id = dto.IdDto,
            Name = dto.NameDto,
            Role = dto.RoleDto,
            Description = dto.DescriptionDto,
            ImageUrl = dto.ImageUrlDto
        };
        
        // ENPOINTS CRUD
        // GET: api/team
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TeamMemberDto>>> GetAll()
        {
            var members = await _context.TeamMembers.ToListAsync();
            return Ok(members.Select(ToDto));
        }
        
        //POST: api/team/upload
        [HttpPost("upload")]
        public async Task<IActionResult> Create([FromForm] TeamMemberDto newMemberDto, IFormFile? file)
        {
            var newMember = ToEntity(newMemberDto);
            
            if (file != null && file.Length > 0)
            {
                newMember.ImageUrl = await SaveFile(file);
            }
            else
            {
                newMember.ImageUrl = string.Empty;
            }

            _context.TeamMembers.Add(newMember);
            await _context.SaveChangesAsync();
            
            return CreatedAtAction(nameof(GetAll), new { id = newMember.Id }, ToDto(newMember));
        }
        
        // PUT: api/team/update/{id}
        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, [FromForm] TeamMemberDto updatedDto, IFormFile? file)
        {
            if (id != updatedDto.IdDto) return BadRequest("El ID de la ruta no coincide con el ID del objeto.");

            var existingMember = await _context.TeamMembers
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (existingMember == null) return NotFound();
            
            var updated =  ToEntity(updatedDto);

            if (file != null && file.Length > 0)
            {
                DeleteFile(existingMember.ImageUrl); 
                updated.ImageUrl = await SaveFile(file);
            }
            else
            {
                updated.ImageUrl = existingMember.ImageUrl; 
            }

            _context.Entry(updated).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.TeamMembers.AnyAsync(e => e.Id == id)) return NotFound();
                throw;
            }

            return Ok(ToDto(updated));
        }
        
        // DELETE: api/team/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var member = await _context.TeamMembers.FindAsync(id);
            if (member == null) return NotFound();

            DeleteFile(member.ImageUrl);

            _context.TeamMembers.Remove(member);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}

