using Dto.Timetable;
using Lesson.Contexts;
using Lesson.Mapper;
using Lesson.Model;
using Microsoft.Extensions.Logging;

namespace Lesson.Services;

public class GroupService(
    ILogger<GroupService> logger,
    LessonContext context,
    IMapper<GroupDto, GroupModel> dtoToModel,
    IMapper<GroupModel, GroupDto> modelToDto) 
    : Repository<GroupModel, GroupDto>(logger, context, dtoToModel, modelToDto), IGroupService;
