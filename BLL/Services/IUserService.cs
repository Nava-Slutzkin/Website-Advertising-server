using DTO;

namespace BLL.Services;

public interface IUserService : IService<UserDTO, UserWriteDTO>
{
    Task<UserDTO?> GetByEmailAsync(string email);
}
