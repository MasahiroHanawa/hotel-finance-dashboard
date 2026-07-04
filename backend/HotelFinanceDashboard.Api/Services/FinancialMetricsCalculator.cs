namespace HotelFinanceDashboard.Api.Services;

public static class FinancialMetricsCalculator
{
    public static (decimal Variance, decimal VariancePercentage) CalculateVariance(decimal budgetRevenue, decimal actualRevenue)
    {
        var variance = actualRevenue - budgetRevenue;
        var variancePercentage = budgetRevenue == 0 ? 0 : variance / budgetRevenue * 100;
        return (variance, variancePercentage);
    }
}
