using DAL.data;

namespace BLL.Services;

public interface IUserService : IService<User>
{
    Task<User?> GetByEmailAsync(string email);
}
