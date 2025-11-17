using Microsoft.AspNetCore.Mvc;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.Dtos;

namespace dippro_website_backEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeaturedTopCompanyController : ControllerBase
    {
        private readonly SliderDbContext _context;
        private readonly IWebHostEnvironment _env;

        public FeaturedTopCompanyController(SliderDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        
        private void DeleteFile(string? logoUrl)
        {
            if (string.IsNullOrEmpty(logoUrl)) return;

            var relativePath = logoUrl.TrimStart('/');
            var fullPath = Path.Combine(_env.WebRootPath, relativePath);

            if (System.IO.File.Exists(fullPath))
                System.IO.File.Delete(fullPath);
        }

        // GET: api/FeaturedTopCompany
        [HttpGet]
        public IActionResult GetAll()
        {
            var companies = _context.FeaturedTopCompanies
                .Select(c => new FeaturedTopCompanyDto
                {
                    Id = c.Id,
                    PeriodNameDto = c.PeriodName,
                    CompanyNameDto = c.CompanyName,
                    LogoUrlDto = c.LogoUrl,
                    HighlightReasonDto = c.HighlightReason,
                    InternsCountDto = c.InternsCount,
                    SatisfactionPercentageDto = c.SatisfactionPercentage,
                    YearsAlliedDto = c.YearsAllied
                })
                .ToList();

            return Ok(companies);
        }

        // POST: api/FeaturedTopCompany/upload
        [HttpPost("upload")]
        public async Task<IActionResult> Upload(
            [FromForm] string PeriodName,
            [FromForm] string CompanyName,
            [FromForm] string HighlightReason,
            [FromForm] int InternsCount,
            [FromForm] int SatisfactionPercentage,
            [FromForm] int YearsAllied,
            [FromForm] IFormFile? File)
        {
            string? imagePath = null;

            if (File != null && File.Length > 0)
            {
                var uploadsDir = Path.Combine(_env.WebRootPath, "uploads", "featured-top");
                if (!Directory.Exists(uploadsDir))
                    Directory.CreateDirectory(uploadsDir);

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(File.FileName)}";
                var filePath = Path.Combine(uploadsDir, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await File.CopyToAsync(stream);
                }

                imagePath = $"/uploads/featured-top/{fileName}";
            }

            var newCompany = new FeaturedTopCompany
            {
                PeriodName = PeriodName,
                CompanyName = CompanyName,
                HighlightReason = HighlightReason,
                InternsCount = InternsCount,
                SatisfactionPercentage = SatisfactionPercentage,
                YearsAllied = YearsAllied,
                LogoUrl = imagePath
            };

            _context.FeaturedTopCompanies.Add(newCompany);
            await _context.SaveChangesAsync();

            var dto = new FeaturedTopCompanyDto
            {
                Id = newCompany.Id,
                PeriodNameDto = newCompany.PeriodName,
                CompanyNameDto = newCompany.CompanyName,
                LogoUrlDto = newCompany.LogoUrl,
                HighlightReasonDto = newCompany.HighlightReason,
                InternsCountDto = newCompany.InternsCount,
                SatisfactionPercentageDto = newCompany.SatisfactionPercentage,
                YearsAlliedDto = newCompany.YearsAllied
            };

            return Ok(dto);
        }

        // PUT: api/FeaturedTopCompany/update/{id}
        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(
            int id,
            [FromForm] string PeriodName,
            [FromForm] string CompanyName,
            [FromForm] string HighlightReason,
            [FromForm] int InternsCount,
            [FromForm] int SatisfactionPercentage,
            [FromForm] int YearsAllied,
            [FromForm] IFormFile? File)
        {
            var company = await _context.FeaturedTopCompanies.FindAsync(id);
            if (company == null) return NotFound();

            company.PeriodName = PeriodName;
            company.CompanyName = CompanyName;
            company.HighlightReason = HighlightReason;
            company.InternsCount = InternsCount;
            company.SatisfactionPercentage = SatisfactionPercentage;
            company.YearsAllied = YearsAllied;

            if (File != null && File.Length > 0)
            {
                var uploadsDir = Path.Combine(_env.WebRootPath, "uploads", "featured-top");
                if (!Directory.Exists(uploadsDir))
                    Directory.CreateDirectory(uploadsDir);

                DeleteFile(company.LogoUrl);

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(File.FileName)}";
                var filePath = Path.Combine(uploadsDir, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await File.CopyToAsync(stream);
                }

                company.LogoUrl = $"/uploads/featured-top/{fileName}";
            }

            await _context.SaveChangesAsync();

            var dto = new FeaturedTopCompanyDto
            {
                Id = company.Id,
                PeriodNameDto = company.PeriodName,
                CompanyNameDto = company.CompanyName,
                LogoUrlDto = company.LogoUrl,
                HighlightReasonDto = company.HighlightReason,
                InternsCountDto = company.InternsCount,
                SatisfactionPercentageDto = company.SatisfactionPercentage,
                YearsAlliedDto = company.YearsAllied
            };

            return Ok(dto);
        }

        // DELETE: api/FeaturedTopCompany/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var company = await _context.FeaturedTopCompanies.FindAsync(id);
            if (company == null) return NotFound();

            DeleteFile(company.LogoUrl);

            _context.FeaturedTopCompanies.Remove(company);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}