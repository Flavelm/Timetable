using Lesson.Mapper;
using Lesson.Model.Lesson;

namespace Lesson.Model;

public class GroupModel : IKeyable
{
    public TimetableType Type => TimetableType.Group;
    public Guid? Id { get; private set; }
    public int DtoId { get; init; }
    public string Name { get; init; }
    public int? CuratorId { get; init; }
    public string? CuratorName { get; init; }
    public DateOnly StartDate { get; init; }
    public DateOnly EndDate { get; init; }
    public int StudyForm { get; init; }
    public int Course { get; init; }
    public int[]? ChildrenDtoId { get; init; }
    
    public GroupName AsName => GroupName.Parse(Name);
    
    public void ComputeId() => 
        Id ??= new Hash.Group(new GroupMapper().Convert(this)).ComputeKey();
}