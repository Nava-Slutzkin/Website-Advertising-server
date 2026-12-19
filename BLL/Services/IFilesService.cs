using DTO;

namespace BLL.Services;

public interface IFilesService : IService<FileDTO, FileDTO>
{
    Task<List<FileDTO>> GetByBusinessAsync(int businessId);
}
