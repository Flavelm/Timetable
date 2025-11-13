using Lesson.Mapper;

namespace Lesson.Model;

public class RoomModel : IKeyable
{
    public TimetableType Type => TimetableType.Room;
    public Guid? Id { get; private set; }
    public int DtoId { get; init; }
    public string Name { get; init; }
    public int? Capacity { get; init; }
    public string? Note { get; init; }

    public void ComputeId() => 
        Id ??= new Hash.Room(new RoomMapper().Convert(this)).ComputeKey();
}