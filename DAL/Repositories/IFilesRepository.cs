using DAL.data;

namespace DAL.Repositories
{
    public interface IFilesRepository : IRepository<Files>
    {
        Task<List<Files>> GetByBusinessAsync(int businessId);
    }
}