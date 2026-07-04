using HotelFinanceDashboard.Api.DTOs;
using HotelFinanceDashboard.Api.Services;
using Xunit;

namespace HotelFinanceDashboard.Api.Tests;

public class FallbackFinancialInsightGeneratorTests
{
    [Fact]
    public void Generate_ActualBelowBudget_ReturnsUnderperformanceInsight()
    {
        var request = new FinancialInsightRequest(
            BudgetRevenue: 100_000m,
            ActualRevenue: 92_000m,
            OccupancyRate: 68.5m,
            Adr: 145.25m,
            RevPar: 99.50m);

        var result = FallbackFinancialInsightGenerator.Generate(request);

        Assert.Contains("below budget", result.Summary);
        Assert.NotEmpty(result.Recommendations);
    }

    [Fact]
    public void Generate_ActualAboveBudget_ReturnsOutperformanceInsight()
    {
        var request = new FinancialInsightRequest(
            BudgetRevenue: 100_000m,
            ActualRevenue: 110_000m,
            OccupancyRate: 80m,
            Adr: 160m,
            RevPar: 128m);

        var result = FallbackFinancialInsightGenerator.Generate(request);

        Assert.Contains("above budget", result.Summary);
        Assert.NotEmpty(result.Recommendations);
    }
}
