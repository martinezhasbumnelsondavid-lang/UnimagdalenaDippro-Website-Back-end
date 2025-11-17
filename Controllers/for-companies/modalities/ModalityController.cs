using Microsoft.AspNetCore.Mvc;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.DTOs;

namespace dippro_website_backEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ModalityController : ControllerBase
    {
        private readonly SliderDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ModalityController(SliderDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // ✅ GET: api/modality
        [HttpGet]
        public IActionResult GetAll()
        {
            var modalities = _context.Modalities.ToList();

            var dtoList = modalities.Select(m => new ModalityDTO
            {
                IdDto = m.Id,
                TitleDto = m.Title,
                DurationDto = m.Duration,
                DescriptionDto = m.Description,
                RequirementsDto = m.Requirements,
                ColorDto = m.Color,
                IconNameDto = m.IconName,
                FullDescriptionDto = m.FullDescription,
                FilePathDto = m.FilePath
            }).ToList();

            return Ok(dtoList);
        }

        // ✅ GET: api/modality/{id}
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var m = _context.Modalities.Find(id);
            if (m == null)
                return NotFound();

            var dto = new ModalityDTO
            {
                IdDto = m.Id,
                TitleDto = m.Title,
                DurationDto = m.Duration,
                DescriptionDto = m.Description,
                RequirementsDto = m.Requirements,
                ColorDto = m.Color,
                IconNameDto = m.IconName,
                FullDescriptionDto = m.FullDescription,
                FilePathDto = m.FilePath
            };

            return Ok(dto);
        }

        // ✅ POST: api/modality
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] ModalityDTO dto, IFormFile? file)
        {
            var modality = new Modality
            {
                Title = dto.TitleDto,
                Duration = dto.DurationDto,
                Description = dto.DescriptionDto,
                Requirements = dto.RequirementsDto,
                Color = dto.ColorDto,
                IconName = dto.IconNameDto,
                FullDescription = dto.FullDescriptionDto
            };

            if (file != null)
            {
                var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads/modalities");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var fileName = $"{Guid.NewGuid()}_{file.FileName}";
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                modality.FilePath = $"/uploads/modalities/{fileName}";
            }

            _context.Modalities.Add(modality);
            await _context.SaveChangesAsync();

            dto.IdDto = modality.Id;
            dto.FilePathDto = modality.FilePath;

            return Ok(dto);
        }

        // ✅ PUT: api/modality/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromForm] ModalityDTO dto, IFormFile? file)
        {
            var modality = _context.Modalities.Find(id);
            if (modality == null)
                return NotFound();

            modality.Title = dto.TitleDto;
            modality.Duration = dto.DurationDto;
            modality.Description = dto.DescriptionDto;
            modality.Requirements = dto.RequirementsDto;
            modality.Color = dto.ColorDto;
            modality.IconName = dto.IconNameDto;
            modality.FullDescription = dto.FullDescriptionDto;

            if (file != null)
            {
                // Eliminar archivo anterior si existe
                if (!string.IsNullOrEmpty(modality.FilePath))
                {
                    var oldPath = Path.Combine(_env.WebRootPath, modality.FilePath.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads/modalities");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var fileName = $"{Guid.NewGuid()}_{file.FileName}";
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                modality.FilePath = $"/uploads/modalities/{fileName}";
            }

            await _context.SaveChangesAsync();

            dto.FilePathDto = modality.FilePath;

            return Ok(dto);
        }

        // ✅ DELETE: api/modality/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var modality = _context.Modalities.Find(id);
            if (modality == null)
                return NotFound();

            if (!string.IsNullOrEmpty(modality.FilePath))
            {
                var filePath = Path.Combine(_env.WebRootPath, modality.FilePath.TrimStart('/'));
                if (System.IO.File.Exists(filePath))
                    System.IO.File.Delete(filePath);
            }

            _context.Modalities.Remove(modality);
            _context.SaveChanges();

            return NoContent();
        }
    }
}