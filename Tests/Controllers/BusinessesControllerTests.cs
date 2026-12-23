using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Website_Advertising_server.Controllers;

namespace Tests.Controllers;

public class BusinessesControllerTests
{
    private readonly Mock<IBusinessService> _serviceMock = new();
    private readonly BusinessesController _controller;

    public BusinessesControllerTests()
    {
        _controller = new BusinessesController(_serviceMock.Object);
    }

    [Fact]
    public async Task PostAsync_ReturnsCreatedBusiness()
    {
        using var imageStream = new MemoryStream(new byte[] { 1 });
        var input = new BusinessCreateDTO
        {
            ImageFile = new FormFile(imageStream, 0, imageStream.Length, "ImageFile", "business.png")
        };
        var createdBusiness = new BusinessDTO { Id = 42 };
        _serviceMock.Setup(service => service.AddAsync(input)).ReturnsAsync(createdBusiness);

        var result = await _controller.PostAsync(input);

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(_controller.GetByIdAsync), created.ActionName);
        Assert.Equal(42, created.RouteValues!["id"]);
        Assert.Same(createdBusiness, created.Value);
    }

    [Fact]
    public async Task PostAsync_ReturnsBadRequestWhenImageIsInvalid()
    {
        using var imageStream = new MemoryStream(new byte[] { 1 });
        var input = new BusinessCreateDTO
        {
            ImageFile = new FormFile(imageStream, 0, imageStream.Length, "ImageFile", "business.png")
        };
        _serviceMock
            .Setup(service => service.AddAsync(input))
            .ThrowsAsync(new ArgumentException("The uploaded file is not a valid supported image."));

        var result = await _controller.PostAsync(input);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("The uploaded file is not a valid supported image.", badRequest.Value);
    }
}
