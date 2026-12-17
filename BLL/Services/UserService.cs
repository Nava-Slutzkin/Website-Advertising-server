using DAL.data;
using DAL.Repositories;

namespace BLL.Services;

public sealed class UserService : ServiceBase<User>, IUserService
{
    private readonly IUserRepository _repository;

    public UserService(IUserRepository repository) : base(repository) => _repository = repository;

    public Task<User?> GetByEmailAsync(string email) => _repository.GetByEmailAsync(email);
}
