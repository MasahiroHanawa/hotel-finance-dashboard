using HotelFinanceDashboard.Api.DTOs;
using HotelFinanceDashboard.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace HotelFinanceDashboard.Api.Controllers;

[ApiController]
[Route("api/hotels")]
public class HotelsController(IHotelService hotelService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<HotelDto>>> GetAll()
    {
        return Ok(await hotelService.GetAllAsync());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<HotelDto>> GetById(Guid id)
    {
        var hotel = await hotelService.GetByIdAsync(id);
        return hotel is null ? NotFound() : Ok(hotel);
    }
}
