using AutoMapper;
using BLL.Mapping;
using BLL.Services;
using DAL.data;
using DAL.Repositories;
using DTO;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Tests.Builders;

namespace Tests.Services
{
    public class UserServiceTests
    {
        private readonly Mock<IUserRepository> _repositoryMock = new();
        private readonly UserService _service;

        public UserServiceTests()
        {
            var mapper = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>(), NullLoggerFactory.Instance)
                .CreateMapper();
            _service = new UserService(_repositoryMock.Object, mapper);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsNull_WhenUserDoesNotExist()
        {
            _repositoryMock.Setup(r => r.GetByIdAsync(5)).ReturnsAsync((User?)null);

            var result = await _service.GetByIdAsync(5);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsMappedDto_WhenUserExists()
        {
            var user = new UserBuilder().WithId(3).WithName("Dana").WithEmail("dana@mail.com").Build();
            _repositoryMock.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(user);

            var result = await _service.GetByIdAsync(3);

            Assert.NotNull(result);
            Assert.Equal(3, result!.Id);
            Assert.Equal("Dana", result.Name);
            Assert.Equal("dana@mail.com", result.Email);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsAllUsersAsDtos()
        {
            var users = new List<User>
            {
                new UserBuilder().WithId(1).WithName("Dana").Build(),
                new UserBuilder().WithId(2).WithName("Rivka").Build()
            };
            _repositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(users);

            var result = await _service.GetAllAsync();

            Assert.Equal(2, result.Count);
            Assert.Contains(result, u => u.Name == "Rivka");
        }

        [Fact]
        public async Task GetByEmailAsync_ReturnsDto_WhenEmailExists()
        {
            var user = new UserBuilder().WithEmail("dana@mail.com").Build();
            _repositoryMock.Setup(r => r.GetByEmailAsync("dana@mail.com")).ReturnsAsync(user);

            var result = await _service.GetByEmailAsync("dana@mail.com");

            Assert.NotNull(result);
            Assert.Equal("dana@mail.com", result!.Email);
        }

        [Fact]
        public async Task GetByEmailAsync_ReturnsNull_WhenEmailDoesNotExist()
        {
            _repositoryMock.Setup(r => r.GetByEmailAsync(It.IsAny<string>())).ReturnsAsync((User?)null);

            var result = await _service.GetByEmailAsync("nobody@mail.com");

            Assert.Null(result);
        }

        [Fact]
        public async Task AddAsync_SavesMappedUser_AndReturnsDto()
        {
            _repositoryMock
                .Setup(r => r.AddAsync(It.IsAny<User>()))
                .ReturnsAsync((User u) => u);

            var input = new UserWriteDTO { Email = "new@mail.com", Name = "New", PasswordHash = "abc" };

            var result = await _service.AddAsync(input);

            Assert.Equal("new@mail.com", result.Email);
            _repositoryMock.Verify(
                r => r.AddAsync(It.Is<User>(u => u.Email == "new@mail.com" && u.PasswordHash == "abc")),
                Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ReturnsWhatTheRepositoryReturns()
        {
            _repositoryMock.Setup(r => r.DeleteAsync(1)).ReturnsAsync(true);
            _repositoryMock.Setup(r => r.DeleteAsync(2)).ReturnsAsync(false);

            Assert.True(await _service.DeleteAsync(1));
            Assert.False(await _service.DeleteAsync(2));
        }
    }
}