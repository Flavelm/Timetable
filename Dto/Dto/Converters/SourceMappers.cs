using System.Text.Json;
using Dto.Timetable;

namespace Dto.Converters;

public interface SourceMappers
{
    public static DtoMapper<Source.GroupDto, GroupDto> Group => new GroupDtoMapper();
    public static DtoMapper<Source.LessonDto, LessonDto> Lesson => new LessonDtoMapper();
    public static DtoMapper<Source.TeacherDto, TeacherDto> Teacher => new TeacherDtoMapper();
    public static DtoMapper<Source.RoomDto, RoomDto> Room => new RoomDtoMapper();
    public static DtoMapper<Source.WeekDto, WeekDto> Week => new WeekDtoMapper();

    private class GroupDtoMapper : DtoMapper<Source.GroupDto, GroupDto>
    {
        public override GroupDto Convert(Source.GroupDto dto) => new()
        {
            Id = dto.Id,
            Name = dto.Name,
            CuratorId = dto.CuratorId,
            CuratorName = dto.CuratorName,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            StudyForm = dto.StudyForm,
            Course = dto.Course,
            Child = dto.Child != null ? dto.Child.Select(Convert).ToArray() : null
        };
        
        public override Source.GroupDto Convert(GroupDto dto) => new()
        {
            Id = dto.Id,
            Name = dto.Name,
            CuratorId = dto.CuratorId,
            CuratorName = dto.CuratorName,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            StudyForm = dto.StudyForm,
            Course = dto.Course,
            Child = dto.Child != null ? dto.Child.Select(Convert).ToArray() : null
        };
    }
    
    private class LessonDtoMapper : DtoMapper<Source.LessonDto, LessonDto>
    {
        private MoodleDto[]? ConvertMoodle(string? dto)
        {
            if (dto == null)
                return null;

            Source.MoodleDto[]? moodles = JsonSerializer.Deserialize<Source.MoodleDto[]>(dto);
            if (moodles == null)
                return null;

            return moodles.Select(e => new MoodleDto
            {
                MoodleType = e.MoodleType,
                Date = e.Date,
                Time = e.Time,
                Note = e.Url
            }).ToArray();
        }
        
        private string? ConvertMoodle(MoodleDto[]? dto)
        {
            if (dto == null)
                return null;

            Source.MoodleDto[] moodleDtos = dto.Select(e => new Source.MoodleDto
            {
                MoodleType = e.MoodleType,
                Date = e.Date,
                Time = e.Time,
                Url = e.Note
            }).ToArray();
            
            return JsonSerializer.Serialize(moodleDtos);
        }
        
        public override LessonDto Convert(Source.LessonDto dto) => new()
        {
            Id = dto.Id,
            Date = dto.Date,
            GroupId = dto.GroupId,
            Subgroup = dto.Subgroup,
            GroupName = dto.GroupName,
            GroupStudyForm = dto.GroupStudyForm,
            RoomId = dto.RoomId,
            RoomName = dto.RoomName,
            SubjectId = dto.SubjectId,
            SubjectName = dto.SubjectName,
            ShortName = dto.ShortName,
            Index = dto.Index,
            OrdinalNumber = dto.OrdinalNumber,
            Moodle = ConvertMoodle(dto.Moodle),
            TeacherId = dto.TeacherId,
            TeacherSurname = dto.TeacherSurname,
            TeacherName = dto.TeacherName,
            TeacherSecondname = dto.TeacherSecondname,
            Note = dto.Note
        };

        public override Source.LessonDto Convert(LessonDto dto) => new()
        {
            Id = dto.Id,
            Date = dto.Date,
            GroupId = dto.GroupId,
            Subgroup = dto.Subgroup,
            GroupName = dto.GroupName,
            GroupStudyForm = dto.GroupStudyForm,
            RoomId = dto.RoomId,
            RoomName = dto.RoomName,
            SubjectId = dto.SubjectId,
            SubjectName = dto.SubjectName,
            ShortName = dto.ShortName,
            Index = dto.Index,
            OrdinalNumber = dto.OrdinalNumber,
            Moodle = ConvertMoodle(dto.Moodle),
            TeacherId = dto.TeacherId,
            TeacherSurname = dto.TeacherSurname,
            TeacherName = dto.TeacherName,
            TeacherSecondname = dto.TeacherSecondname,
            Note = dto.Note
        };
    }

    private class TeacherDtoMapper : DtoMapper<Source.TeacherDto, TeacherDto>
    {
        public override TeacherDto Convert(Source.TeacherDto dto) => new()
        {
            Id = dto.Id,
            Name = dto.Name,
            IsTeacher = dto.IsTeacher
        };

        public override Source.TeacherDto Convert(TeacherDto dto) => new()
        {
            Id = dto.Id,
            Name = dto.Name,
            GetId = dto.Id,
            IsTeacher = dto.IsTeacher
        };
    } 

    private class RoomDtoMapper : DtoMapper<Source.RoomDto, RoomDto>
    {
        public override RoomDto Convert(Source.RoomDto dto) => new()
        {
            Id = dto.Id,
            Name = dto.Name,
            Capacity = dto.Capacity,
            Note = dto.Note
        };
        
        public override Source.RoomDto Convert(RoomDto dto) => new()
        {
            Id = dto.Id,
            Name = dto.Name,
            Capacity = dto.Capacity,
            Note = dto.Note
        };
    }
    
    private class WeekDtoMapper : DtoMapper<Source.WeekDto, WeekDto>
    {
        public override WeekDto Convert(Source.WeekDto dto) => new()
        {
            StartWeek = dto.StartWeek,
            EndWeek = dto.EndWeek
        };

        public override Source.WeekDto Convert(WeekDto dto) => new()
        {
            StartWeek = dto.StartWeek,
            EndWeek = dto.EndWeek
        };
    }
}

