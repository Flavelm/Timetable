using Dto.Timetable;
using Lesson.Contexts;
using Lesson.Mapper;
using Lesson.Model;

namespace Lesson.Services;

public class GroupService(
    ILogger<GroupService> logger,
    LessonContext context,
    IMapper<GroupDto, GroupModel> modelMapper,
    IMapper<GroupModel, GroupDto> dtoMapper)
    : RepositoryService<GroupModel, GroupDto>(logger, context, modelMapper, dtoMapper), IGroupService;
