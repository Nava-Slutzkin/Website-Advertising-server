using DTO;

namespace BLL.Services;

public interface IBusinessCategoryService : IService<BusinessCategoryDTO, BusinessCategoryDTO>
{
    Task<BusinessCategoryDTO?> GetByNameAsync(string name);
}
