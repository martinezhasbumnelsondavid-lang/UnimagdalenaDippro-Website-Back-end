using dippro_website_backEnd.Data;
using dippro_website_backEnd.DTOs;
using dippro_website_backEnd.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace dippro_website_backEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentTestimonyController : ControllerBase
    {
        private readonly IStudentTestimonyService _testimonyService;
        private readonly IStudentService _studentService;
        private readonly IStudentTestimonyGalleryImageService _galleryImageService;
        private readonly IWebHostEnvironment _env;

        public StudentTestimonyController(
            IStudentTestimonyService testimonyService,
            IStudentService studentService,
            IStudentTestimonyGalleryImageService galleryImageService,
            IWebHostEnvironment env)
        {
            _testimonyService = testimonyService;
            _studentService = studentService;
            _galleryImageService = galleryImageService;
            _env = env;
        }
        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StudentTestimonyResponseDTO>>> GetAll()
        {
            var testimonies = await _testimonyService.GetAllAsync();
            return Ok(testimonies);
        }
        
        [HttpGet("{id:int}")]
        public async Task<ActionResult<StudentTestimonyResponseDTO>> GetById(int id)
        {
            var testimony = await _testimonyService.GetByIdAsync(id);
            if (testimony == null) return NotFound();
            return Ok(testimony);
        }
        
        // POST: api/StudentTestimonies (multipart/form-data)
        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult> Post(
            [FromForm] int studentId,
            [FromForm] int programaRequeridoId,
            [FromForm] int testimonyCompanyId,
            [FromForm] string? duration,
            [FromForm] string? shortText,
            [FromForm] string? fullText,
            [FromForm] string? achievements,
            [FromForm] string? recommendations,
            [FromForm] string? videoThumbnailUrl,
            [FromForm] string? videoUrl,
            [FromForm] IFormFile? profileImage,
            [FromForm] List<IFormFile>? galleryImages)
        {
            try
            {
                string? profileImageUrl = null;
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
                    
                    await _studentService.UpdateProfileImageAsync(studentId, profileImageUrl);
                }
                
                var galleryImageDtos = new List<StudentTestimonyGalleryImageCreateDTO>();
                if (galleryImages != null && galleryImages.Count > 0)
                {
                    var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "studentTestimoniesGallery");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    int order = 1;
                    foreach (var img in galleryImages)
                    {
                        var fileName = $"{Guid.NewGuid()}_{img.FileName}";
                        var filePath = Path.Combine(uploadsFolder, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                            await img.CopyToAsync(stream);

                        galleryImageDtos.Add(new StudentTestimonyGalleryImageCreateDTO
                        {
                            ImageUrl = $"/uploads/studentTestimoniesGallery/{fileName}",
                            Order = order++
                        });
                    }
                }
                
                var videoDtos = new List<StudentTestimonyVideoCreateDTO>();
                if (!string.IsNullOrEmpty(videoUrl))
                {
                    videoDtos.Add(new StudentTestimonyVideoCreateDTO
                    {
                        VideoUrl = videoUrl,
                        VideoThumbnailUrl = videoThumbnailUrl,
                        Order = 1
                    });
                }
                
                var achievementDtos = ParseListString(achievements, "Achievements");
                var recommendationDtos = ParseRecommendationsString(recommendations);
                
                var dto = new StudentTestimonyCreateDTO
                {
                    StudentId = studentId,
                    ProgramaRequeridoId = programaRequeridoId,
                    TestimonyCompanyId = testimonyCompanyId,
                    Duration = duration,
                    ShortText = shortText,
                    FullText = fullText,
                    Videos = videoDtos,
                    GalleryImages = galleryImageDtos,
                    Achievements = achievementDtos,
                    Recommendations = recommendationDtos
                };

                var testimony = await _testimonyService.CreateAsync(dto);
                return Ok(testimony);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        private List<StudentTestimonyAchievementCreateDTO> ParseListString(string? listString, string type)
        {
            var result = new List<StudentTestimonyAchievementCreateDTO>();
            if (string.IsNullOrWhiteSpace(listString))
                return result;

            try
            {
                var items = System.Text.Json.JsonSerializer.Deserialize<List<string>>(listString);
                if (items != null)
                {
                    int order = 1;
                    foreach (var item in items)
                    {
                        if (!string.IsNullOrWhiteSpace(item))
                        {
                            result.Add(new StudentTestimonyAchievementCreateDTO
                            {
                                Description = item.Trim(),
                                Order = order++
                            });
                        }
                    }
                }
            }
            catch
            {
                var items = listString.Split(',', StringSplitOptions.RemoveEmptyEntries);
                int order = 1;
                foreach (var item in items)
                {
                    if (!string.IsNullOrWhiteSpace(item))
                    {
                        result.Add(new StudentTestimonyAchievementCreateDTO
                        {
                            Description = item.Trim(),
                            Order = order++
                        });
                    }
                }
            }

            return result;
        }

        private List<StudentTestimonyRecommendationCreateDTO> ParseRecommendationsString(string? listString)
        {
            var result = new List<StudentTestimonyRecommendationCreateDTO>();
            if (string.IsNullOrWhiteSpace(listString))
                return result;

            try
            {
                var items = System.Text.Json.JsonSerializer.Deserialize<List<string>>(listString);
                if (items != null)
                {
                    int order = 1;
                    foreach (var item in items)
                    {
                        if (!string.IsNullOrWhiteSpace(item))
                        {
                            result.Add(new StudentTestimonyRecommendationCreateDTO
                            {
                                Description = item.Trim(),
                                Order = order++
                            });
                        }
                    }
                }
            }
            catch
            {
                var items = listString.Split(',', StringSplitOptions.RemoveEmptyEntries);
                int order = 1;
                foreach (var item in items)
                {
                    if (!string.IsNullOrWhiteSpace(item))
                    {
                        result.Add(new StudentTestimonyRecommendationCreateDTO
                        {
                            Description = item.Trim(),
                            Order = order++
                        });
                    }
                }
            }

            return result;
        }

        // PUT: api/StudentTestimonies/{id}
        [HttpPut("{id:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Put(
            int id,
            [FromForm] int studentId,
            [FromForm] int programaRequeridoId,
            [FromForm] int testimonyCompanyId,
            [FromForm] string? duration,
            [FromForm] string? shortText,
            [FromForm] string? fullText,
            [FromForm] string? achievements,
            [FromForm] string? recommendations,
            [FromForm] string? videoUrl,
            [FromForm] string? videoThumbnailUrl,
            [FromForm] IFormFile? profileImage,
            [FromForm] List<IFormFile>? galleryImages)
        {
            try
            {
                if (profileImage != null)
                {
                    var student = await _studentService.GetByIdAsync(studentId);
                    if (student == null)
                        return NotFound(new { message = "Estudiante no encontrado" });
                    
                    if (!string.IsNullOrEmpty(student.ProfileImageUrl))
                    {
                        var oldPath = Path.Combine(_env.WebRootPath, student.ProfileImageUrl.TrimStart('/'));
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

                    var profileImageUrl = $"/uploads/studentTestimonies/{fileName}";
                    await _studentService.UpdateProfileImageAsync(studentId, profileImageUrl);
                }
                
                var galleryImageDtos = new List<StudentTestimonyGalleryImageCreateDTO>();
                
                // Si se suben nuevas imágenes, se eliminarán las antiguas (físicamente) y se reemplazarán por las nuevas
                if (galleryImages != null && galleryImages.Count > 0)
                {
                    var existingGalleryImages = await _galleryImageService.GetAllByTestimonyIdAsync(id);
                    foreach (var existingImage in existingGalleryImages)
                    {
                        // Eliminar archivo físico
                        if (!string.IsNullOrEmpty(existingImage.ImageUrl))
                        {
                            var filePath = Path.Combine(_env.WebRootPath, existingImage.ImageUrl.TrimStart('/'));
                            if (System.IO.File.Exists(filePath))
                            {
                                try
                                {
                                    System.IO.File.Delete(filePath);
                                }
                                catch
                                {
                                    // Log error pero continuar
                                }
                            }
                        }
                    }
                    
                    var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "studentTestimoniesGallery");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    int order = 1;
                    foreach (var img in galleryImages)
                    {
                        var fileName = $"{Guid.NewGuid()}_{img.FileName}";
                        var filePath = Path.Combine(uploadsFolder, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                            await img.CopyToAsync(stream);

                        galleryImageDtos.Add(new StudentTestimonyGalleryImageCreateDTO
                        {
                            ImageUrl = $"/uploads/studentTestimoniesGallery/{fileName}",
                            Order = order++
                        });
                    }
                }
                // Si no se suben nuevas imágenes, mantener las existentes
                else
                {
                    var existingGalleryImages = await _galleryImageService.GetAllByTestimonyIdAsync(id);
                    foreach (var existingImage in existingGalleryImages)
                    {
                        galleryImageDtos.Add(new StudentTestimonyGalleryImageCreateDTO
                        {
                            ImageUrl = existingImage.ImageUrl,
                            Order = existingImage.Order
                        });
                    }
                }
                
                var videoDtos = new List<StudentTestimonyVideoCreateDTO>();
                if (!string.IsNullOrEmpty(videoUrl))
                {
                    videoDtos.Add(new StudentTestimonyVideoCreateDTO
                    {
                        VideoUrl = videoUrl,
                        VideoThumbnailUrl = videoThumbnailUrl,
                        Order = 1
                    });
                }
                
                var achievementDtos = ParseListString(achievements, "Achievements");
                var recommendationDtos = ParseRecommendationsString(recommendations);
                
                var dto = new StudentTestimonyUpdateDTO
                {
                    StudentId = studentId,
                    ProgramaRequeridoId = programaRequeridoId,
                    TestimonyCompanyId = testimonyCompanyId,
                    Duration = duration,
                    ShortText = shortText,
                    FullText = fullText,
                    Videos = videoDtos,
                    GalleryImages = galleryImageDtos,
                    Achievements = achievementDtos,
                    Recommendations = recommendationDtos
                };

                var testimony = await _testimonyService.UpdateAsync(id, dto);
                return Ok(testimony);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("no encontrado") || ex.Message.Contains("no existe"))
                    return NotFound(new { message = ex.Message });
                return BadRequest(new { message = ex.Message });
            }
        }
        
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var testimony = await _testimonyService.GetByIdAsync(id);
                if (testimony == null)
                    return NotFound(new { message = "Testimonio no encontrado" });
                
                if (testimony.GalleryImages != null && testimony.GalleryImages.Any())
                {
                    foreach (var galleryImage in testimony.GalleryImages)
                    {
                        var path = Path.Combine(_env.WebRootPath, galleryImage.ImageUrl.TrimStart('/'));
                        if (System.IO.File.Exists(path))
                            System.IO.File.Delete(path);
                    }
                }

                var result = await _testimonyService.DeleteAsync(id);
                if (!result)
                    return NotFound(new { message = "Testimonio no encontrado" });

                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
