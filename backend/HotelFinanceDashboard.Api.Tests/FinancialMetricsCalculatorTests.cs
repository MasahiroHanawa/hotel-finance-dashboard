using HotelFinanceDashboard.Api.Services;
using Xunit;

namespace HotelFinanceDashboard.Api.Tests;

public class FinancialMetricsCalculatorTests
{
    [Fact]
    public void CalculateVariance_ActualAboveBudget_ReturnsPositiveVariance()
    {
        var (variance, variancePercentage) = FinancialMetricsCalculator.CalculateVariance(budgetRevenue: 100_000m, actualRevenue: 110_000m);

        Assert.Equal(10_000m, variance);
        Assert.Equal(10m, variancePercentage);
    }

    [Fact]
    public void CalculateVariance_ActualBelowBudget_ReturnsNegativeVariance()
    {
        var (variance, variancePercentage) = FinancialMetricsCalculator.CalculateVariance(budgetRevenue: 100_000m, actualRevenue: 92_000m);

        Assert.Equal(-8_000m, variance);
        Assert.Equal(-8m, variancePercentage);
    }

    [Fact]
    public void CalculateVariance_ActualEqualsBudget_ReturnsZero()
    {
        var (variance, variancePercentage) = FinancialMetricsCalculator.CalculateVariance(budgetRevenue: 50_000m, actualRevenue: 50_000m);

        Assert.Equal(0m, variance);
        Assert.Equal(0m, variancePercentage);
    }

    [Fact]
    public void CalculateVariance_ZeroBudget_ReturnsZeroPercentageWithoutDivideByZero()
    {
        var (variance, variancePercentage) = FinancialMetricsCalculator.CalculateVariance(budgetRevenue: 0m, actualRevenue: 5_000m);

        Assert.Equal(5_000m, variance);
        Assert.Equal(0m, variancePercentage);
    }
}
