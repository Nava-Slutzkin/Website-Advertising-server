using BLL.Services;
using DAL.data;
using Microsoft.AspNetCore.Mvc;

namespace Website_Advertising_server.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class BusinessCategoriesController : CrudControllerBase<BusinessCategory>
{
    private readonly IBusinessCategoryService _service;

    public BusinessCategoriesController(IBusinessCategoryService service)
        : base(service, category => category.Id)
    {
        _service = service;
    }

    [HttpGet("by-name")]
    public async Task<ActionResult<BusinessCategory>> GetByNameAsync([FromQuery] string name)
    {
        var category = await _service.GetByNameAsync(name);
        if (category is null)
            return NotFound();

        return Ok(category);
    }
}
