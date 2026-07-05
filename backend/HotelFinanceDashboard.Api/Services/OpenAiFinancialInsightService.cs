using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using HotelFinanceDashboard.Api.DTOs;

namespace HotelFinanceDashboard.Api.Services;

public class OpenAiFinancialInsightService(
    HttpClient httpClient,
    IConfiguration configuration,
    ILogger<OpenAiFinancialInsightService> logger) : IFinancialInsightService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<FinancialInsightResponse> GenerateAsync(FinancialInsightRequest request)
    {
        var apiKey = configuration["OpenAI:ApiKey"];
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            logger.LogWarning("OpenAI API key is not configured; returning fallback insight.");
            return FallbackFinancialInsightGenerator.Generate(request);
        }

        try
        {
            return await CallOpenAiAsync(request, apiKey);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            logger.LogWarning(ex, "OpenAI request failed; returning fallback insight.");
            return FallbackFinancialInsightGenerator.Generate(request);
        }
    }

    private async Task<FinancialInsightResponse> CallOpenAiAsync(FinancialInsightRequest request, string apiKey)
    {
        var model = configuration["OpenAI:Model"] ?? "gpt-4o-mini";

        var payload = new
        {
            model,
            messages = new object[]
            {
                new { role = "system", content = FinancialInsightPromptBuilder.SystemPrompt },
                new { role = "user", content = FinancialInsightPromptBuilder.BuildUserPrompt(request) }
            },
            response_format = new { type = "json_object" }
        };

        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, "chat/completions")
        {
            Content = JsonContent.Create(payload)
        };
        httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

        using var response = await httpClient.SendAsync(httpRequest);
        response.EnsureSuccessStatusCode();

        var completion = await response.Content.ReadFromJsonAsync<OpenAiChatCompletion>(JsonOptions);
        var content = completion?.Choices?.FirstOrDefault()?.Message?.Content
            ?? throw new JsonException("OpenAI response did not include message content.");

        var insight = JsonSerializer.Deserialize<OpenAiInsightPayload>(content, JsonOptions)
            ?? throw new JsonException("OpenAI response content was not valid insight JSON.");

        return new FinancialInsightResponse(insight.Summary, insight.Recommendations);
    }

    private record OpenAiChatCompletion(List<OpenAiChoice>? Choices);

    private record OpenAiChoice(OpenAiMessage? Message);

    private record OpenAiMessage(string? Content);

    private record OpenAiInsightPayload(string Summary, List<string> Recommendations);
}
