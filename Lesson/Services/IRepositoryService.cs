using Dto.Converters;
using Dto.Hook;

namespace Lesson.Services;

public interface IRepositoryService<T> where T : IDto
{
    Task<T?> GetByIdAsync(Guid id);
    Task<IEnumerable<T>> GetByIdsAsync(IEnumerable<Guid> ids);
    Task<IEnumerable<T>> GetAllAsync();

    Task<T> CreateAsync(T dto);
    Task<IEnumerable<T>> CreateBulkAsync(IEnumerable<T> dtos);

    Task UpdateAsync(DifferenceList<T> difference);
    
    Task<bool> DeleteAsync(Guid id);
    /// <param name="ids"></param>
    /// <returns>number of deleted records</returns>
    Task<int> DeleteBulkAsync(IEnumerable<Guid> ids);
}
