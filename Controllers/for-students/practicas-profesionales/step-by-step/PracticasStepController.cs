using dippro_website_backEnd.Data;
using dippro_website_backEnd.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace dippro_website_backEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PracticasStepController : ControllerBase
    {
        private readonly SliderDbContext _context;
        private readonly IWebHostEnvironment _env;

        public PracticasStepController(SliderDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: api/PracticasStep
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PracticasStep>>> GetSteps()
        {
            return await _context.PracticasSteps.OrderBy(s => s.StepNumber).ToListAsync();
        }

        // POST: api/PracticasStep (multipart/form-data)
        [HttpPost]
        public async Task<ActionResult> PostStep([FromForm] int stepNumber, [FromForm] string title,
            [FromForm] string subtitle, [FromForm] string description,
            [FromForm] string tips, [FromForm] string color,
            [FromForm] string actions, [FromForm] IFormFile? image)
        {
            string? imageUrl = null;
            if (image != null)
            {
                var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "practicasSteps");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var fileName = $"{Guid.NewGuid()}_{image.FileName}";
                var filePath = Path.Combine(uploadsFolder, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await image.CopyToAsync(stream);
                }

                imageUrl = $"/uploads/practicasSteps/{fileName}";
            }

            var step = new PracticasStep
            {
                StepNumber = stepNumber,
                Title = title,
                Subtitle = subtitle,
                Description = description,
                Tips = tips,
                Color = color,
                Actions = actions,
                ImageUrl = imageUrl ?? string.Empty
            };

            _context.PracticasSteps.Add(step);
            await _context.SaveChangesAsync();
            return Ok(step);
        }

        // PUT: api/PracticasStep/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> PutStep(int id, [FromForm] int stepNumber, [FromForm] string title,
            [FromForm] string subtitle, [FromForm] string description,
            [FromForm] string tips, [FromForm] string color,
            [FromForm] string actions, [FromForm] IFormFile? image)
        {
            var step = await _context.PracticasSteps.FindAsync(id);
            if (step == null) return NotFound();

            step.StepNumber = stepNumber;
            step.Title = title;
            step.Subtitle = subtitle;
            step.Description = description;
            step.Tips = tips;
            step.Color = color;
            step.Actions = actions;

            if (image != null)
            {
                var oldPath = Path.Combine(_env.WebRootPath, step.ImageUrl.TrimStart('/'));
                if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);

                var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "practicasSteps");
                var fileName = $"{Guid.NewGuid()}_{image.FileName}";
                var newPath = Path.Combine(uploadsFolder, fileName);
                using (var stream = new FileStream(newPath, FileMode.Create))
                {
                    await image.CopyToAsync(stream);
                }

                step.ImageUrl = $"/uploads/practicasSteps/{fileName}";
            }

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/PracticasStep/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStep(int id)
        {
            var step = await _context.PracticasSteps.FindAsync(id);
            if (step == null) return NotFound();

            if (!string.IsNullOrEmpty(step.ImageUrl))
            {
                var path = Path.Combine(_env.WebRootPath, step.ImageUrl.TrimStart('/'));
                if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
            }

            _context.PracticasSteps.Remove(step);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}