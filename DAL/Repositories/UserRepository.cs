using DAL.data;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository(AdvertisingContext context) : base(context) { }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _set.FirstOrDefaultAsync(u => u.Email == email);
        }
    }
}