using BLL.Services;
using DAL.data;
using Microsoft.AspNetCore.Mvc;

namespace Website_Advertising_server.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ProjectCategoriesController : ControllerBase
{
    private readonly IProjectCategoryService _service;

    public ProjectCategoriesController(IProjectCategoryService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<ProjectCategory>>> GetAllAsync()
    {
        return Ok(await _service.GetAllAsync());
    }

    [HttpGet("{projectId:int}/{businessCategoryId:int}")]
    public async Task<ActionResult<ProjectCategory>> GetByIdAsync(int projectId, int businessCategoryId)
    {
        var projectCategory = await _service.GetAsync(projectId, businessCategoryId);
        if (projectCategory is null)
            return NotFound();

        return Ok(projectCategory);
    }

    [HttpPost]
    public async Task<ActionResult<ProjectCategory>> PostAsync([FromBody] ProjectCategory projectCategory)
    {
        var createdProjectCategory = await _service.AddAsync(projectCategory);
        return CreatedAtAction(
            nameof(GetByIdAsync),
            new
            {
                projectId = createdProjectCategory.ProjectId,
                businessCategoryId = createdProjectCategory.BusinessCategoryId
            },
            createdProjectCategory);
    }
}
