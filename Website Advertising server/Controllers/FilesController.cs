using BLL.Services;
using DAL.data;
using Microsoft.AspNetCore.Mvc;

namespace Website_Advertising_server.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class FilesController : CrudControllerBase<Files>
{
    private readonly IFilesService _service;

    public FilesController(IFilesService service) : base(service, file => file.Id)
    {
        _service = service;
    }

    [HttpGet("by-business/{businessId:int}")]
    public async Task<ActionResult<List<Files>>> GetByBusinessAsync(int businessId)
    {
        return Ok(await _service.GetByBusinessAsync(businessId));
    }
}
