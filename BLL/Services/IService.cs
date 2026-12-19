namespace BLL.Services;

public interface IService<TDto, TWriteDto>
    where TDto : class
    where TWriteDto : class
{
    Task<TDto?> GetByIdAsync(int id);
    Task<List<TDto>> GetAllAsync();
    Task<TDto> AddAsync(TWriteDto dto);
    Task<TDto?> UpdateAsync(TWriteDto dto);
    Task<bool> DeleteAsync(int id);
}
