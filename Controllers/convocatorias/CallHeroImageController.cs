using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.Models;

namespace dippro_website_backEnd.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CallHeroImageController : ControllerBase
    {
        private readonly SliderDbContext _context;
        private readonly IWebHostEnvironment _hostingEnvironment;
        
        public CallHeroImageController(SliderDbContext context, IWebHostEnvironment hostingEnvironment)
        {
            _context = context;
            _hostingEnvironment = hostingEnvironment;
        }
        
        private string GetFilePath(string fileName)
        {
            return Path.Combine(_hostingEnvironment.WebRootPath, "uploads", "call-hero-images", fileName);
        }
        
        private void DeleteOldFile(string relativePath)
        {
            if (!string.IsNullOrEmpty(relativePath) && relativePath != "/")
            {
                var fullPath = Path.Combine(_hostingEnvironment.WebRootPath, relativePath.TrimStart('/'));
                if (System.IO.File.Exists(fullPath))
                {
                    System.IO.File.Delete(fullPath);
                }
            }
        }
        
        // GET: api/CallHeroImage
        [HttpGet]
        public async Task<ActionResult<CallHeroImage>> GetImage()
        {
            var image = await _context.CallHeroImage.FirstOrDefaultAsync(i => i.Id == 1);

            if (image == null)
            {
                // Si no existe, creamos un registro vacío
                image = new CallHeroImage();
                _context.CallHeroImage.Add(image);
                await _context.SaveChangesAsync();
            }

            return image;
        }
        
        // POST: api/CallHeroImage/update/1
        [HttpPost("update/{id}")]
        public async Task<IActionResult> UploadImage(int id, [FromForm] IFormFile file)
        {
            if (id != 1)
            {
                return BadRequest("Solo se puede actualizar el registro de imagen de fondo con Id=1.");
            }
            
            if (file == null || file.Length == 0)
            {
                return BadRequest("No se ha proporcionado ningún archivo.");
            }
            
            var imageRecord = await _context.CallHeroImage.FirstOrDefaultAsync(i => i.Id == 1);
            if (imageRecord == null)
            {
                imageRecord = new CallHeroImage();
                _context.CallHeroImage.Add(imageRecord);
            }
            
            DeleteOldFile(imageRecord.ImageUrl);
            
            var uploadPath = Path.Combine(_hostingEnvironment.WebRootPath, "uploads", "call-hero-images");
            if (!Directory.Exists(uploadPath))
            {
                Directory.CreateDirectory(uploadPath);
            }
            
            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
            var fileName = $"{Guid.NewGuid()}{fileExtension}";
            var fullPath = GetFilePath(fileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            
            imageRecord.ImageUrl = $"/uploads/call-hero-images/{fileName}";
            
            _context.Entry(imageRecord).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(new { ImageUrl = imageRecord.ImageUrl });
        }
        
        // DELETE: api/CallHeroImage/delete/1
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteImage(int id)
        {
            if (id != 1)
            {
                return BadRequest("Solo se puede eliminar el registro de imagen de fondo con Id=1.");
            }
            
            var imageRecord = await _context.CallHeroImage.FirstOrDefaultAsync(i => i.Id == 1);
            
            if (imageRecord == null || string.IsNullOrEmpty(imageRecord.ImageUrl))
            {
                return NotFound("No hay imagen de fondo configurada para eliminar.");
            }
            
            DeleteOldFile(imageRecord.ImageUrl);
            
            imageRecord.ImageUrl = string.Empty;
            _context.Entry(imageRecord).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            
            return NoContent();
        }
    }
}