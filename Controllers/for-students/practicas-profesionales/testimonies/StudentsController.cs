using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using dippro_website_backEnd.DTOs;

namespace dippro_website_backEnd.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _service;
        private readonly IWebHostEnvironment _env;

        public StudentsController(IStudentService service, IWebHostEnvironment env)
        {
            _service = service;
            _env = env;
        }

        // GET: api/Students
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var students = await _service.GetAllAsync();
            return Ok(students);
        }

        // GET: api/Students/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var student = await _service.GetByIdAsync(id);
            return student == null ? NotFound() : Ok(student);
        }

        // POST: api/Students/create (multipart/form-data)
        [HttpPost("create")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Create(
            [FromForm] string firstName,
            [FromForm] string lastName,
            [FromForm] string? linkedinUrl,
            [FromForm] string? email,
            [FromForm] IFormFile? profileImage)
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
                }

                var dto = new StudentCreateDTO
                {
                    FirstName = firstName,
                    LastName = lastName,
                    LinkedinUrl = linkedinUrl,
                    Email = email,
                    ProfileImageUrl = profileImageUrl
                };

                var student = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = student.Id }, student);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT: api/Students/update/{id} (multipart/form-data)
        [HttpPut("update/{id:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Update(
            int id,
            [FromForm] string firstName,
            [FromForm] string lastName,
            [FromForm] string? linkedinUrl,
            [FromForm] string? email,
            [FromForm] IFormFile? profileImage)
        {
            try
            {
                var currentStudent = await _service.GetByIdAsync(id);
                if (currentStudent == null)
                    return NotFound(new { message = "Estudiante no encontrado" });

                string? profileImageUrl = currentStudent.ProfileImageUrl;
                
                if (profileImage != null)
                {
                    // Eliminar imagen anterior si existe
                    if (!string.IsNullOrEmpty(currentStudent.ProfileImageUrl))
                    {
                        var oldPath = Path.Combine(_env.WebRootPath, currentStudent.ProfileImageUrl.TrimStart('/'));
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

                    profileImageUrl = $"/uploads/studentTestimonies/{fileName}";
                }

                var dto = new StudentUpdateDTO
                {
                    FirstName = firstName,
                    LastName = lastName,
                    LinkedinUrl = linkedinUrl,
                    Email = email,
                    ProfileImageUrl = profileImageUrl
                };

                var student = await _service.UpdateAsync(id, dto);
                return Ok(student);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("no encontrado"))
                    return NotFound(new { message = ex.Message });
                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE: api/Students/delete/{id}
        [HttpDelete("delete/{id:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var student = await _service.GetByIdAsync(id);
                if (student == null)
                    return NotFound(new { message = "Estudiante no encontrado" });
                
                if (!string.IsNullOrEmpty(student.ProfileImageUrl))
                {
                    var imagePath = Path.Combine(_env.WebRootPath, student.ProfileImageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(imagePath))
                        System.IO.File.Delete(imagePath);
                }

                var result = await _service.DeleteAsync(id);
                if (!result)
                    return NotFound(new { message = "Estudiante no encontrado" });
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}

