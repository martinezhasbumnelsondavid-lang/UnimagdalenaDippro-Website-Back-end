using AutoMapper;
using AutoMapper.QueryableExtensions;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.DTOs.Shared.StepResources;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.Services.Interfaces.Shared.StepResources;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace dippro_website_backEnd.Services.Shared.StepResources
{
    public class StepResourceService : IStepResourceService
    {
        private readonly SliderDbContext _context;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _env;

        public StepResourceService(SliderDbContext context, IMapper mapper, IWebHostEnvironment env)
        {
            _context = context;
            _mapper = mapper;
            _env = env;
        }

        public async Task<List<StepResourceResponseDTO>> GetAllAsync(StepResourceType? resourceType = null, int? stepNumber = null)
        {
            var query = _context.StepResources
                .AsNoTracking()
                .Include(r => r.Detail)
                .AsQueryable();

            if (resourceType.HasValue)
                query = query.Where(r => r.ResourceType == resourceType.Value);

            if (stepNumber.HasValue)
                query = query.Where(r => r.StepNumber == stepNumber.Value);

            var resources = await query
                .OrderBy(r => r.StepNumber)
                .ThenBy(r => r.Id)
                .ToListAsync();

            return resources.Select(r => _mapper.Map<StepResourceResponseDTO>(r)).ToList();
        }

        public async Task<StepResourceResponseDTO?> GetByIdAsync(int id)
        {
            var resource = await _context.StepResources
                .AsNoTracking()
                .Include(r => r.Detail)
                .FirstOrDefaultAsync(r => r.Id == id);
            
            return resource == null ? null : _mapper.Map<StepResourceResponseDTO>(resource);
        }

        public async Task<StepResourceResponseDTO> CreateAsync(StepResourceCreateDTO dto, IFormFile file, StepResourceDetailCreateDTO? detailDto = null)
        {
            var resource = _mapper.Map<StepResource>(dto);

            resource.FileUrl = await SaveFileAsync(file, resource.ResourceType, null);

            _context.StepResources.Add(resource);
            await _context.SaveChangesAsync();

            // Crear Detail si es PracticasProfesionales y se proporcionó detailDto
            if (dto.ResourceType == StepResourceType.PracticasProfesionales && detailDto != null)
            {
                var detail = _mapper.Map<StepResourceDetail>(detailDto);
                detail.StepResourceId = resource.Id;
                _context.StepResourceDetails.Add(detail);
                await _context.SaveChangesAsync();
            }

            var resourceWithDetail = await _context.StepResources
                .Include(r => r.Detail)
                .FirstOrDefaultAsync(r => r.Id == resource.Id);

            return _mapper.Map<StepResourceResponseDTO>(resourceWithDetail!);
        }

        public async Task<StepResourceResponseDTO?> UpdateAsync(int id, StepResourceUpdateDTO dto, IFormFile? file, StepResourceDetailUpdateDTO? detailDto = null)
        {
            var resource = await _context.StepResources
                .Include(r => r.Detail)
                .FirstOrDefaultAsync(r => r.Id == id);
            
            if (resource == null)
                return null;
            
            var originalResourceType = resource.ResourceType;
            var oldFilePath = resource.FileUrl;

            _mapper.Map(dto, resource);

            if (file != null)
            {
                resource.FileUrl = await SaveFileAsync(file, originalResourceType, oldFilePath);
            }

            resource.UpdatedAt = DateTime.UtcNow;
            
            if (dto.ResourceType == StepResourceType.PracticasProfesionales && detailDto != null)
            {
                if (resource.Detail == null)
                {
                    var detail = _mapper.Map<StepResourceDetail>(detailDto);
                    detail.StepResourceId = resource.Id;
                    _context.StepResourceDetails.Add(detail);
                    resource.Detail = detail;
                }
                else
                {
                    _mapper.Map(detailDto, resource.Detail);
                }
            }
            else if (resource.Detail != null && dto.ResourceType != StepResourceType.PracticasProfesionales)
            {
                // Si cambió el ResourceType y ya no es PracticasProfesionales, eliminar Detail
                _context.StepResourceDetails.Remove(resource.Detail);
                resource.Detail = null;
            }

            await _context.SaveChangesAsync();
            return _mapper.Map<StepResourceResponseDTO>(resource);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var resource = await _context.StepResources
                .Include(r => r.Detail)
                .FirstOrDefaultAsync(r => r.Id == id);
            
            if (resource == null)
                return false;

            if (!string.IsNullOrEmpty(resource.FileUrl))
            {
                DeleteFile(resource.FileUrl);
            }
            
            if (resource.Detail != null)
            {
                _context.StepResourceDetails.Remove(resource.Detail);
            }

            _context.StepResources.Remove(resource);
            await _context.SaveChangesAsync();
            return true;
        }

        #region Helper Methods

        private async Task<string> SaveFileAsync(IFormFile file, StepResourceType resourceType, string? existingPath)
        {
            if (!string.IsNullOrEmpty(existingPath))
            {
                DeleteFile(existingPath);
            }

            var uploadsFolder = GetUploadsFolder(resourceType);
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

            return $"{GetRelativeUploadsFolder(resourceType)}/{uniqueFileName}";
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

        private string GetUploadsFolder(StepResourceType resourceType)
        {
            var folderName = GetResourceTypeFolderName(resourceType);
            return Path.Combine(_env.WebRootPath, "uploads", folderName);
        }

        private string GetRelativeUploadsFolder(StepResourceType resourceType)
        {
            var folderName = GetResourceTypeFolderName(resourceType);
            return $"/uploads/{folderName}";
        }

        private string GetResourceTypeFolderName(StepResourceType resourceType)
        {
            return resourceType switch
            {
                StepResourceType.PrePracticas => "pre-processRes",
                StepResourceType.Companies => "step-resources",
                StepResourceType.PracticasProfesionales => "practicasSteps",
                _ => "step-resources"
            };
        }

        #endregion
    }
}

