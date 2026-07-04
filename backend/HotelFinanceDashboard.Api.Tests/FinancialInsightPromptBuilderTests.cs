using HotelFinanceDashboard.Api.DTOs;
using HotelFinanceDashboard.Api.Services;
using Xunit;

namespace HotelFinanceDashboard.Api.Tests;

public class FinancialInsightPromptBuilderTests
{
    [Fact]
    public void BuildUserPrompt_IncludesAllMetricsAndComputedVariance()
    {
        var request = new FinancialInsightRequest(
            BudgetRevenue: 100_000m,
            ActualRevenue: 92_000m,
            OccupancyRate: 68.5m,
            Adr: 145.25m,
            RevPar: 99.50m);

        var prompt = FinancialInsightPromptBuilder.BuildUserPrompt(request);

        Assert.Contains("100000.00", prompt);
        Assert.Contains("92000.00", prompt);
        Assert.Contains("-8000.00", prompt);
        Assert.Contains("-8.0%", prompt);
        Assert.Contains("68.5%", prompt);
        Assert.Contains("145.25", prompt);
        Assert.Contains("99.50", prompt);
    }

    [Fact]
    public void SystemPrompt_RequestsJsonWithSummaryAndRecommendations()
    {
        Assert.Contains("summary", FinancialInsightPromptBuilder.SystemPrompt);
        Assert.Contains("recommendations", FinancialInsightPromptBuilder.SystemPrompt);
    }
}
