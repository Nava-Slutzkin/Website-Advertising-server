using DAL.data;

namespace BLL.Services;

public interface IBusinessService : IService<Business>
{
    Task<List<Business>> GetByCategoryAsync(int categoryId);
    Task<List<Business>> GetByCityAsync(string city);
}
