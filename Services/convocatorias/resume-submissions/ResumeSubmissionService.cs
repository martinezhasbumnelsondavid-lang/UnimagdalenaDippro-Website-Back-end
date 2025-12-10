using AutoMapper;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.DTOs.Convocatorias.ResumeSubmissions;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.Services.Interfaces.Convocatorias.ResumeSubmissions;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.IO.Compression;
using System.Text;
using System.Linq;

namespace dippro_website_backEnd.Services.Convocatorias.ResumeSubmissions
{
    public class ResumeSubmissionService : IResumeSubmissionService
    {
        private readonly SliderDbContext _context;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _env;
        private const string UPLOAD_FOLDER = "resume-submissions";
        private static readonly string[] ALLOWED_EXTENSIONS = { ".pdf", ".doc", ".docx" };
        private const long MAX_FILE_SIZE = 3 * 1024 * 1024;

        public ResumeSubmissionService(SliderDbContext context, IMapper mapper, IWebHostEnvironment env)
        {
            _context = context;
            _mapper = mapper;
            _env = env;
        }

        public async Task<List<ResumeSubmissionResponseDTO>> GetAllAsync(int? convocatoriaId = null)
        {
            var query = _context.ResumeSubmissions
                .Include(r => r.Convocatoria)
                .AsQueryable();

            if (convocatoriaId.HasValue)
                query = query.Where(r => r.ConvocatoriaId == convocatoriaId.Value);

            var submissions = await query
                .OrderByDescending(r => r.CreatedAt)
                .ThenByDescending(r => r.Id)
                .ToListAsync();

            return submissions.Select(r => _mapper.Map<ResumeSubmissionResponseDTO>(r)).ToList();
        }

        public async Task<ResumeSubmissionResponseDTO?> GetByIdAsync(int id)
        {
            var submission = await _context.ResumeSubmissions
                .Include(r => r.Convocatoria)
                .FirstOrDefaultAsync(r => r.Id == id);
            
            return submission == null ? null : _mapper.Map<ResumeSubmissionResponseDTO>(submission);
        }

        public async Task<ResumeSubmissionResponseDTO> CreateAsync(ResumeSubmissionCreateDTO dto, IFormFile resumeFile)
        {
            if (resumeFile == null || resumeFile.Length == 0)
                throw new ArgumentException("Debe subir un archivo de hoja de vida.");

            // Validar extensión del archivo
            var fileExtension = Path.GetExtension(resumeFile.FileName).ToLowerInvariant();
            if (!ALLOWED_EXTENSIONS.Contains(fileExtension))
                throw new ArgumentException($"Tipo de archivo no permitido. Solo se permiten: {string.Join(", ", ALLOWED_EXTENSIONS)}");

            // Validar tamaño máximo del archivo (3MB)
            if (resumeFile.Length > MAX_FILE_SIZE)
                throw new ArgumentException($"El archivo excede el tamaño máximo permitido de 3MB. Tamaño actual: {FormatFileSize(resumeFile.Length)}");

            // Validar que se proporcione al menos StudentCode o IdentificationNumber
            if (string.IsNullOrWhiteSpace(dto.StudentCode) && string.IsNullOrWhiteSpace(dto.IdentificationNumber))
                throw new ArgumentException("Debe proporcionar el código institucional o el número de identificación.");

            // Validar que la convocatoria exista y esté disponible
            var convocatoria = await _context.Convocatorias.FindAsync(dto.ConvocatoriaId);
            if (convocatoria == null)
                throw new ArgumentException("La convocatoria especificada no existe.");

            // Validar que la convocatoria esté activa
            if (convocatoria.Status != "Activa")
                throw new InvalidOperationException($"La convocatoria no está disponible para recibir postulaciones. Estado actual: {convocatoria.Status}");

            // Validar que la convocatoria no haya expirado
            var today = DateTime.UtcNow.Date;
            if (convocatoria.EndDate.Date < today)
                throw new InvalidOperationException("La convocatoria ha expirado y ya no acepta postulaciones.");
            
            if (convocatoria.StartDate.Date > today)
                throw new InvalidOperationException("La convocatoria aún no ha comenzado.");
            
            var tipoPostulacionUpper = convocatoria.TipoPostulacion?.ToUpper() ?? "";
            if (tipoPostulacionUpper != "HOJA DE VIDA" && 
                tipoPostulacionUpper != "HOJADEVIDA" && 
                !(tipoPostulacionUpper.Contains("HOJA") && tipoPostulacionUpper.Contains("VIDA")))
            {
                throw new InvalidOperationException($"Esta convocatoria no acepta postulaciones mediante hoja de vida. Tipo de postulación: {convocatoria.TipoPostulacion}");
            }

            var submission = _mapper.Map<ResumeSubmission>(dto);
            submission.ResumeFilePath = await SaveFileAsync(resumeFile, null);

            _context.ResumeSubmissions.Add(submission);
            await _context.SaveChangesAsync();
            
            await _context.Entry(submission).Reference(r => r.Convocatoria).LoadAsync();

            return _mapper.Map<ResumeSubmissionResponseDTO>(submission);
        }

