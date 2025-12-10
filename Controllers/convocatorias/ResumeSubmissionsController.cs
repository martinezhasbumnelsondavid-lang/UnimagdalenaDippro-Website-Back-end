using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using dippro_website_backEnd.DTOs.Convocatorias.ResumeSubmissions;
using dippro_website_backEnd.Services.Interfaces.Convocatorias.ResumeSubmissions;
using System.IO;
using System.Linq;

namespace dippro_website_backEnd.Controllers.Convocatorias
{
    [ApiController]
    [Route("api/[controller]")]
    public class ResumeSubmissionsController : ControllerBase
    {
        private readonly IResumeSubmissionService _service;

        public ResumeSubmissionsController(IResumeSubmissionService service)
        {
            _service = service;
        }
        
        [HttpGet("test-auth")]
        [AllowAnonymous]
        public IActionResult TestAuth()
        {
            var hasAuth = User?.Identity?.IsAuthenticated ?? false;
            var roles = User?.FindAll(System.Security.Claims.ClaimTypes.Role).Select(c => c.Value).ToList() ?? new List<string>();
            var username = User?.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.UniqueName)?.Value ?? "No autenticado";
            var authHeader = Request.Headers["Authorization"].FirstOrDefault();
            var hasToken = !string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer ");

            var claimsList = new List<object>();
            if (User?.Claims != null)
            {
                claimsList = User.Claims.Select(c => new { c.Type, c.Value }).Cast<object>().ToList();
            }
            
            return Ok(new
            {
                hasTokenInHeader = hasToken,
                authHeader = hasToken ? "Bearer ***" : "No encontrado",
                isAuthenticated = hasAuth,
                username = username,
                roles = roles,
                allClaims = claimsList
            });
        }
        
        [HttpGet]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult<List<ResumeSubmissionResponseDTO>>> GetAll([FromQuery] int? convocatoriaId)
        {
            // Logging para diagnóstico
            var hasAuth = User?.Identity?.IsAuthenticated ?? false;
            var roles = User?.FindAll(System.Security.Claims.ClaimTypes.Role).Select(c => c.Value).ToList() ?? new List<string>();
            var username = User?.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.UniqueName)?.Value ?? "Unknown";
            
            System.Diagnostics.Debug.WriteLine($"[ResumeSubmissions] Usuario: {username}, Autenticado: {hasAuth}, Roles: {string.Join(", ", roles)}");
            
            var submissions = await _service.GetAllAsync(convocatoriaId);
            return Ok(submissions);
        }
        
        [HttpGet("{id:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult<ResumeSubmissionResponseDTO>> GetById(int id)
        {
            var submission = await _service.GetByIdAsync(id);
            if (submission == null)
                return NotFound(new { message = "Hoja de vida no encontrada." });

            return Ok(submission);
        }
        
        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult<ResumeSubmissionResponseDTO>> Create(
            [FromForm] int convocatoriaId,
            [FromForm] string studentName,
            [FromForm] string? studentCode,
            [FromForm] string? identificationNumber,
            [FromForm] IFormFile resumeFile)
        {
            var dto = new ResumeSubmissionCreateDTO
            {
                ConvocatoriaId = convocatoriaId,
                StudentName = studentName,
                StudentCode = string.IsNullOrWhiteSpace(studentCode) ? null : studentCode,
                IdentificationNumber = string.IsNullOrWhiteSpace(identificationNumber) ? null : identificationNumber
            };

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var created = await _service.CreateAsync(dto, resumeFile);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Error al crear la hoja de vida: {ex.Message}" });
            }
        }
        
        [HttpPut("{id:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult<ResumeSubmissionResponseDTO>> Update(
            int id,
            [FromForm] string? studentName,
            [FromForm] string? studentCode,
            [FromForm] string? identificationNumber,
            [FromForm] IFormFile? resumeFile)
        {
            var dto = new ResumeSubmissionUpdateDTO
            {
                StudentName = string.IsNullOrWhiteSpace(studentName) ? null : studentName,
                StudentCode = string.IsNullOrWhiteSpace(studentCode) ? null : studentCode,
                IdentificationNumber = string.IsNullOrWhiteSpace(identificationNumber) ? null : identificationNumber
            };

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var updated = await _service.UpdateAsync(id, dto, resumeFile);
                if (updated == null)
                    return NotFound(new { message = "Hoja de vida no encontrada." });

                return Ok(updated);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Error al actualizar la hoja de vida: {ex.Message}" });
            }
        }
        
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted)
                return NotFound(new { message = "Hoja de vida no encontrada." });

            return NoContent();
        }
        
        [HttpGet("export/{convocatoriaId:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> ExportByConvocatoria(int convocatoriaId)
        {
            try
            {
                var zipBytes = await _service.ExportByConvocatoriaAsync(convocatoriaId);
                
                var submissions = await _service.GetAllAsync(convocatoriaId);
                var convocatoriaTitle = submissions.FirstOrDefault()?.Convocatoria?.Title ?? "Convocatoria";
                
                var fileName = $"HojasDeVida_{SanitizeFileName(convocatoriaTitle)}_{DateTime.Now:yyyyMMdd_HHmmss}.zip";
                
                return File(zipBytes, "application/zip", fileName);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Error al exportar las hojas de vida: {ex.Message}" });
            }
        }

        private string SanitizeFileName(string fileName)
        {
            var invalidChars = Path.GetInvalidFileNameChars();
            var sanitized = new string(fileName.Select(c => invalidChars.Contains(c) ? '_' : c).ToArray());
            return sanitized.Length > 50 ? sanitized.Substring(0, 50) : sanitized;
        }
    }
}

