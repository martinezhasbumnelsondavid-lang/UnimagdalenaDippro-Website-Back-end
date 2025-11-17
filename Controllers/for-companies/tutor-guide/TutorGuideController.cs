using Microsoft.AspNetCore.Mvc;
using Api.Models;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.DTOs;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TutorGuideController : ControllerBase
    {
        private readonly SliderDbContext _context;
        private readonly IWebHostEnvironment _env;

        public TutorGuideController(SliderDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        [HttpGet]
        public IActionResult GetResources([FromQuery] int? columnNumberDto)
        {
            var query = _context.TutorGuideResources.AsQueryable();

            if (columnNumberDto.HasValue)
                query = query.Where(r => r.ColumnNumber == columnNumberDto.Value);

            var resources = query
                .Select(r => new TutorGuideResourceDto
                {
                    IdDto = r.Id,
                    TitleDto = r.Title,
                    IconNameDto = r.IconName,
                    FilePathDto = r.FilePath,
                    ColumnNumberDto = r.ColumnNumber
                })
                .ToList();

            return Ok(resources);
        }

        [HttpPost]
        public async Task<IActionResult> AddResource(
            [FromForm] string titleDto,
            [FromForm] string iconNameDto,
            [FromForm] int columnNumberDto,
            [FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Debe subir un archivo.");

            var uploadsPath = Path.Combine(_env.WebRootPath, "uploads", "tutor-guide");
            if (!Directory.Exists(uploadsPath))
                Directory.CreateDirectory(uploadsPath);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(uploadsPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var resource = new TutorGuideResource
            {
                Title = titleDto,
                IconName = iconNameDto,
                ColumnNumber = columnNumberDto,
                FilePath = $"/uploads/tutor-guide/{fileName}"
            };

            _context.TutorGuideResources.Add(resource);
            await _context.SaveChangesAsync();

            var dto = new TutorGuideResourceDto
            {
                IdDto = resource.Id,
                TitleDto = resource.Title,
                IconNameDto = resource.IconName,
                FilePathDto = resource.FilePath,
                ColumnNumberDto = resource.ColumnNumber
            };

            return Ok(dto);
        }

        [HttpPut("{idDto}")]
        public async Task<IActionResult> UpdateResource(
            int idDto,
            [FromForm] string titleDto,
            [FromForm] string iconNameDto,
            [FromForm] int columnNumberDto,
            [FromForm] IFormFile? file)
        {
            var existing = await _context.TutorGuideResources.FindAsync(idDto);
            if (existing == null)
                return NotFound();

            existing.Title = titleDto;
            existing.IconName = iconNameDto;
            existing.ColumnNumber = columnNumberDto;

            if (file != null && file.Length > 0)
            {
                var oldFilePath = Path.Combine(_env.WebRootPath, existing.FilePath.TrimStart('/'));
                if (System.IO.File.Exists(oldFilePath))
                    System.IO.File.Delete(oldFilePath);

                var uploadsPath = Path.Combine(_env.WebRootPath, "uploads", "tutor-guide");
                if (!Directory.Exists(uploadsPath))
                    Directory.CreateDirectory(uploadsPath);

                var newFileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                var newFilePath = Path.Combine(uploadsPath, newFileName);

                using (var stream = new FileStream(newFilePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                existing.FilePath = $"/uploads/tutor-guide/{newFileName}";
            }

            await _context.SaveChangesAsync();

            var updatedDto = new TutorGuideResourceDto
            {
                IdDto = existing.Id,
                TitleDto = existing.Title,
                IconNameDto = existing.IconName,
                FilePathDto = existing.FilePath,
                ColumnNumberDto = existing.ColumnNumber
            };

            return Ok(updatedDto);
        }

        [HttpDelete("{idDto}")]
        public async Task<IActionResult> DeleteResource(int idDto)
        {
            var existing = await _context.TutorGuideResources.FindAsync(idDto);
            if (existing == null)
                return NotFound();

            var filePath = Path.Combine(_env.WebRootPath, existing.FilePath.TrimStart('/'));
            if (System.IO.File.Exists(filePath))
                System.IO.File.Delete(filePath);

            _context.TutorGuideResources.Remove(existing);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}