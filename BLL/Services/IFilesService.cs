using DAL.data;

namespace BLL.Services;

public interface IFilesService : IService<Files>
{
    Task<List<Files>> GetByBusinessAsync(int businessId);
}