        public async Task<ResumeSubmissionResponseDTO?> UpdateAsync(int id, ResumeSubmissionUpdateDTO dto, IFormFile? resumeFile)
        {
            var submission = await _context.ResumeSubmissions
                .Include(r => r.Convocatoria)
                .FirstOrDefaultAsync(r => r.Id == id);
            
            if (submission == null)
                return null;
            
            var newStudentCode = dto.StudentCode ?? submission.StudentCode;
            var newIdentificationNumber = dto.IdentificationNumber ?? submission.IdentificationNumber;
            
            if (string.IsNullOrWhiteSpace(newStudentCode) && string.IsNullOrWhiteSpace(newIdentificationNumber))
                throw new ArgumentException("Debe proporcionar el código institucional o el número de identificación.");
            
            if (resumeFile != null && resumeFile.Length > 0)
            {
                var fileExtension = Path.GetExtension(resumeFile.FileName).ToLowerInvariant();
                if (!ALLOWED_EXTENSIONS.Contains(fileExtension))
                    throw new ArgumentException($"Tipo de archivo no permitido. Solo se permiten: {string.Join(", ", ALLOWED_EXTENSIONS)}");
                
                if (resumeFile.Length > MAX_FILE_SIZE)
                    throw new ArgumentException($"El archivo excede el tamaño máximo permitido de 3MB. Tamaño actual: {FormatFileSize(resumeFile.Length)}");
                
                submission.ResumeFilePath = await SaveFileAsync(resumeFile, submission.ResumeFilePath);
            }

            _mapper.Map(dto, submission);
            submission.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return _mapper.Map<ResumeSubmissionResponseDTO>(submission);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var submission = await _context.ResumeSubmissions.FindAsync(id);
            if (submission == null)
                return false;

            // Eliminar archivo físico
            if (!string.IsNullOrEmpty(submission.ResumeFilePath))
            {
                DeleteFile(submission.ResumeFilePath);
            }

            _context.ResumeSubmissions.Remove(submission);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<byte[]> ExportByConvocatoriaAsync(int convocatoriaId)
        {
            var convocatoria = await _context.Convocatorias
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == convocatoriaId);

            if (convocatoria == null)
                throw new ArgumentException("La convocatoria especificada no existe.");

            // Obtener todas las hojas de vida de la convocatoria
            var submissions = await _context.ResumeSubmissions
                .AsNoTracking()
                .Where(r => r.ConvocatoriaId == convocatoriaId)
                .OrderBy(r => r.StudentName)
                .ThenBy(r => r.CreatedAt)
                .ToListAsync();

            if (submissions.Count == 0)
                throw new InvalidOperationException("No hay hojas de vida para exportar en esta convocatoria.");

            // Crear archivo ZIP en memoria
            using (var memoryStream = new MemoryStream())
            {
                using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                {
                    // Crear archivo de índice con información de los estudiantes
                    var indexEntry = archive.CreateEntry($"Indice_HojasDeVida_{SanitizeFileName(convocatoria.Title)}.txt");
                    using (var indexStream = indexEntry.Open())
                    using (var indexWriter = new StreamWriter(indexStream, Encoding.UTF8))
                    {
                        indexWriter.WriteLine("ÍNDICE DE HOJAS DE VIDA");
                        indexWriter.WriteLine("=".PadRight(60, '='));
                        indexWriter.WriteLine($"Convocatoria: {convocatoria.Title}");
                        indexWriter.WriteLine($"Fecha de exportación: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                        indexWriter.WriteLine($"Total de hojas de vida: {submissions.Count}");
                        indexWriter.WriteLine();
                        indexWriter.WriteLine("-".PadRight(60, '-'));
                        indexWriter.WriteLine();

                        int index = 1;
                        foreach (var submission in submissions)
                        {
                            var fileName = GetResumeFileName(submission, index);
                            indexWriter.WriteLine($"{index}. {submission.StudentName}");
                            indexWriter.WriteLine($"   Código Institucional: {submission.StudentCode ?? "N/A"}");
                            indexWriter.WriteLine($"   Número de Identificación: {submission.IdentificationNumber ?? "N/A"}");
                            indexWriter.WriteLine($"   Fecha de envío: {submission.CreatedAt:yyyy-MM-dd HH:mm:ss}");
                            indexWriter.WriteLine($"   Archivo: {fileName}");
                            indexWriter.WriteLine();
                            index++;
                        }
                    }
                    
                    int fileIndex = 1;
                    foreach (var submission in submissions)
                    {
                        if (string.IsNullOrEmpty(submission.ResumeFilePath))
                            continue;

                        var physicalPath = Path.Combine(_env.WebRootPath, submission.ResumeFilePath.TrimStart('/'));
                        if (!File.Exists(physicalPath))
                            continue;

                        var fileName = GetResumeFileName(submission, fileIndex);
                        var entry = archive.CreateEntry(fileName);
                        
                        using (var entryStream = entry.Open())
                        using (var fileStream = new FileStream(physicalPath, FileMode.Open, FileAccess.Read))
                        {
                            await fileStream.CopyToAsync(entryStream);
                        }

                        fileIndex++;
                    }
                }

                return memoryStream.ToArray();
            }
        }

        #region Helper Methods

        private async Task<string> SaveFileAsync(IFormFile file, string? existingPath)
        {
            if (!string.IsNullOrEmpty(existingPath))
            {
                DeleteFile(existingPath);
            }

            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", UPLOAD_FOLDER);
            
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var uniqueFileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/uploads/{UPLOAD_FOLDER}/{uniqueFileName}";
        }

        private void DeleteFile(string relativePath)
        {
            if (string.IsNullOrEmpty(relativePath))
                return;

            var fullPath = Path.Combine(_env.WebRootPath, relativePath.TrimStart('/'));
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }

        private string FormatFileSize(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            double len = bytes;
            int order = 0;
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len = len / 1024;
            }
            return $"{len:0.##} {sizes[order]}";
        }

        private string SanitizeFileName(string fileName)
        {
            var invalidChars = Path.GetInvalidFileNameChars();
            var sanitized = new string(fileName.Select(c => invalidChars.Contains(c) ? '_' : c).ToArray());
            return sanitized.Length > 50 ? sanitized.Substring(0, 50) : sanitized;
        }

        private string GetResumeFileName(ResumeSubmission submission, int index)
        {
            var studentName = SanitizeFileName(submission.StudentName);
            var extension = Path.GetExtension(submission.ResumeFilePath);
            
            var identifier = !string.IsNullOrWhiteSpace(submission.StudentCode) 
                ? submission.StudentCode 
                : submission.IdentificationNumber ?? "";

            var fileName = $"{index:00}_{studentName}_{identifier}{extension}";
            return fileName.Length > 100 ? $"{index:00}_{studentName.Substring(0, Math.Min(50, studentName.Length))}_{identifier}{extension}" : fileName;
        }

        #endregion
    }
}

