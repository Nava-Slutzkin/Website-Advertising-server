using AutoMapper;
using DAL.data;
using DAL.Repositories;
using DTO;

namespace BLL.Services;

public sealed class FilesService : ServiceBase<Files, FileDTO, FileDTO>, IFilesService
{
    private readonly IFilesRepository _repository;

    public FilesService(IFilesRepository repository, IMapper mapper) : base(repository, mapper) => _repository = repository;

    public async Task<List<FileDTO>> GetByBusinessAsync(int businessId) =>
        Mapper.Map<List<FileDTO>>(await _repository.GetByBusinessAsync(businessId));
}
