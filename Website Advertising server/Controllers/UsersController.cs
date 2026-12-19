using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace Website_Advertising_server.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class UsersController : CrudControllerBase<UserDTO, UserWriteDTO>
{
    private readonly IUserService _service;

    public UsersController(IUserService service) : base(service, user => user.Id)
    {
        _service = service;
    }

    [HttpGet("by-email")]
    public async Task<ActionResult<UserDTO>> GetByEmailAsync([FromQuery] string email)
    {
        var user = await _service.GetByEmailAsync(email);
        if (user is null)
            return NotFound();

        return Ok(user);
    }
}
