using dippro_website_backEnd.Data;
using dippro_website_backEnd.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace dippro_website_backEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentTestimonyController : ControllerBase
    {
        private readonly SliderDbContext _context;
        private readonly IWebHostEnvironment _env;

        public StudentTestimonyController(SliderDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StudentTestimony>>> GetAll()
        {
            return await _context.StudentTestimonies.ToListAsync();
        }
        
        [HttpGet("{id}")]
        public async Task<ActionResult<StudentTestimony>> GetById(int id)
        {
            var testimony = await _context.StudentTestimonies.FindAsync(id);
            if (testimony == null) return NotFound();
            return testimony;
        }
        
        // POST: api/StudentTestimonies (multipart/form-data)
        [HttpPost]
        public async Task<ActionResult> Post(
            [FromForm] string name,
            [FromForm] string program,
            [FromForm] string company,
            [FromForm] string? location,
            [FromForm] string? duration,
            [FromForm] string? shortText,
            [FromForm] string? fullText,
            [FromForm] string? achievements,
            [FromForm] string? recommendations,
            [FromForm] string? linkedinUrl,
            [FromForm] string? email,
            [FromForm] string? companyWebsite,
            [FromForm] string? videoThumbnailUrl,
            [FromForm] string? videoUrl,
            [FromForm] IFormFile? profileImage,
            [FromForm] List<IFormFile>? galleryImages)
        {
            string? profileImageUrl = null;
            string? galleryPaths = null;
            
            if (profileImage != null)
            {
                var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "studentTestimonies");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var fileName = $"{Guid.NewGuid()}_{profileImage.FileName}";
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                    await profileImage.CopyToAsync(stream);

                profileImageUrl = $"/uploads/studentTestimonies/{fileName}";
            }
            
            if (galleryImages != null && galleryImages.Count > 0)
            {
                var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "studentTestimoniesGallery");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var imageUrls = new List<string>();
                foreach (var img in galleryImages)
                {
                    var fileName = $"{Guid.NewGuid()}_{img.FileName}";
                    var filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                        await img.CopyToAsync(stream);

                    imageUrls.Add($"/uploads/studentTestimoniesGallery/{fileName}");
                }

                galleryPaths = string.Join(",", imageUrls);
            }
            
            string? finalThumbnail = videoThumbnailUrl; // ✅ usa la miniatura enviada si existe

            if (!string.IsNullOrEmpty(videoUrl))
            {
                string? videoId = null;

                // Detectar el ID según el formato
                if (videoUrl.Contains("watch?v="))
                    videoId = videoUrl.Split("watch?v=").Last().Split('&').First();
                else if (videoUrl.Contains("youtu.be/"))
                    videoId = videoUrl.Split("youtu.be/").Last().Split('?').First();
                else if (videoUrl.Contains("/embed/"))
                    videoId = videoUrl.Split("/embed/").Last().Split('?').First();

                if (!string.IsNullOrEmpty(videoId))
                {
                    // Normalizar la URL
                    videoUrl = $"https://www.youtube.com/embed/{videoId}";

                    // Si no viene miniatura, generarla automáticamente
                    if (string.IsNullOrEmpty(finalThumbnail))
                        finalThumbnail = $"https://img.youtube.com/vi/{videoId}/maxresdefault.jpg";
                }
            }
            
            var testimony = new StudentTestimony
            {
                Name = name,
                Program = program,
                Company = company,
                Location = location,
                Duration = duration,
                ShortText = shortText,
                FullText = fullText,
                Achievements = achievements,
                Recommendations = recommendations,
                LinkedinUrl = linkedinUrl,
                Email = email,
                CompanyWebsite = companyWebsite,
                ProfileImageUrl = profileImageUrl,
                VideoUrl = videoUrl,
                VideoThumbnailUrl = finalThumbnail,
                GalleryImages = galleryPaths
            };
            
            Console.WriteLine($"VideoURL: {videoUrl}");
            Console.WriteLine($"Thumbnail: {finalThumbnail}");

            _context.StudentTestimonies.Add(testimony);
            await _context.SaveChangesAsync();

            return Ok(testimony);
        }

        // PUT: api/StudentTestimonies/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(
            int id,
            [FromForm] string name,
            [FromForm] string program,
            [FromForm] string company,
            [FromForm] string? location,
            [FromForm] string? duration,
            [FromForm] string? shortText,
            [FromForm] string? fullText,
            [FromForm] string? achievements,
            [FromForm] string? recommendations,
            [FromForm] string? linkedinUrl,
            [FromForm] string? email,
            [FromForm] string? companyWebsite,
            [FromForm] string? videoUrl,
            [FromForm] string? videoThumbnailUrl,
            [FromForm] IFormFile? profileImage,
            [FromForm] List<IFormFile>? galleryImages)
        {
            var testimony = await _context.StudentTestimonies.FindAsync(id);
            if (testimony == null) return NotFound();

            testimony.Name = name;
            testimony.Program = program;
            testimony.Company = company;
            testimony.Location = location;
            testimony.Duration = duration;
            testimony.ShortText = shortText;
            testimony.FullText = fullText;
            testimony.Achievements = achievements;
            testimony.Recommendations = recommendations;
            testimony.LinkedinUrl = linkedinUrl;
            testimony.Email = email;
            testimony.CompanyWebsite = companyWebsite;
            
            if (profileImage != null)
            {
                if (!string.IsNullOrEmpty(testimony.ProfileImageUrl))
                {
                    var oldPath = Path.Combine(_env.WebRootPath, testimony.ProfileImageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "studentTestimonies");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var fileName = $"{Guid.NewGuid()}_{profileImage.FileName}";
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                    await profileImage.CopyToAsync(stream);

                testimony.ProfileImageUrl = $"/uploads/studentTestimonies/{fileName}";
            }
            
            if (galleryImages != null && galleryImages.Count > 0)
            {
                var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "studentTestimoniesGallery");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var imageUrls = new List<string>();
                foreach (var img in galleryImages)
                {
                    var fileName = $"{Guid.NewGuid()}_{img.FileName}";
                    var filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                        await img.CopyToAsync(stream);

                    imageUrls.Add($"/uploads/studentTestimoniesGallery/{fileName}");
                }

                testimony.GalleryImages = string.Join(",", imageUrls);
            }

            if (!string.IsNullOrEmpty(videoUrl))
            {
                string? normalizedVideoUrl = videoUrl;
                string? finalThumbnail = videoThumbnailUrl;

                if (videoUrl.Contains("watch?v="))
                {
                    var videoId = videoUrl.Split("watch?v=").Last().Split('&').First();
                    normalizedVideoUrl = $"https://www.youtube.com/embed/{videoId}";
                    if (string.IsNullOrEmpty(finalThumbnail))
                        finalThumbnail = $"https://img.youtube.com/vi/{videoId}/hqdefault.jpg";
                }
                else if (videoUrl.Contains("youtu.be/"))
                {
                    var videoId = videoUrl.Split("youtu.be/").Last().Split('?').First();
                    normalizedVideoUrl = $"https://www.youtube.com/embed/{videoId}";
                    if (string.IsNullOrEmpty(finalThumbnail))
                        finalThumbnail = $"https://img.youtube.com/vi/{videoId}/hqdefault.jpg";
                }

                testimony.VideoUrl = normalizedVideoUrl;
                testimony.VideoThumbnailUrl = finalThumbnail;
            }

            await _context.SaveChangesAsync();
            return NoContent();
        }
        
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var testimony = await _context.StudentTestimonies.FindAsync(id);
            if (testimony == null) return NotFound();
            
            if (!string.IsNullOrEmpty(testimony.ProfileImageUrl))
            {
                var path = Path.Combine(_env.WebRootPath, testimony.ProfileImageUrl.TrimStart('/'));
                if (System.IO.File.Exists(path))
                    System.IO.File.Delete(path);
            }
            
            if (!string.IsNullOrEmpty(testimony.GalleryImages))
            {
                var imagePaths = testimony.GalleryImages.Split(",");
                foreach (var img in imagePaths)
                {
                    var path = Path.Combine(_env.WebRootPath, img.TrimStart('/'));
                    if (System.IO.File.Exists(path))
                        System.IO.File.Delete(path);
                }
            }

            _context.StudentTestimonies.Remove(testimony);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
