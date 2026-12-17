using DAL.data;
using DAL.Repositories;

namespace BLL.Services;

public sealed class ReviewService : ServiceBase<Review>, IReviewService
{
    private readonly IReviewRepository _repository;

    public ReviewService(IReviewRepository repository) : base(repository) => _repository = repository;

    public Task<List<Review>> GetByBusinessAsync(int businessId) => _repository.GetByBusinessAsync(businessId);
    public Task<List<Review>> GetByUserAsync(int userId) => _repository.GetByUserAsync(userId);
}
