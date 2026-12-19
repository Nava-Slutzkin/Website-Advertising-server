using AutoMapper;
using DAL.data;
using DAL.Repositories;
using DTO;

namespace BLL.Services;

public sealed class UserService : ServiceBase<User, UserDTO, UserWriteDTO>, IUserService
{
    private readonly IUserRepository _repository;

    public UserService(IUserRepository repository, IMapper mapper) : base(repository, mapper) => _repository = repository;

    public async Task<UserDTO?> GetByEmailAsync(string email)
    {
        var user = await _repository.GetByEmailAsync(email);
        return user is null ? null : Mapper.Map<UserDTO>(user);
    }
}
