using Dto.Timetable;
using Lesson.Contexts;
using Lesson.Mapper;
using Lesson.Model;
using Microsoft.EntityFrameworkCore;

namespace Lesson.Services;

public class WeekService(
    ILogger<WeekService> logger,
    LessonContext context,
    IMapper<WeekDto, WeekModel> dtoToModel,
    IMapper<WeekModel, WeekDto> modelToDto)
    : RepositoryService<WeekModel, WeekDto>(logger, context, dtoToModel, modelToDto), IWeekService;