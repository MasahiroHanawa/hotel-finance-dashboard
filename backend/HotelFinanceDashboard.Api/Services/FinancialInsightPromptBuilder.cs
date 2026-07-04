using System.Globalization;
using HotelFinanceDashboard.Api.DTOs;

namespace HotelFinanceDashboard.Api.Services;

public static class FinancialInsightPromptBuilder
{
    public const string SystemPrompt =
        "You are a hotel financial analyst. Given monthly performance metrics, " +
        "respond with a short business-oriented summary and 2-3 concrete recommendations. " +
        "Respond as JSON: {\"summary\": string, \"recommendations\": string[]}.";

    public static string BuildUserPrompt(FinancialInsightRequest request)
    {
        var (variance, variancePercentage) = FinancialMetricsCalculator.CalculateVariance(
            request.BudgetRevenue, request.ActualRevenue);

        return FormattableString.Invariant($"""
            Budget Revenue: {request.BudgetRevenue:F2}
            Actual Revenue: {request.ActualRevenue:F2}
            Variance: {variance:F2} ({variancePercentage:F1}%)
            Occupancy Rate: {request.OccupancyRate:F1}%
            ADR: {request.Adr:F2}
            RevPAR: {request.RevPar:F2}
            """);
    }
}
