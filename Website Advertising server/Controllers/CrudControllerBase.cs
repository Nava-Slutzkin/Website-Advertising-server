using BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace Website_Advertising_server.Controllers;

public abstract class CrudControllerBase<TEntity> : ControllerBase where TEntity : class
{
    private readonly IService<TEntity> _service;
    private readonly Func<TEntity, int> _idSelector;

    protected CrudControllerBase(IService<TEntity> service, Func<TEntity, int> idSelector)
    {
        _service = service;
        _idSelector = idSelector;
    }

    [HttpGet]
    public virtual async Task<ActionResult<List<TEntity>>> GetAllAsync()
    {
        var entities = await _service.GetAllAsync();
        return Ok(entities.Select(PrepareResponse).ToList());
    }

    [HttpGet("{id:int}")]
    public virtual async Task<ActionResult<TEntity>> GetByIdAsync(int id)
    {
        var entity = await _service.GetByIdAsync(id);
        if (entity is null)
            return NotFound();

        return Ok(PrepareResponse(entity));
    }

    [HttpPost]
    public virtual async Task<ActionResult<TEntity>> PostAsync([FromBody] TEntity entity)
    {
        var createdEntity = await _service.AddAsync(entity);
        return CreatedAtAction(
            nameof(GetByIdAsync),
            new { id = _idSelector(createdEntity) },
            PrepareResponse(createdEntity));
    }

    protected virtual TEntity PrepareResponse(TEntity entity) => entity;
}
