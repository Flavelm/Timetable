using Dto.Timetable;
using Lesson.Contexts;
using Lesson.Mapper;
using Lesson.Model;
using Microsoft.Extensions.Logging;

namespace Lesson.Services;

public class TeacherService(
    ILogger<TeacherService> logger,
    LessonContext context,
    IMapper<TeacherDto, TeacherModel> dtoToModel,
    IMapper<TeacherModel, TeacherDto> modelToDto)
    : Repository<TeacherModel, TeacherDto>(logger, context, dtoToModel, modelToDto), ITeacherService;
