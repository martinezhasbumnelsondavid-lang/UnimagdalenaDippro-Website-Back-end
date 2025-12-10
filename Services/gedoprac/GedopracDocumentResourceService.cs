using AutoMapper;
using AutoMapper.QueryableExtensions;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.DTOs.Gedoprac;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.Services.Interfaces.Gedoprac;
using Microsoft.EntityFrameworkCore;

namespace dippro_website_backEnd.Services
{
    public class GedopracDocumentResourceService : IGedopracDocumentResourceService
    {
        private readonly SliderDbContext _context;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _env;
        
        private const string UPLOAD_FOLDER_COMPANIES = "uploads/GEDOPRACForCompaniesDocumentResources";
        private const string UPLOAD_FOLDER_STUDENTS = "uploads/PracticasDocuments";

        public GedopracDocumentResourceService(
            SliderDbContext context,
            IMapper mapper,
            IWebHostEnvironment env)
        {
            _context = context;
            _mapper = mapper;
            _env = env;
        }

        public async Task<List<GedopracDocumentResourceResponseDTO>> GetAllAsync(GedopracCardType? cardType = null, GedopracDocumentCategory? category = null)
        {
            var query = _context.GedopracDocumentResources
                .AsNoTracking()
                .AsQueryable();

            if (cardType.HasValue)
                query = query.Where(d => d.CardType == cardType.Value);

            if (category.HasValue)
                query = query.Where(d => d.Category == category.Value);

            return await query
                .OrderByDescending(d => d.CreatedAt)
                .ProjectTo<GedopracDocumentResourceResponseDTO>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<GedopracDocumentResourceResponseDTO?> GetByIdAsync(int id)
        {
            var document = await _context.GedopracDocumentResources.FindAsync(id);
            return document == null ? null : _mapper.Map<GedopracDocumentResourceResponseDTO>(document);
        }

        public async Task<GedopracDocumentResourceResponseDTO> CreateAsync(GedopracDocumentResourceCreateDTO dto, IFormFile file)
        {
            var document = _mapper.Map<GedopracDocumentResource>(dto);

            // Determinar carpeta según CardType
            var uploadFolder = document.CardType == GedopracCardType.Companies 
                ? UPLOAD_FOLDER_COMPANIES 
                : UPLOAD_FOLDER_STUDENTS;
            
            document.FileUrl = await SaveFileAsync(file, uploadFolder);

            // Si es Companies, asegurar que Category sea None
            if (document.CardType == GedopracCardType.Companies)
                document.Category = GedopracDocumentCategory.None;

            _context.GedopracDocumentResources.Add(document);
            await _context.SaveChangesAsync();

            return _mapper.Map<GedopracDocumentResourceResponseDTO>(document);
        }

        public async Task<GedopracDocumentResourceResponseDTO?> UpdateAsync(int id, GedopracDocumentResourceUpdateDTO dto, IFormFile? file)
        {
            var document = await _context.GedopracDocumentResources.FindAsync(id);
            if (document == null)
                return null;

            var oldFilePath = document.FileUrl;

            _mapper.Map(dto, document);
            document.UpdatedAt = DateTime.UtcNow;
            
            if (document.CardType == GedopracCardType.Companies)
                document.Category = GedopracDocumentCategory.None;

            // Si hay un nuevo archivo, eliminar el viejo y guardar el nuevo
            if (file != null)
            {
                if (!string.IsNullOrEmpty(oldFilePath))
                    DeletePhysicalFile(oldFilePath);

                var uploadFolder = document.CardType == GedopracCardType.Companies 
                    ? UPLOAD_FOLDER_COMPANIES 
                    : UPLOAD_FOLDER_STUDENTS;

                document.FileUrl = await SaveFileAsync(file, uploadFolder);
            }

            await _context.SaveChangesAsync();
            return _mapper.Map<GedopracDocumentResourceResponseDTO>(document);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var document = await _context.GedopracDocumentResources.FindAsync(id);
            if (document == null)
                return false;

            // Eliminar archivo físico
            if (!string.IsNullOrEmpty(document.FileUrl))
                DeletePhysicalFile(document.FileUrl);

            _context.GedopracDocumentResources.Remove(document);
            await _context.SaveChangesAsync();
            return true;
        }

        #region Helper Methods

        private async Task<string> SaveFileAsync(IFormFile file, string uploadFolder)
        {
            var uploadsPath = Path.Combine(_env.WebRootPath, uploadFolder);
            if (!Directory.Exists(uploadsPath))
                Directory.CreateDirectory(uploadsPath);

            var fileName = $"{Guid.NewGuid()}_{file.FileName}";
            var filePath = Path.Combine(uploadsPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/{uploadFolder}/{fileName}";
        }

        private void DeletePhysicalFile(string relativePath)
        {
            try
            {
                var fullPath = Path.Combine(_env.WebRootPath, relativePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                if (File.Exists(fullPath))
                    File.Delete(fullPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar archivo: {ex.Message}");
            }
        }

        #endregion
    }
}

