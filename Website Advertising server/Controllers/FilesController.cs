using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace Website_Advertising_server.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class FilesController : CrudControllerBase<FileDTO, FileDTO>
{
    private readonly IFilesService _service;

    public FilesController(IFilesService service) : base(service, file => file.Id)
    {
        _service = service;
    }

    [HttpGet("by-business/{businessId:int}")]
    public async Task<ActionResult<List<FileDTO>>> GetByBusinessAsync(int businessId)
    {
        return Ok(await _service.GetByBusinessAsync(businessId));
    }
}
