using Dto.Timetable;
using Lesson.Contexts;
using Lesson.Mapper;
using Lesson.Model;
using Microsoft.Extensions.Logging;

namespace Lesson.Services;

public class RoomService(
    ILogger<RoomService> logger,
    LessonContext context,
    IMapper<RoomDto, RoomModel> dtoToModel,
    IMapper<RoomModel, RoomDto> modelToDto)
    : Repository<RoomModel, RoomDto>(logger, context, dtoToModel, modelToDto), IRoomService;
