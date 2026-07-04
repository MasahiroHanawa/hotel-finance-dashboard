using System.ComponentModel.DataAnnotations;

namespace HotelFinanceDashboard.Api.DTOs;

public record FinancialRecordRequest(
    [Required] DateOnly Month,
    [Range(0, double.MaxValue)] decimal BudgetRevenue,
    [Range(0, double.MaxValue)] decimal ActualRevenue,
    [Range(0, 100)] decimal OccupancyRate,
    [Range(0, double.MaxValue)] decimal Adr,
    [Range(0, double.MaxValue)] decimal RevPar
);
