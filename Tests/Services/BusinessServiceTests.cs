using AutoMapper;
using BLL.Mapping;
using BLL.Services;
using DAL.data;
using DAL.Repositories;
using DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Tests.Services;

public class BusinessServiceTests
{
    private readonly Mock<IBusinessRepository> _repositoryMock = new();
    private readonly Mock<IImageService> _imageServiceMock = new();
    private readonly BusinessService _service;

    public BusinessServiceTests()
    {
        var mapper = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>(), NullLoggerFactory.Instance).CreateMapper();
        _service = new BusinessService(_repositoryMock.Object, mapper, _imageServiceMock.Object);
    }

    [Fact]
    public async Task AddAsync_SavesImageAndReturnsBusinessWithImageUrl()
    {
        var imageContent = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };
        using var imageStream = new MemoryStream(imageContent);
        var imageFile = new FormFile(imageStream, 0, imageContent.Length, "ImageFile", "business.png");
        var input = new BusinessCreateDTO
        {
            Name = "Test Business",
            CategoryId = 3,
            ManagerId = 4,
            ImageFile = imageFile
        };

        _imageServiceMock.Setup(service => service.SaveAsync(imageFile)).ReturnsAsync("stored-image.png");
        _repositoryMock
            .Setup(repository => repository.AddAsync(It.IsAny<Business>()))
            .ReturnsAsync((Business business) =>
            {
                business.Id = 42;
                business.Files.Single().Id = 7;
                business.Files.Single().BusinessId = 42;
                return business;
            });
        _repositoryMock.Setup(repository => repository.GetByIdAsync(42)).ReturnsAsync(new Business
        {
            Id = 42,
            Name = "Test Business",
            Category = new BusinessCategory { Id = 3, Name = "Services" },
            Files = new List<Files>
            {
                new()
                {
                    Id = 7,
                    FilePath = "/images/stored-image.png",
                    Type = FileType.Image,
                    BusinessId = 42
                }
            }
        });

        var result = await _service.AddAsync(input);

        Assert.Equal(42, result.Id);
        Assert.Equal("Services", result.CategoryName);
        var returnedFile = Assert.Single(result.Files);
        Assert.Equal("/images/stored-image.png", returnedFile.FilePath);
        Assert.Equal((int)FileType.Image, returnedFile.Type);
        Assert.Equal(42, returnedFile.BusinessId);
        _repositoryMock.Verify(repository => repository.AddAsync(It.Is<Business>(business =>
            business.Files.Count == 1 &&
            business.Files[0].FilePath == "/images/stored-image.png" &&
            business.Files[0].Type == FileType.Image)), Times.Once);
    }

    [Fact]
    public async Task AddAsync_DeletesSavedImageWhenBusinessPersistenceFails()
    {
        var imageContent = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };
        using var imageStream = new MemoryStream(imageContent);
        var imageFile = new FormFile(imageStream, 0, imageContent.Length, "ImageFile", "business.png");
        var input = new BusinessCreateDTO { ImageFile = imageFile };

        _imageServiceMock.Setup(service => service.SaveAsync(imageFile)).ReturnsAsync("stored-image.png");
        _repositoryMock
            .Setup(repository => repository.AddAsync(It.IsAny<Business>()))
            .ThrowsAsync(new InvalidOperationException("Persistence failed."));

        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.AddAsync(input));

        _imageServiceMock.Verify(service => service.Delete("stored-image.png"), Times.Once);
    }
}
