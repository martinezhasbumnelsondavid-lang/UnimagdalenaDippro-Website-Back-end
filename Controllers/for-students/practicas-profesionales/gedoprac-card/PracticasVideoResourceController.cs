using dippro_website_backEnd.Data;
using dippro_website_backEnd.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace dippro_website_backEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PracticasVideoResourceController : ControllerBase
    {
        private readonly SliderDbContext _context;
        private readonly IWebHostEnvironment _env;

        public PracticasVideoResourceController(SliderDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        
        // GET: api/PracticasVideoResource
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PracticasVideoResourceGedopracCard>>> GetVideos()
        {
            return await _context.PracticasVideoResourceGedopracCards.ToListAsync();
        }
        
        // POST: api/PracticasVideoResource
        [HttpPost]
        public async Task<ActionResult> PostVideo(
            [FromForm] string title,
            [FromForm] string fileUrl,
            [FromForm] string? description,
            [FromForm] string? duration)
        {
            string? thumbnail = null;
            
            if (fileUrl.Contains("watch?v="))
            {
                var videoId = fileUrl.Split("watch?v=").Last().Split('&').First();
                fileUrl = $"https://www.youtube.com/embed/{videoId}";
                thumbnail = $"https://img.youtube.com/vi/{videoId}/maxresdefault.jpg";
            }

            var video = new PracticasVideoResourceGedopracCard()
            {
                Title = title,
                Description = description ?? "",
                FileUrl = fileUrl,
                ThumbnailUrl = thumbnail,
                Duration = duration
            };

            _context.PracticasVideoResourceGedopracCards.Add(video);
            await _context.SaveChangesAsync();

            return Ok(video);
        }
        
        // PUT: api/PracticasVideoResource/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> PutVideo(
            int id,
            [FromForm] string title,
            [FromForm] string fileUrl,
            [FromForm] string? description,
            [FromForm] string? duration)
        {
            var video = await _context.PracticasVideoResourceGedopracCards.FindAsync(id);
            if (video == null) return NotFound();

            string? thumbnail = null;
            if (fileUrl.Contains("watch?v="))
            {
                var videoId = fileUrl.Split("watch?v=").Last().Split('&').First();
                fileUrl = $"https://www.youtube.com/embed/{videoId}";
                thumbnail = $"https://img.youtube.com/vi/{videoId}/maxresdefault.jpg";
            }

            video.Title = title;
            video.Description = description ?? "";
            video.FileUrl = fileUrl;
            video.ThumbnailUrl = thumbnail;
            video.Duration = duration;

            await _context.SaveChangesAsync();

            return Ok(video);
        }
        
        // DELETE: api/PracticasVideoResource/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteVideo(int id)
        {
            var video = await _context.PracticasVideoResourceGedopracCards.FindAsync(id);
            if (video == null) return NotFound();

            _context.PracticasVideoResourceGedopracCards.Remove(video);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}