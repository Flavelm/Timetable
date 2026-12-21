using System.Globalization;
using Dto.Timetable;

namespace Hash;

public class Group(GroupDto dto) : Hashable, IEquatable<Group>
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

    public bool Equals(Group? o)
    {
        if (o is null) return false;
        if (ReferenceEquals(this, o)) return true;
        return DtoId == o.DtoId
               && Name == o.Name
               && CuratorId == o.CuratorId
               && CuratorName == o.CuratorName
               && StartDate == o.StartDate
               && EndDate == o.EndDate
               && StudyForm == o.StudyForm
               && Course == o.Course;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((Group)obj);
    }

    public override int GetHashCode()
    {
        var hashCode = new HashCode();
        hashCode.Add(DtoId);
        hashCode.Add(Name);
        hashCode.Add(CuratorId);
        hashCode.Add(CuratorName);
        hashCode.Add(StartDate);
        hashCode.Add(EndDate);
        hashCode.Add(StudyForm);
        hashCode.Add(Course);
        return hashCode.ToHashCode();
    }
    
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