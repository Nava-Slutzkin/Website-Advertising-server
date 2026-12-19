using BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace Website_Advertising_server.Controllers;

public abstract class CrudControllerBase<TDto, TWriteDto> : ControllerBase
    where TDto : class
    where TWriteDto : class
{
    private readonly IService<TDto, TWriteDto> _service;
    private readonly Func<TDto, int> _idSelector;

    protected CrudControllerBase(IService<TDto, TWriteDto> service, Func<TDto, int> idSelector)
    {
        _service = service;
        _idSelector = idSelector;
    }

    [HttpGet]
    public virtual async Task<ActionResult<List<TDto>>> GetAllAsync()
    {
        return Ok(await _service.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public virtual async Task<ActionResult<TDto>> GetByIdAsync(int id)
    {
        var dto = await _service.GetByIdAsync(id);
        if (dto is null)
            return NotFound();

        return Ok(dto);
    }

    [HttpPost]
    public virtual async Task<ActionResult<TDto>> PostAsync([FromBody] TWriteDto dto)
    {
        var createdDto = await _service.AddAsync(dto);
        return CreatedAtAction(
            nameof(GetByIdAsync),
            new { id = _idSelector(createdDto) },
            createdDto);
    }
}
