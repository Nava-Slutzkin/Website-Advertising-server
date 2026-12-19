using DTO;

namespace BLL.Services;

public interface IBusinessService : IService<BusinessDTO, BusinessDTO>
{
    Task<List<BusinessDTO>> GetByCategoryAsync(int categoryId);
    Task<List<BusinessDTO>> GetByCityAsync(string city);
}
