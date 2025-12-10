using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using dippro_website_backEnd.DTOs;

namespace dippro_website_backEnd.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentTestimonyVideosController : ControllerBase
    {
        private readonly IStudentTestimonyVideoService _service;

        public StudentTestimonyVideosController(IStudentTestimonyVideoService service)
        {
            _service = service;
        }

        // GET: api/StudentTestimonyVideos/testimony/{testimonyId}
        [HttpGet("testimony/{testimonyId:int}")]
        public async Task<IActionResult> GetByTestimonyId(int testimonyId)
        {
            var videos = await _service.GetAllByTestimonyIdAsync(testimonyId);
            return Ok(videos);
        }

        // GET: api/StudentTestimonyVideos/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var video = await _service.GetByIdAsync(id);
            return video == null ? NotFound() : Ok(video);
        }

        // POST: api/StudentTestimonyVideos (multipart/form-data)
        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Create(
            [FromForm] int testimonyId,
            [FromForm] string videoUrl,
            [FromForm] string? videoThumbnailUrl,
            [FromForm] int order = 0)
        {
            try
            {
                var dto = new StudentTestimonyVideoCreateDTO
                {
                    VideoUrl = videoUrl,
                    VideoThumbnailUrl = videoThumbnailUrl,
                    Order = order
                };

                var video = await _service.CreateAsync(testimonyId, dto);
                return CreatedAtAction(nameof(GetById), new { id = video.Id }, video);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT: api/StudentTestimonyVideos/{id} (multipart/form-data)
        [HttpPut("{id:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Update(
            int id,
            [FromForm] string videoUrl,
            [FromForm] string? videoThumbnailUrl,
            [FromForm] int order = 0)
        {
            try
            {
                var dto = new StudentTestimonyVideoCreateDTO
                {
                    VideoUrl = videoUrl,
                    VideoThumbnailUrl = videoThumbnailUrl,
                    Order = order
                };

                var video = await _service.UpdateAsync(id, dto);
                return Ok(video);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("no encontrado"))
                    return NotFound(new { message = ex.Message });
                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE: api/StudentTestimonyVideos/{id}
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _service.DeleteAsync(id);
                if (!result)
                    return NotFound(new { message = "Video no encontrado" });
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}

