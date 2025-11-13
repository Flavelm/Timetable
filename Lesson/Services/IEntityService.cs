using Dto.Converters;
using Dto.Hook;

namespace Lesson.Services;

public interface IEntityService<T> where T : IDto
{
    Task UpdateAsync(DifferenceList<T> difference);
    Task<IEnumerable<T>> GetAsync(IEnumerable<Guid>? ids);
}