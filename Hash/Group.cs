using System.Globalization;
using Dto.Timetable;

namespace Hash;

public class Group(GroupDto dto) : Hashable
{
    public GroupDto Dto => dto;
    public int DtoId => dto.Id;
    public string Name => dto.Name;
    public int? CuratorId => dto.CuratorId;
    public string? CuratorName => dto.CuratorName;
    public DateOnly StartDate { get; } =
        DateOnly.ParseExact(dto.StartDate, "yyyy-MM-dd", CultureInfo.InvariantCulture);
    public DateOnly EndDate { get; } = 
        DateOnly.ParseExact(dto.EndDate, "yyyy-MM-dd", CultureInfo.InvariantCulture);
    public int StudyForm => dto.StudyForm;
    public int Course => dto.Course;


    internal override void WriteTo(BinaryWriter writer)
    {
        writer.Write(DtoId);
        writer.Write(Name);
        if (CuratorId != null) writer.Write(CuratorId.Value);
        if (CuratorName != null) writer.Write(CuratorName);
        writer.Write(StartDate.ToString("d", CultureInfo.InvariantCulture));
        writer.Write(EndDate.ToString("d", CultureInfo.InvariantCulture));
        writer.Write(StudyForm);
        writer.Write(Course);
    }
}