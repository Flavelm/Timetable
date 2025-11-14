using Dto.Timetable;
using Lesson.Contexts;
using Lesson.Mapper;
using Lesson.Model;
using Microsoft.EntityFrameworkCore;

namespace Lesson.Services;

public class TeacherService(
    ILogger<TeacherService>logger,
    LessonContext context,
    IMapper<TeacherDto, TeacherModel> dtoToModel,
    IMapper<TeacherModel, TeacherDto> modelToDto)
    : RepositoryService<TeacherModel, TeacherDto>(logger, context, dtoToModel, modelToDto), ITeacherService;