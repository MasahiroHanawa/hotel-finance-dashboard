using HotelFinanceDashboard.Api.DTOs;

namespace HotelFinanceDashboard.Api.Services;

public interface IHotelService
{
    Task<List<HotelDto>> GetAllAsync();
    Task<HotelDto?> GetByIdAsync(Guid id);
}
