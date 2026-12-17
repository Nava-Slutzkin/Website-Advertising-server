using DAL.data;
using DAL.Repositories;

namespace BLL.Services;

public sealed class FilesService : ServiceBase<Files>, IFilesService
{
    private readonly IFilesRepository _repository;

    public FilesService(IFilesRepository repository) : base(repository) => _repository = repository;

    public Task<List<Files>> GetByBusinessAsync(int businessId) => _repository.GetByBusinessAsync(businessId);
}
