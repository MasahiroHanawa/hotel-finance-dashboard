using HotelFinanceDashboard.Api.DTOs;
using HotelFinanceDashboard.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace HotelFinanceDashboard.Api.Controllers;

[ApiController]
[Route("api/ai")]
public class AiController(IFinancialInsightService financialInsightService) : ControllerBase
{
    [HttpPost("financial-insights")]
    public async Task<ActionResult<FinancialInsightResponse>> GetFinancialInsights(FinancialInsightRequest request)
    {
        return Ok(await financialInsightService.GenerateAsync(request));
    }
}
