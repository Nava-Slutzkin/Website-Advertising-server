using BLL.Services;
using DAL.data;
using Microsoft.AspNetCore.Mvc;

namespace Website_Advertising_server.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class UsersController : CrudControllerBase<User>
{
    private readonly IUserService _service;

    public UsersController(IUserService service) : base(service, user => user.Id)
    {
        _service = service;
    }

    [HttpGet("by-email")]
    public async Task<ActionResult<User>> GetByEmailAsync([FromQuery] string email)
    {
        var user = await _service.GetByEmailAsync(email);
        if (user is null)
            return NotFound();

        return Ok(PrepareResponse(user));
    }

    protected override User PrepareResponse(User user)
    {
        return new User
        {
            Id = user.Id,
            Email = user.Email,
            Name = user.Name,
            Address = user.Address,
            PhoneNumber = user.PhoneNumber,
            Role = user.Role
        };
    }
}
