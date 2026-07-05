using HotelFinanceDashboard.Api.DTOs;

namespace HotelFinanceDashboard.Api.Services;

public static class FallbackFinancialInsightGenerator
{
    public static FinancialInsightResponse Generate(FinancialInsightRequest request)
    {
        var (variance, variancePercentage) = FinancialMetricsCalculator.CalculateVariance(
            request.BudgetRevenue, request.ActualRevenue);

        if (variance >= 0)
        {
            return new FinancialInsightResponse(
                FormattableString.Invariant($"Actual revenue is {variancePercentage:F1}% above budget, with {request.OccupancyRate:F1}% occupancy."),
                [
                    "Maintain the current pricing strategy while monitoring occupancy trends.",
                    "Reinvest the surplus into demand generation ahead of lower-occupancy periods."
                ]);
        }

        return new FinancialInsightResponse(
            FormattableString.Invariant($"Actual revenue is {Math.Abs(variancePercentage):F1}% below budget despite {request.OccupancyRate:F1}% occupancy."),
            [
                "Review pricing strategy and market positioning against budget assumptions.",
                "Assess ADR and RevPAR trends to identify where revenue is underperforming."
            ]);
    }
}
