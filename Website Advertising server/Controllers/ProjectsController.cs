using BLL.Services;
using DAL.data;
using Microsoft.AspNetCore.Mvc;

namespace Website_Advertising_server.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ProjectsController : CrudControllerBase<Project>
{
    private readonly IProjectService _service;

    public ProjectsController(IProjectService service) : base(service, project => project.Id)
    {
        _service = service;
    }

    [HttpGet("by-category/{businessCategoryId:int}")]
    public async Task<ActionResult<List<Project>>> GetByCategoryAsync(int businessCategoryId)
    {
        return Ok(await _service.GetByCategoryAsync(businessCategoryId));
    }
}
