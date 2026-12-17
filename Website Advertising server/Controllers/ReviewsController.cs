using BLL.Services;
using DAL.data;
using Microsoft.AspNetCore.Mvc;

namespace Website_Advertising_server.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ReviewsController : CrudControllerBase<Review>
{
    private readonly IReviewService _service;

    public ReviewsController(IReviewService service) : base(service, review => review.Id)
    {
        _service = service;
    }

    [HttpGet("by-business/{businessId:int}")]
    public async Task<ActionResult<List<Review>>> GetByBusinessAsync(int businessId)
    {
        return Ok(await _service.GetByBusinessAsync(businessId));
    }

    [HttpGet("by-user/{userId:int}")]
    public async Task<ActionResult<List<Review>>> GetByUserAsync(int userId)
    {
        return Ok(await _service.GetByUserAsync(userId));
    }
}
