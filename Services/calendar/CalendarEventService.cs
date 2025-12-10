using AutoMapper;
using Microsoft.EntityFrameworkCore;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.DTOs;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.Services.Interfaces;

namespace dippro_website_backEnd.Services
{
    public class CalendarEventService : ICalendarEventService
    {
        private readonly SliderDbContext _context;
        private readonly IMapper _mapper;

        public CalendarEventService(SliderDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<CalendarEventResponseDTO>> GetByTypeAsync(CalendarType type)
        {
            var events = await _context.CalendarEvents
                .AsNoTracking()
                .Where(e => e.Type == type)
                .OrderBy(e => e.Month)
                .ThenBy(e => e.Day)
                .ToListAsync();

            return _mapper.Map<List<CalendarEventResponseDTO>>(events);
        }

        public async Task<CalendarEventResponseDTO?> GetByIdAsync(int id)
        {
            var calendarEvent = await _context.CalendarEvents.FindAsync(id);
            
            if (calendarEvent == null)
                return null;

            return _mapper.Map<CalendarEventResponseDTO>(calendarEvent);
        }

        public async Task<CalendarEventResponseDTO> CreateAsync(CalendarEventCreateDTO dto)
        {
            var calendarEvent = _mapper.Map<CalendarEvent>(dto);
            
            _context.CalendarEvents.Add(calendarEvent);
            await _context.SaveChangesAsync();

            return _mapper.Map<CalendarEventResponseDTO>(calendarEvent);
        }

        public async Task<CalendarEventResponseDTO> UpdateAsync(int id, CalendarEventUpdateDTO dto)
        {
            var existing = await _context.CalendarEvents.FindAsync(id);
            
            if (existing == null)
                throw new KeyNotFoundException($"CalendarEvent with ID {id} not found.");

            _mapper.Map(dto, existing);
            existing.UpdatedAt = DateTime.UtcNow;
            
            await _context.SaveChangesAsync();

            return _mapper.Map<CalendarEventResponseDTO>(existing);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var calendarEvent = await _context.CalendarEvents.FindAsync(id);
            
            if (calendarEvent == null)
                return false;

            _context.CalendarEvents.Remove(calendarEvent);
            await _context.SaveChangesAsync();
            
            return true;
        }
    }
}

