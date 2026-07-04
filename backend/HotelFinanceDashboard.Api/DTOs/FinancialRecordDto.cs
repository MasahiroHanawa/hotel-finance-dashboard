namespace HotelFinanceDashboard.Api.DTOs;

public record FinancialRecordDto(
    Guid Id,
    Guid HotelId,
    DateOnly Month,
    decimal BudgetRevenue,
    decimal ActualRevenue,
    decimal OccupancyRate,
    decimal Adr,
    decimal RevPar,
    decimal Variance,
    decimal VariancePercentage,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
