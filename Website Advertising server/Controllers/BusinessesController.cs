using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace Website_Advertising_server.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class BusinessesController : CrudControllerBase<BusinessDTO, BusinessDTO>
{
    private readonly IBusinessService _service;

    public BusinessesController(IBusinessService service) : base(service, business => business.Id)
    {
        _service = service;
    }

    [HttpGet("by-category/{categoryId:int}")]
    public async Task<ActionResult<List<BusinessDTO>>> GetByCategoryAsync(int categoryId)
    {
        return Ok(await _service.GetByCategoryAsync(categoryId));
    }

    [HttpGet("by-city")]
    public async Task<ActionResult<List<BusinessDTO>>> GetByCityAsync([FromQuery] string city)
    {
        return Ok(await _service.GetByCityAsync(city));
    }
}
