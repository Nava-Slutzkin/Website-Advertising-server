using AutoMapper;
using DAL.data;
using DAL.Repositories;
using DTO;

namespace BLL.Services;

public sealed class BusinessService : ServiceBase<Business, BusinessDTO, BusinessCreateDTO>, IBusinessService
{
    private readonly IBusinessRepository _repository;
    private readonly IImageService _imageService;

    public BusinessService(IBusinessRepository repository, IMapper mapper, IImageService imageService) : base(repository, mapper)
    {
        _repository = repository;
        _imageService = imageService;
    }

    public override async Task<BusinessDTO> AddAsync(BusinessCreateDTO dto)
    {
        var imageFile = dto.ImageFile ?? throw new ArgumentException("An image file is required.", nameof(dto));
        var business = Mapper.Map<Business>(dto);
        var fileName = await _imageService.SaveAsync(imageFile);

        business.Files.Add(new Files
        {
            FilePath = $"/images/{fileName}",
            Type = FileType.Image
        });

        Business createdBusiness;
        try
        {
            createdBusiness = await _repository.AddAsync(business);
        }
        catch
        {
            _imageService.Delete(fileName);
            throw;
        }

        var savedBusiness = await _repository.GetByIdAsync(createdBusiness.Id);
        return Mapper.Map<BusinessDTO>(savedBusiness ?? createdBusiness);
    }

    public async Task<List<BusinessDTO>> GetByCategoryAsync(int categoryId) =>
        Mapper.Map<List<BusinessDTO>>(await _repository.GetByCategoryAsync(categoryId));

    public async Task<List<BusinessDTO>> GetByCityAsync(string city) =>
        Mapper.Map<List<BusinessDTO>>(await _repository.GetByCityAsync(city));
}
