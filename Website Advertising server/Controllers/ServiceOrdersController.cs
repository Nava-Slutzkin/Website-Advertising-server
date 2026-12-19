using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace Website_Advertising_server.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ServiceOrdersController : CrudControllerBase<ServiceOrderDTO, ServiceOrderDTO>
{
    private readonly IServiceOrderService _service;

    public ServiceOrdersController(IServiceOrderService service) : base(service, order => order.Id)
    {
        _service = service;
    }

    [HttpGet("by-user/{userId:int}")]
    public async Task<ActionResult<List<ServiceOrderDTO>>> GetByUserAsync(int userId)
    {
        return Ok(await _service.GetByUserAsync(userId));
    }

    [HttpGet("by-business/{businessId:int}")]
    public async Task<ActionResult<List<ServiceOrderDTO>>> GetByBusinessAsync(int businessId)
    {
        return Ok(await _service.GetByBusinessAsync(businessId));
    }

    [HttpGet("by-status")]
    public async Task<ActionResult<List<ServiceOrderDTO>>> GetByStatusAsync([FromQuery] string status)
    {
        return Ok(await _service.GetByStatusAsync(status));
    }
}
