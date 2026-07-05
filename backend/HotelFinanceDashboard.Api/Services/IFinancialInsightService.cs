using HotelFinanceDashboard.Api.DTOs;

namespace HotelFinanceDashboard.Api.Services;

public interface IFinancialInsightService
{
    Task<FinancialInsightResponse> GenerateAsync(FinancialInsightRequest request);
}
