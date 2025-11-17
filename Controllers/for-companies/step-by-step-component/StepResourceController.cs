using dippro_website_backEnd.Data;
using dippro_website_backEnd.Models;
using Microsoft.AspNetCore.Mvc;

namespace dippro_website_backEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StepResourceController : ControllerBase
    {
        private readonly SliderDbContext _context;
        private readonly IWebHostEnvironment _env;

        public StepResourceController(SliderDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        
        // GET: api/StepResource?stepNumber=1
        [HttpGet]
        public IActionResult GetByStep([FromQuery] int stepNumber)
        {
            var resources = _context.StepResources
                .Where(r => r.StepNumber == stepNumber)
                .OrderBy(r => r.Id)
                .ToList();
            return Ok(resources);
        }
        
        // POST: api/StepResource/upload
        [HttpPost("upload")]
        public async Task<IActionResult> Upload([FromForm] int StepNumber, [FromForm] string Title, [FromForm] string ButtonLabel, [FromForm] string IconName, [FromForm] IFormFile File)
        {
            if (File == null || File.Length == 0)
                return BadRequest("Debe subir un archivo.");

            var uploadsDir = Path.Combine(_env.WebRootPath, "uploads", "step-resources");
            if (!Directory.Exists(uploadsDir))
                Directory.CreateDirectory(uploadsDir);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(File.FileName)}";
            var filePath = Path.Combine(uploadsDir, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await File.CopyToAsync(stream);
            }

            var resource = new StepResource
            {
                StepNumber = StepNumber,
                Title = Title,
                ButtonLabel = ButtonLabel,
                IconName = IconName,
                FileUrl = $"/uploads/step-resources/{fileName}"
            };

            _context.StepResources.Add(resource);
            await _context.SaveChangesAsync();

            return Ok(resource);
        }
        
        // PUT: api/StepResource/update/{id}
        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, [FromForm] int StepNumber, [FromForm] string Title, [FromForm] string ButtonLabel, [FromForm] string IconName, [FromForm] IFormFile? File)
        {
            var resource = await _context.StepResources.FindAsync(id);
            if (resource == null) return NotFound();

            resource.StepNumber = StepNumber;
            resource.Title = Title;
            resource.ButtonLabel = ButtonLabel;
            resource.IconName = IconName;
            
            if (File != null && File.Length > 0)
            {
                var uploadsDir = Path.Combine(_env.WebRootPath, "uploads", "step-resources");
                if (!Directory.Exists(uploadsDir))
                    Directory.CreateDirectory(uploadsDir);
                
                if (!string.IsNullOrEmpty(resource.FileUrl))
                {
                    var oldPath = Path.Combine(_env.WebRootPath, resource.FileUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(File.FileName)}";
                var filePath = Path.Combine(uploadsDir, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await File.CopyToAsync(stream);
                }
                resource.FileUrl = $"/uploads/step-resources/{fileName}";
            }

            await _context.SaveChangesAsync();
            return Ok(resource);
        }
        
        // DELETE: api/StepResource/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var resource = await _context.StepResources.FindAsync(id);
            if (resource == null) return NotFound();
            
            if (!string.IsNullOrEmpty(resource.FileUrl))
            {
                var oldPath = Path.Combine(_env.WebRootPath, resource.FileUrl.TrimStart('/'));
                if (System.IO.File.Exists(oldPath))
                    System.IO.File.Delete(oldPath);
            }

            _context.StepResources.Remove(resource);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}