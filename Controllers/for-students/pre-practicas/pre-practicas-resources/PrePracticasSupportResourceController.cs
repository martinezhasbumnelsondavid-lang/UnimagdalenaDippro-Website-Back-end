using dippro_website_backEnd.Data;
using dippro_website_backEnd.DTOs;
using dippro_website_backEnd.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace dippro_website_backEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PrePracticasSupportResourceController : ControllerBase
    {
        private readonly SliderDbContext _context;
        private readonly IWebHostEnvironment _env;

        public PrePracticasSupportResourceController(SliderDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        private string GetUploadPath() =>
            Path.Combine(_env.WebRootPath, "uploads", "prePracticasSupport");

        private void DeleteOldFile(string? relativePath)
        {
            if (!string.IsNullOrEmpty(relativePath))
            {
                var fullPath = Path.Combine(_env.WebRootPath, relativePath.TrimStart('/'));
                if (System.IO.File.Exists(fullPath))
                    System.IO.File.Delete(fullPath);
            }
        }

        // 🔹 GET: api/PrePracticasSupportResource
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PrePracticasSupportResourceDto>>> GetResources()
        {
            var result = await _context.PrePracticasSupportResources
                .Select(r => new PrePracticasSupportResourceDto
                {
                    IdDto = r.Id,
                    TitleDto = r.Title,
                    DescriptionDto = r.Description,
                    ResourceTypeDto = r.ResourceType,
                    FileUrlDto = r.FileUrl,
                    ThumbnailUrlDto = r.ThumbnailUrl,
                    DurationDto = r.Duration,
                    CategoryDto = r.Category,
                    FileSizeDto = r.FileSize
                })
                .ToListAsync();

            return Ok(result);
        }

        // 🔹 POST: api/PrePracticasSupportResource (multipart/form-data)
        [HttpPost]
        public async Task<ActionResult<PrePracticasSupportResourceDto>> PostResource(
            [FromForm] string title,
            [FromForm] string resourceType,
            [FromForm] string? description,
            [FromForm] string? videoUrl,
            [FromForm] string? category,
            [FromForm] string? duration,
            [FromForm] IFormFile? file)
        {
            string? fileUrl = null;
            string? thumbnailUrl = null;
            long? fileSize = null;

            if (resourceType != "video" && file != null)
            {
                var uploadsFolder = GetUploadPath();
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var fileName = $"{Guid.NewGuid()}_{file.FileName}";
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                    await file.CopyToAsync(stream);

                fileUrl = $"/uploads/prePracticasSupport/{fileName}";
                fileSize = file.Length;
            }
            else if (resourceType == "video" && !string.IsNullOrEmpty(videoUrl))
            {
                if (videoUrl.Contains("watch?v="))
                {
                    var videoId = videoUrl.Split("watch?v=").Last().Split('&').First();
                    videoUrl = $"https://www.youtube.com/embed/{videoId}";
                    thumbnailUrl = $"https://img.youtube.com/vi/{videoId}/maxresdefault.jpg";
                }
            }

            var resource = new PrePracticasSupportResource
            {
                Title = title,
                Description = description ?? "",
                ResourceType = resourceType,
                FileUrl = resourceType == "video" ? videoUrl : fileUrl,
                ThumbnailUrl = thumbnailUrl,
                Category = category,
                Duration = duration,
                FileSize = fileSize
            };

            _context.PrePracticasSupportResources.Add(resource);
            await _context.SaveChangesAsync();

            var dto = new PrePracticasSupportResourceDto
            {
                IdDto = resource.Id,
                TitleDto = resource.Title,
                DescriptionDto = resource.Description,
                ResourceTypeDto = resource.ResourceType,
                FileUrlDto = resource.FileUrl,
                ThumbnailUrlDto = resource.ThumbnailUrl,
                DurationDto = resource.Duration,
                CategoryDto = resource.Category,
                FileSizeDto = resource.FileSize
            };

            return CreatedAtAction(nameof(GetResources), new { id = dto.IdDto }, dto);
        }

        // 🔹 PUT: api/PrePracticasSupportResource/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> PutResource(
            int id,
            [FromForm] string title,
            [FromForm] string resourceType,
            [FromForm] string? description,
            [FromForm] string? videoUrl,
            [FromForm] string? category,
            [FromForm] string? duration,
            [FromForm] IFormFile? file)
        {
            var resource = await _context.PrePracticasSupportResources.FindAsync(id);
            if (resource == null) return NotFound();

            resource.Title = title;
            resource.Description = description ?? "";
            resource.ResourceType = resourceType;
            resource.Category = category;
            resource.Duration = duration;

            if (resourceType != "video" && file != null)
            {
                DeleteOldFile(resource.FileUrl);

                var uploadsFolder = GetUploadPath();
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var fileName = $"{Guid.NewGuid()}_{file.FileName}";
                var newPath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(newPath, FileMode.Create))
                    await file.CopyToAsync(stream);

                resource.FileUrl = $"/uploads/prePracticasSupport/{fileName}";
                resource.FileSize = file.Length;
                resource.ThumbnailUrl = null; // no aplica a archivos
            }
            else if (resourceType == "video" && !string.IsNullOrEmpty(videoUrl))
            {
                if (videoUrl.Contains("watch?v="))
                {
                    var videoId = videoUrl.Split("watch?v=").Last().Split('&').First();
                    resource.FileUrl = $"https://www.youtube.com/embed/{videoId}";
                    resource.ThumbnailUrl = $"https://img.youtube.com/vi/{videoId}/maxresdefault.jpg";
                }
                else
                {
                    resource.FileUrl = videoUrl;
                    resource.ThumbnailUrl = null;
                }
            }

            _context.Entry(resource).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // 🔹 DELETE: api/PrePracticasSupportResource/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteResource(int id)
        {
            var resource = await _context.PrePracticasSupportResources.FindAsync(id);
            if (resource == null) return NotFound();

            if (resource.ResourceType != "video")
                DeleteOldFile(resource.FileUrl);

            _context.PrePracticasSupportResources.Remove(resource);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}