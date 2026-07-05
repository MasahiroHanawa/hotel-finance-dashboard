namespace HotelFinanceDashboard.Api.DTOs;

public record FinancialInsightResponse(
    string Summary,
    List<string> Recommendations
);
