using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace Website_Advertising_server.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class BusinessesController : CrudControllerBase<BusinessDTO, BusinessCreateDTO>
{
    private readonly IBusinessService _service;

    public BusinessesController(IBusinessService service) : base(service, business => business.Id)
    {
        _service = service;
    }

    [HttpPost]
    public override async Task<ActionResult<BusinessDTO>> PostAsync([FromForm] BusinessCreateDTO dto)
    {
        try
        {
            var createdDto = await _service.AddAsync(dto);
            return CreatedAtAction(
                nameof(GetByIdAsync),
                new { id = createdDto.Id },
                createdDto);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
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
