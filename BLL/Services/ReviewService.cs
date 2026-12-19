using AutoMapper;
using DAL.data;
using DAL.Repositories;
using DTO;

namespace BLL.Services;

public sealed class ReviewService : ServiceBase<Review, ReviewDTO, ReviewDTO>, IReviewService
{
    private readonly IReviewRepository _repository;

    public ReviewService(IReviewRepository repository, IMapper mapper) : base(repository, mapper) => _repository = repository;

    public async Task<List<ReviewDTO>> GetByBusinessAsync(int businessId) =>
        Mapper.Map<List<ReviewDTO>>(await _repository.GetByBusinessAsync(businessId));

    public async Task<List<ReviewDTO>> GetByUserAsync(int userId) =>
        Mapper.Map<List<ReviewDTO>>(await _repository.GetByUserAsync(userId));
}
