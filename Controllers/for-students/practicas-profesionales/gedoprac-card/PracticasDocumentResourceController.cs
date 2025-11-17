using dippro_website_backEnd.Data;
using dippro_website_backEnd.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace dippro_website_backEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PracticasDocumentResourceController : ControllerBase
    {
        private readonly SliderDbContext _context;
        private readonly IWebHostEnvironment _env;

        public PracticasDocumentResourceController(SliderDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        
        // GET: api/PracticasDocumentResource
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PracticasDocumentResourceGedopracCard>>> GetDocuments()
        {
            return await _context.PracticasDocumentResourceGedopracCards.ToListAsync();
        }
        
        // POST: api/PracticasDocumentResource
        [HttpPost]
        public async Task<ActionResult> PostDocument(
            [FromForm] string title,
            [FromForm] string resourceType,
            [FromForm] string? description,
            [FromForm] string? category,
            [FromForm] IFormFile file)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "PracticasDocuments");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid()}_{file.FileName}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var fileUrl = $"/uploads/PracticasDocuments/{fileName}";

            var document = new PracticasDocumentResourceGedopracCard
            {
                Title = title,
                Description = description ?? "",
                ResourceType = resourceType,
                FileUrl = fileUrl,
                Category = category
            };

            _context.PracticasDocumentResourceGedopracCards.Add(document);
            await _context.SaveChangesAsync();

            return Ok(document);
        }
        
        // PUT: api/PracticasDocumentResource/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> PutDocument(
            int id,
            [FromForm] string title,
            [FromForm] string resourceType,
            [FromForm] string? description,
            [FromForm] string? category,
            [FromForm] IFormFile? file)
        {
            var document = await _context.PracticasDocumentResourceGedopracCards.FindAsync(id);
            if (document == null) return NotFound();

            document.Title = title;
            document.Description = description ?? "";
            document.ResourceType = resourceType;
            document.Category = category;

            if (file != null)
            {
                if (!string.IsNullOrEmpty(document.FileUrl))
                {
                    var oldPath = Path.Combine(_env.WebRootPath, document.FileUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "PracticasDocuments");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var fileName = $"{Guid.NewGuid()}_{file.FileName}";
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                document.FileUrl = $"/uploads/PracticasDocuments/{fileName}";
            }

            await _context.SaveChangesAsync();
            return Ok(document);
        }
        
        // DELETE: api/PracticasDocumentResource/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDocument(int id)
        {
            var document = await _context.PracticasDocumentResourceGedopracCards.FindAsync(id);
            if (document == null) return NotFound();

            if (!string.IsNullOrEmpty(document.FileUrl))
            {
                var path = Path.Combine(_env.WebRootPath, document.FileUrl.TrimStart('/'));
                if (System.IO.File.Exists(path))
                    System.IO.File.Delete(path);
            }

            _context.PracticasDocumentResourceGedopracCards.Remove(document);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}