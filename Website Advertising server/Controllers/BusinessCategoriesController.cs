using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace Website_Advertising_server.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class BusinessCategoriesController : CrudControllerBase<BusinessCategoryDTO, BusinessCategoryDTO>
{
    private readonly IBusinessCategoryService _service;

    public BusinessCategoriesController(IBusinessCategoryService service)
        : base(service, category => category.Id)
    {
        _service = service;
    }

    [HttpGet("by-name")]
    public async Task<ActionResult<BusinessCategoryDTO>> GetByNameAsync([FromQuery] string name)
    {
        var category = await _service.GetByNameAsync(name);
        if (category is null)
            return NotFound();

        return Ok(category);
    }
}
