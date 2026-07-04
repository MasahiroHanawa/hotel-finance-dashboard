using HotelFinanceDashboard.Api.DTOs;

namespace HotelFinanceDashboard.Api.Services;

public interface IFinancialRecordService
{
    Task<List<FinancialRecordDto>> GetByHotelIdAsync(Guid hotelId);
    Task<FinancialRecordDto> CreateAsync(Guid hotelId, FinancialRecordRequest request);
    Task<FinancialRecordDto?> UpdateAsync(Guid id, FinancialRecordRequest request);
    Task<bool> DeleteAsync(Guid id);
}
