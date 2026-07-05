using HotelFinanceDashboard.Api.Data;
using HotelFinanceDashboard.Api.DTOs;
using Microsoft.EntityFrameworkCore;

namespace HotelFinanceDashboard.Api.Services;

public class HotelService(AppDbContext context) : IHotelService
{
    public async Task<List<HotelDto>> GetAllAsync()
    {
        return await context.Hotels
            .OrderBy(h => h.Name)
            .Select(h => new HotelDto(h.Id, h.Name, h.City, h.Country))
            .ToListAsync();
    }

    public async Task<HotelDto?> GetByIdAsync(Guid id)
    {
        return await context.Hotels
            .Where(h => h.Id == id)
            .Select(h => new HotelDto(h.Id, h.Name, h.City, h.Country))
            .FirstOrDefaultAsync();
    }
}
