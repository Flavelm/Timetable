using Time.Model;
using Time.Model.Lesson;

namespace Time.Service;

public interface ILessonTimeService
{
    public Task<LessonTime?> GetTimeAsync(LessonModel model);
}