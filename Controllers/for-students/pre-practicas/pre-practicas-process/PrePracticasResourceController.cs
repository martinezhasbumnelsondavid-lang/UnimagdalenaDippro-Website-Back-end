using dippro_website_backEnd.Data;
using dippro_website_backEnd.DTOs;
using dippro_website_backEnd.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace dippro_website_backEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PrePracticasResourceController : ControllerBase
    {
        private readonly SliderDbContext _context;
        private readonly IWebHostEnvironment _env;

        public PrePracticasResourceController(SliderDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        private string GetUploadPath() =>
            Path.Combine(_env.WebRootPath, "uploads", "pre-processRes");

        private void DeleteOldFile(string relativePath)
        {
            if (!string.IsNullOrEmpty(relativePath))
            {
                var fullPath = Path.Combine(_env.WebRootPath, relativePath.TrimStart('/'));
                if (System.IO.File.Exists(fullPath))
                    System.IO.File.Delete(fullPath);
            }
        }

        // GET: api/PrePracticasResource?stepNumber=3
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PrePracticasResourceDto>>> GetResources([FromQuery] int? stepNumber)
        {
            var query = _context.PrePracticasResources.AsQueryable();
            if (stepNumber.HasValue)
                query = query.Where(r => r.StepNumber == stepNumber.Value);

            var result = await query
                .Select(r => new PrePracticasResourceDto
                {
                    IdDto = r.Id,
                    StepNumberDto = r.StepNumber,
                    TitleDto = r.Title,
                    FileUrlDto = r.FileUrl,
                    IconNameDto = r.IconName
                })
                .ToListAsync();

            return Ok(result);
        }

        // POST: api/PrePracticasResource
        [HttpPost]
        public async Task<ActionResult<PrePracticasResourceDto>> PostResource(
            [FromForm] int stepNumber,
            [FromForm] string title,
            [FromForm] IFormFile file)
        {
            if (file == null) return BadRequest("No se ha enviado archivo.");

            var uploadsFolder = GetUploadPath();
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid()}_{file.FileName}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
                await file.CopyToAsync(stream);

            var resource = new PrePracticasResource
            {
                StepNumber = stepNumber,
                Title = title,
                FileUrl = $"/uploads/pre-processRes/{fileName}",
                IconName = "FileText"
            };

            _context.PrePracticasResources.Add(resource);
            await _context.SaveChangesAsync();

            var dto = new PrePracticasResourceDto
            {
                IdDto = resource.Id,
                StepNumberDto = resource.StepNumber,
                TitleDto = resource.Title,
                FileUrlDto = resource.FileUrl,
                IconNameDto = resource.IconName
            };

            return CreatedAtAction(nameof(GetResources), new { id = dto.IdDto }, dto);
        }

        // PUT: api/PrePracticasResource/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> PutResource(
            int id,
            [FromForm] string title,
            [FromForm] string iconName,
            [FromForm] IFormFile? file)
        {
            var resource = await _context.PrePracticasResources.FindAsync(id);
            if (resource == null) return NotFound();

            resource.Title = title;
            resource.IconName = iconName;

            if (file != null)
            {
                DeleteOldFile(resource.FileUrl);

                var uploadsFolder = GetUploadPath();
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var fileName = $"{Guid.NewGuid()}_{file.FileName}";
                var newPath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(newPath, FileMode.Create))
                    await file.CopyToAsync(stream);

                resource.FileUrl = $"/uploads/pre-processRes/{fileName}";
            }

            _context.Entry(resource).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/PrePracticasResource/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteResource(int id)
        {
            var resource = await _context.PrePracticasResources.FindAsync(id);
            if (resource == null) return NotFound();

            DeleteOldFile(resource.FileUrl);

            _context.PrePracticasResources.Remove(resource);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}