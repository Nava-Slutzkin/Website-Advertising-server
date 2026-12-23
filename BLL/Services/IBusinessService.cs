using DTO;

namespace BLL.Services;

public interface IBusinessService : IService<BusinessDTO, BusinessCreateDTO>
{
    Task<List<BusinessDTO>> GetByCategoryAsync(int categoryId);
    Task<List<BusinessDTO>> GetByCityAsync(string city);
}
