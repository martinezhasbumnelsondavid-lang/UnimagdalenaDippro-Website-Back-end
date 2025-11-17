using Microsoft.AspNetCore.Mvc;
using dippro_website_backEnd.Models;
using Microsoft.EntityFrameworkCore;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.Dtos;

namespace dippro_website_backEnd.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SliderController : ControllerBase
    {
        private readonly SliderDbContext _context;
        private readonly IWebHostEnvironment _hostingEnvironment;

        public SliderController(SliderDbContext context, IWebHostEnvironment hostingEnvironment)
        {
            _context = context;
            _hostingEnvironment = hostingEnvironment;
        }

        private void DeletePhysicalFile(string imageUrl)
        {
            var webRootPath =  _hostingEnvironment.WebRootPath;
            
            if (imageUrl.StartsWith("/uploads/"))
            {
                var filePath = Path.Combine(webRootPath, imageUrl.TrimStart('/'));

                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SlideDto>>> GetAll()
        {
            var slides = await _context.Slides
                .AsNoTracking()
                .Select(s => new SlideDto
                {
                    Id = s.Id,
                    ImageUrl = s.ImageUrl,
                    Title = s.Title
                })
                .ToListAsync();

            return Ok(slides);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SlideDto>> GetById(int id)
        {
            var slide = await _context.Slides
                .AsNoTracking()
                .Where(s => s.Id == id)
                .Select(s => new SlideDto
                {
                    Id = s.Id,
                    ImageUrl = s.ImageUrl,
                    Title = s.Title
                })
                .FirstOrDefaultAsync();

            if (slide == null) return NotFound();
            return Ok(slide);
        }
        
        [HttpPost("upload")]
        public async Task<IActionResult> UploadImage([FromForm] IFormFile file, [FromForm] string title)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { error = "No se ha enviado ningún archivo." });
            
            var uploadsFolder = Path.Combine(_hostingEnvironment.WebRootPath, "uploads");

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream =  new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var newSlide = new Slide()
            {
                ImageUrl = $"/uploads/{uniqueFileName}",
                Title = title ?? "Nueva imagen subida"
            };

            _context.Slides.Add(newSlide);
            await _context.SaveChangesAsync();

            var dto = new SlideDto()
            {
                Id = newSlide.Id,
                ImageUrl = newSlide.ImageUrl,
                Title = newSlide.Title
            };
            
            return Ok(dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSlide(int id, [FromBody] SlideUpdateDto updateDto)
        {
            if (id != updateDto.Id)
                return BadRequest(new { error = "El ID de la ruta no coincide con el ID del objeto." });
            
            var slide = await _context.Slides.FindAsync(id);
            if (slide == null) return NotFound();
            
            slide.Title = updateDto.Title ?? slide.Title;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Slides.AnyAsync(s => s.Id == id))
                {
                    return NotFound();
                }

                throw;
            }

            var dto = new SlideDto
            {
                Id = slide.Id,
                ImageUrl = slide.ImageUrl,
                Title = slide.Title
            };

            return Ok(dto);
        }

        [HttpPut("update-file/{id}")]
        public async Task<IActionResult> UpdateSlideFile(int id, [FromForm] IFormFile file)
        {
            var slide = await _context.Slides.FindAsync(id);
            if (slide == null) return NotFound();

            if (file == null || file.Length == 0)
                return BadRequest(new { error = "No se ha enviado ningún archivo para actualizar." });
            
            DeletePhysicalFile(slide.ImageUrl);
            
            var uploadsFolder =  Path.Combine(_hostingEnvironment.WebRootPath, "uploads");

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);
            
            var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var newFilePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream =  new FileStream(newFilePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            
            slide.ImageUrl = $"/uploads/{uniqueFileName}";
            
            await _context.SaveChangesAsync();

            var dto = new SlideDto
            {
                Id = slide.Id,
                ImageUrl = slide.ImageUrl,
                Title = slide.Title
            };
            
            return Ok(dto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var slide = await _context.Slides.FindAsync(id);
            if (slide == null) return NotFound();
            
            DeletePhysicalFile(slide.ImageUrl);
            
            _context.Slides.Remove(slide);
            
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}