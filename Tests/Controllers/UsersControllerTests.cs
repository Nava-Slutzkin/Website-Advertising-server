using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Website_Advertising_server.Controllers;

namespace Tests.Controllers
{
    public class UsersControllerTests
    {
        private readonly Mock<IUserService> _serviceMock = new();
        private readonly UsersController _controller;

        public UsersControllerTests()
        {
            _controller = new UsersController(_serviceMock.Object);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsOkWithList()
        {
            _serviceMock.Setup(s => s.GetAllAsync())
                .ReturnsAsync(new List<UserDTO> { new() { Id = 1 }, new() { Id = 2 } });

            var result = await _controller.GetAllAsync();

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var list = Assert.IsType<List<UserDTO>>(ok.Value);
            Assert.Equal(2, list.Count);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsOk_WhenUserExists()
        {
            _serviceMock.Setup(s => s.GetByIdAsync(1)).ReturnsAsync(new UserDTO { Id = 1, Name = "Dana" });

            var result = await _controller.GetByIdAsync(1);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var dto = Assert.IsType<UserDTO>(ok.Value);
            Assert.Equal("Dana", dto.Name);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsNotFound_WhenUserDoesNotExist()
        {
            _serviceMock.Setup(s => s.GetByIdAsync(99)).ReturnsAsync((UserDTO?)null);

            var result = await _controller.GetByIdAsync(99);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task PostAsync_ReturnsCreated_WithNewUserId()
        {
            var input = new UserWriteDTO { Email = "new@mail.com" };
            _serviceMock.Setup(s => s.AddAsync(input))
                .ReturnsAsync(new UserDTO { Id = 7, Email = "new@mail.com" });

            var result = await _controller.PostAsync(input);

            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(7, (int)created.RouteValues!["id"]!);
        }

        [Fact]
        public async Task GetByEmailAsync_ReturnsNotFound_WhenEmailDoesNotExist()
        {
            _serviceMock.Setup(s => s.GetByEmailAsync("x@mail.com")).ReturnsAsync((UserDTO?)null);

            var result = await _controller.GetByEmailAsync("x@mail.com");

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task GetByEmailAsync_ReturnsOk_WhenEmailExists()
        {
            _serviceMock.Setup(s => s.GetByEmailAsync("dana@mail.com"))
                .ReturnsAsync(new UserDTO { Id = 1, Email = "dana@mail.com" });

            var result = await _controller.GetByEmailAsync("dana@mail.com");

            Assert.IsType<OkObjectResult>(result.Result);
        }
    }
}