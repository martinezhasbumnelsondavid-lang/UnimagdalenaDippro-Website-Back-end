using AutoMapper;
using Microsoft.EntityFrameworkCore;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.DTOs;
using dippro_website_backEnd.Models;

public class StudentTestimonyGalleryImageService : IStudentTestimonyGalleryImageService
{
    private readonly SliderDbContext _context;
    private readonly IMapper _mapper;

    public StudentTestimonyGalleryImageService(SliderDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<StudentTestimonyGalleryImageDTO>> GetAllByTestimonyIdAsync(int testimonyId)
    {
        var images = await _context.StudentTestimonyGalleryImages
            .Where(img => img.StudentTestimonyId == testimonyId)
            .OrderBy(img => img.Order)
            .ToListAsync();

        return _mapper.Map<List<StudentTestimonyGalleryImageDTO>>(images);
    }

    public async Task<StudentTestimonyGalleryImageDTO?> GetByIdAsync(int id)
    {
        var image = await _context.StudentTestimonyGalleryImages.FindAsync(id);

        if (image == null)
            return null;

        return _mapper.Map<StudentTestimonyGalleryImageDTO>(image);
    }

    public async Task<StudentTestimonyGalleryImageDTO> CreateAsync(int testimonyId, string imageUrl, int order = 0)
    {
        var testimony = await _context.StudentTestimonies.FindAsync(testimonyId);
        if (testimony == null)
            throw new Exception("El testimonio no existe.");

        var image = new StudentTestimonyGalleryImage
        {
            StudentTestimonyId = testimonyId,
            ImageUrl = imageUrl,
            Order = order
        };

        _context.StudentTestimonyGalleryImages.Add(image);
        await _context.SaveChangesAsync();

        return _mapper.Map<StudentTestimonyGalleryImageDTO>(image);
    }

    public async Task<StudentTestimonyGalleryImageDTO> UpdateAsync(int id, string? imageUrl = null, int? order = null)
    {
        var image = await _context.StudentTestimonyGalleryImages.FindAsync(id);

        if (image == null)
            throw new Exception("Imagen de galería no encontrada.");

        if (imageUrl != null)
            image.ImageUrl = imageUrl;

        if (order.HasValue)
            image.Order = order.Value;

        await _context.SaveChangesAsync();

        return _mapper.Map<StudentTestimonyGalleryImageDTO>(image);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var image = await _context.StudentTestimonyGalleryImages.FindAsync(id);

        if (image == null)
            return false;

        _context.StudentTestimonyGalleryImages.Remove(image);
        await _context.SaveChangesAsync();

        return true;
    }
}

