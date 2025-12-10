using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using dippro_website_backEnd.DTOs;

namespace dippro_website_backEnd.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentTestimonyGalleryImagesController : ControllerBase
    {
        private readonly IStudentTestimonyGalleryImageService _service;
        private readonly IWebHostEnvironment _env;

        public StudentTestimonyGalleryImagesController(
            IStudentTestimonyGalleryImageService service,
            IWebHostEnvironment env)
        {
            _service = service;
            _env = env;
        }

        // GET: api/StudentTestimonyGalleryImages/testimony/{testimonyId}
        [HttpGet("testimony/{testimonyId:int}")]
        public async Task<IActionResult> GetByTestimonyId(int testimonyId)
        {
            var images = await _service.GetAllByTestimonyIdAsync(testimonyId);
            return Ok(images);
        }

        // GET: api/StudentTestimonyGalleryImages/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var image = await _service.GetByIdAsync(id);
            return image == null ? NotFound() : Ok(image);
        }

        // POST: api/StudentTestimonyGalleryImages (multipart/form-data)
        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Create(
            [FromForm] int testimonyId,
            [FromForm] IFormFile image,
            [FromForm] int order = 0)
        {
            try
            {
                if (image == null || image.Length == 0)
                    return BadRequest(new { message = "Debe proporcionar una imagen." });
                
                var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "studentTestimoniesGallery");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var fileName = $"{Guid.NewGuid()}_{image.FileName}";
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                    await image.CopyToAsync(stream);

                var imageUrl = $"/uploads/studentTestimoniesGallery/{fileName}";
                
                var galleryImage = await _service.CreateAsync(testimonyId, imageUrl, order);
                return CreatedAtAction(nameof(GetById), new { id = galleryImage.Id }, galleryImage);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT: api/StudentTestimonyGalleryImages/{id} (multipart/form-data)
        [HttpPut("{id:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Update(
            int id,
            [FromForm] IFormFile? image,
            [FromForm] int? order)
        {
            try
            {
                var currentImage = await _service.GetByIdAsync(id);
                if (currentImage == null)
                    return NotFound(new { message = "Imagen de galería no encontrada." });

                string? imageUrl = null;
                
                if (image != null && image.Length > 0)
                {
                    // Eliminar imagen anterior
                    if (!string.IsNullOrEmpty(currentImage.ImageUrl))
                    {
                        var oldPath = Path.Combine(_env.WebRootPath, currentImage.ImageUrl.TrimStart('/'));
                        if (System.IO.File.Exists(oldPath))
                            System.IO.File.Delete(oldPath);
                    }

                    // Guardar nueva imagen
                    var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "studentTestimoniesGallery");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    var fileName = $"{Guid.NewGuid()}_{image.FileName}";
                    var filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                        await image.CopyToAsync(stream);

                    imageUrl = $"/uploads/studentTestimoniesGallery/{fileName}";
                }
                
                var updatedImage = await _service.UpdateAsync(id, imageUrl, order);
                return Ok(updatedImage);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("no encontrada"))
                    return NotFound(new { message = ex.Message });
                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE: api/StudentTestimonyGalleryImages/{id}
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var image = await _service.GetByIdAsync(id);
                if (image == null)
                    return NotFound(new { message = "Imagen de galería no encontrada." });
                
                if (!string.IsNullOrEmpty(image.ImageUrl))
                {
                    var imagePath = Path.Combine(_env.WebRootPath, image.ImageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(imagePath))
                        System.IO.File.Delete(imagePath);
                }
                
                var result = await _service.DeleteAsync(id);
                if (!result)
                    return NotFound(new { message = "Imagen de galería no encontrada." });

                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}

