using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace Website_Advertising_server.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class LocationsController : CrudControllerBase<LocationDTO, LocationDTO>
{
    private readonly ILocationService _service;

    public LocationsController(ILocationService service) : base(service, location => location.Id)
    {
        _service = service;
    }

    [HttpGet("by-city")]
    public async Task<ActionResult<List<LocationDTO>>> GetByCityAsync([FromQuery] string city)
    {
        return Ok(await _service.GetByCityAsync(city));
    }
}
