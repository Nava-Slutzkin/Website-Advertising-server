using BLL.Services;
using DAL.data;
using Microsoft.AspNetCore.Mvc;

namespace Website_Advertising_server.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class BusinessesController : CrudControllerBase<Business>
{
    private readonly IBusinessService _service;

    public BusinessesController(IBusinessService service) : base(service, business => business.Id)
    {
        _service = service;
    }

    [HttpGet("by-category/{categoryId:int}")]
    public async Task<ActionResult<List<Business>>> GetByCategoryAsync(int categoryId)
    {
        return Ok(await _service.GetByCategoryAsync(categoryId));
    }

    [HttpGet("by-city")]
    public async Task<ActionResult<List<Business>>> GetByCityAsync([FromQuery] string city)
    {
        return Ok(await _service.GetByCityAsync(city));
    }
}
