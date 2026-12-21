using System.Text.Json;
using System.Text.RegularExpressions;
using Dto.Source;
using Jint;
using Jint.Native;
using Time.Model;
using Time.Model.Lesson;
using Time.Model.Mapper;

namespace Time.Service.LessonTimeService;

public class ScriptLessonTimeService(
    IMapper<LessonDto, LessonModel> sourceMapper,
    IEngineProvider engineProvider) 
    : ILessonTimeService
{
    private const string TimePatten = @"[0-9]?[0-9]\:[0-9][0-9]";
    private static readonly Regex _regexTimePattern = new(TimePatten, RegexOptions.Compiled);
    
    public async Task<LessonTime?> GetTimeAsync(LessonModel model)
    {
        LessonDto dto = sourceMapper.Convert(model);
        string jsObject = JsonSerializer.Serialize(dto);

        JsValue value;
        await using (var handle = await engineProvider.RentAsync(CancellationToken.None))
            value = handle.Engine.Invoke("getTimeHelper", jsObject); //TODO Ограничь время аренды движка, если зависнет, не норма

        if (!value.IsString())
            throw new Exception($"Invalid return type: {value.Type} ({value.AsString()})");

        string valueStr = value.ToString();
        MatchCollection matches = _regexTimePattern.Matches(valueStr);

        if (matches.Count != 2)
            return null;

        return LessonTime.From(TimeResolverType.SCRIPT, matches[0].Value, matches[1].Value);
    }
}