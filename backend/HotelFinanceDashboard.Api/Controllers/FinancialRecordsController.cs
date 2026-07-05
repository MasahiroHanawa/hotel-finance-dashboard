using HotelFinanceDashboard.Api.DTOs;
using HotelFinanceDashboard.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace HotelFinanceDashboard.Api.Controllers;

[ApiController]
public class FinancialRecordsController(IFinancialRecordService financialRecordService, IHotelService hotelService) : ControllerBase
{
    [HttpGet("api/hotels/{hotelId:guid}/financial-records")]
    public async Task<ActionResult<List<FinancialRecordDto>>> GetByHotel(Guid hotelId)
    {
        if (await hotelService.GetByIdAsync(hotelId) is null)
        {
            return NotFound();
        }

        return Ok(await financialRecordService.GetByHotelIdAsync(hotelId));
    }

    [HttpPost("api/hotels/{hotelId:guid}/financial-records")]
    public async Task<ActionResult<FinancialRecordDto>> Create(Guid hotelId, FinancialRecordRequest request)
    {
        if (await hotelService.GetByIdAsync(hotelId) is null)
        {
            return NotFound();
        }

        var created = await financialRecordService.CreateAsync(hotelId, request);
        return CreatedAtAction(nameof(GetByHotel), new { hotelId }, created);
    }

    [HttpPut("api/financial-records/{id:guid}")]
    public async Task<ActionResult<FinancialRecordDto>> Update(Guid id, FinancialRecordRequest request)
    {
        var updated = await financialRecordService.UpdateAsync(id, request);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("api/financial-records/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await financialRecordService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}
