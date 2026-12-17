using DAL.data;

namespace BLL.Services;

public interface IBusinessCategoryService : IService<BusinessCategory>
{
    Task<BusinessCategory?> GetByNameAsync(string name);
}
