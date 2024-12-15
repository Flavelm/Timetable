namespace TimetableTelegramBot.Model.Timetable;

public class GroupNameModel : IEquatable<GroupNameModel>
{
    public int AdmissionYear { get; set; }
    public string СourseName  { get; set; }
    public int? GroupNumber { get; set; }
    public char[] Flags { get; set; }
    
    public static implicit operator string(GroupNameModel groupName) => groupName.ToString();

    public override string ToString()
    {
        return $"{AdmissionYear}{СourseName}{GroupNumber}{string.Join(string.Empty, Flags)}";
    }

    public static GroupNameModel Parse(string groupName)
    {
        if (string.IsNullOrEmpty(groupName)
            || string.IsNullOrWhiteSpace(groupName)
            || groupName.Length < 3
            || groupName.Length > 11)
            throw new InvalidDataException($"Invalid string {groupName} with {groupName.Length} characters");
        int admissionYear = int.Parse(groupName.Substring(0, 2));
        string courseName = string.Empty;
        foreach (char cn in groupName.Substring(2))
            if (!char.IsDigit(cn))
                courseName += cn;
            else break;
        if (courseName[^1] == 'п')
            throw new InvalidDataException("Invalid group name");
        int? groupNumber = null;
        List<char> flags = new(5);
        foreach (char cn in groupName.Reverse())
        {
            if (courseName[^1] == cn)
                break;
            if (char.IsDigit(cn))
                groupNumber = int.Parse(cn.ToString());
            else 
                flags.Add(cn);
        }

        flags.Reverse();
        return new GroupNameModel
        {
            AdmissionYear = admissionYear,
            СourseName = courseName,
            GroupNumber = groupNumber,
            Flags = flags.ToArray()
        };
    }
    
    public bool Equals(GroupNameModel? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return AdmissionYear == other.AdmissionYear 
               && СourseName == other.СourseName 
               && GroupNumber == other.GroupNumber 
               && Flags.SequenceEqual(other.Flags);
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((GroupNameModel)obj);
    }

    public override int GetHashCode()
    {
        HashCode code = new HashCode();
        code.Add(AdmissionYear);
        code.Add(СourseName);
        code.Add(GroupNumber);
        foreach (char cn in Flags)
            code.Add(cn);
        return code.ToHashCode();
    }
}
