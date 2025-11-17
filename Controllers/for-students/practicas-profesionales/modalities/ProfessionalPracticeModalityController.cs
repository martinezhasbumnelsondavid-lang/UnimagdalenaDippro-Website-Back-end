using Microsoft.AspNetCore.Mvc;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.Models;

namespace dippro_website_backEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfessionalPracticeModalityController : ControllerBase
    {
        private readonly SliderDbContext _context;
        private readonly IWebHostEnvironment _env;
        
        public ProfessionalPracticeModalityController(SliderDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        
        // GET: api/professionalPracticeModality
        [HttpGet]
        public IActionResult GetAll()
        {
            var modalities = _context.ProfessionalPracticeModalities.ToList();
            return Ok(modalities);
        }
        
        // GET: api/professionalPracticeModality/{id}
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var modality = _context.ProfessionalPracticeModalities.Find(id);
            if (modality == null)
                return NotFound();

            return Ok(modality);
        }
        
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] ProfessionalPracticeModality modality, IFormFile? file)
        {
            if (file != null)
            {
                var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads/ProfessionalPracticeModalities");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var fileName = $"{Guid.NewGuid()}_{file.FileName}";
                var filePath = Path.Combine(uploadsFolder, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                modality.FilePath = $"/uploads/ProfessionalPracticeModalities/{fileName}";
            }

            _context.ProfessionalPracticeModalities.Add(modality);
            await _context.SaveChangesAsync();

            return Ok(modality);
        }
        
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromForm] ProfessionalPracticeModality updated, IFormFile? file)
        {
            var modality = _context.ProfessionalPracticeModalities.Find(id);
            if (modality == null)
                return NotFound();

            modality.Title = updated.Title;
            modality.Duration = updated.Duration;
            modality.Description = updated.Description;
            modality.Requirements = updated.Requirements;
            modality.Color = updated.Color;
            modality.IconName = updated.IconName;
            modality.FullDescription = updated.FullDescription;

            if (file != null)
            {
                // Eliminar archivo anterior si existe
                if (!string.IsNullOrEmpty(modality.FilePath))
                {
                    var oldPath = Path.Combine(_env.WebRootPath, modality.FilePath.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads/ProfessionalPracticeModalities");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var fileName = $"{Guid.NewGuid()}_{file.FileName}";
                var filePath = Path.Combine(uploadsFolder, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                modality.FilePath = $"/uploads/ProfessionalPracticeModalities/{fileName}";
            }

            await _context.SaveChangesAsync();
            return Ok(modality);
        }
        
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var modality = _context.ProfessionalPracticeModalities.Find(id);
            if (modality == null)
                return NotFound();

            if (!string.IsNullOrEmpty(modality.FilePath))
            {
                var filePath = Path.Combine(_env.WebRootPath, modality.FilePath.TrimStart('/'));
                if (System.IO.File.Exists(filePath))
                    System.IO.File.Delete(filePath);
            }

            _context.ProfessionalPracticeModalities.Remove(modality);
            _context.SaveChanges();

            return NoContent();
        }
    }
}

