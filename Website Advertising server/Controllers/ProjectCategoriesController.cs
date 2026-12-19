using BLL.Services;
using DTO;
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
    public async Task<ActionResult<List<ProjectCategoryDTO>>> GetAllAsync()
    {
        return Ok(await _service.GetAllAsync());
    }

    [HttpGet("{projectId:int}/{businessCategoryId:int}")]
    public async Task<ActionResult<ProjectCategoryDTO>> GetByIdAsync(int projectId, int businessCategoryId)
    {
        var projectCategoryDto = await _service.GetAsync(projectId, businessCategoryId);
        if (projectCategoryDto is null)
            return NotFound();

        return Ok(projectCategoryDto);
    }

    [HttpPost]
    public async Task<ActionResult<ProjectCategoryDTO>> PostAsync([FromBody] ProjectCategoryDTO projectCategoryDto)
    {
        var createdProjectCategory = await _service.AddAsync(projectCategoryDto);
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
