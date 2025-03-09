using System.Collections.Immutable;
using System.Collections.ObjectModel;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using TimetableDto.Hook;
using TimetableDto.Timetable;
using TimetableHookApi.Client.Filter;
using TimetableHookApi.DtoMapping;
using TimetableHookApi.Models.Abstracts;
using TimetableHookApi.Models.ChangeTracker;
using TimetableHookApi.Models.Timetable;

namespace TimetableHookApi.JsonConverters;

public class TimetableModelConverter :  JsonConverter<ITimetableModel>
{
    private static readonly ReadOnlyDictionary<Type, Type> DtoToModel = CreateDtoToModel().AsReadOnly();
    
    private static readonly ImmutableList<InheritedType> Types;

    static TimetableModelConverter()
    {
        List<Type> dtos = [
            typeof(GroupDto),
            typeof(TeacherDto),
            typeof(RoomDto),
            typeof(MoodleDto),
            typeof(WeekDto),
            typeof(TimetableLessonDto)
        ];

        Types = dtos.Select(e => new InheritedType(e)).ToImmutableList();
    }

    public static Dictionary<Type, Type> CreateDtoToModel() => new()
    {
        { typeof(TimetableLessonDto), typeof(LessonModel) },
        { typeof(GroupDto), typeof(GroupModel) },
        { typeof(TeacherDto), typeof(TeacherModel) },
        { typeof(RoomDto), typeof(RoomModel) },
        { typeof(WeekDto), typeof(WeekModel) },
        { typeof(TimetableFilterDto), typeof(TimetableClientFilter) },
        { typeof(MetaFilterDto), typeof(MetaClientFilter) }
    };

    private Dictionary<Type, MethodInfo> _cacheMethodInfos = new();
    
    public override bool CanConvert(Type typeToConvert)
    {
        return typeToConvert == typeof(ITimetableModel);
    }

    public override ITimetableModel? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var jsonDocument = JsonDocument.ParseValue(ref reader);

        InheritedType? inheritedType = null;
        foreach (var inheritedTypes in Types)
        {
            if (inheritedTypes.Is(jsonDocument))
            {
                inheritedType = inheritedTypes;
                break;
            }
        }

        if (inheritedType == null)
            throw new JsonException("Failed to match json fields and possible inheritors");
        
        object? dto = jsonDocument.Deserialize(inheritedType.Type, options);
        if (dto is null)
            throw new JsonException($"Inheritors found, but instantiation failed {inheritedType.Type}");
        
        if (!DtoToModel.TryGetValue(dto.GetType(), out var modelType))
            throw new JsonException($"Model type for {inheritedType.Type} not found");
        
        const string method = nameof(GroupModel.FromDto);
        var methodInfo = 
            _cacheMethodInfos.TryGetValue(modelType, out var info) 
                ? info 
                : modelType.GetMethod(method, BindingFlags.Public | BindingFlags.Static);
        _cacheMethodInfos[modelType] = methodInfo ?? throw new JsonException($"Instantiate method {method} not found for model {modelType.Name}");
        
        return (ITimetableModel?)methodInfo.Invoke(null, [dto]);
    }

    public override void Write(Utf8JsonWriter writer, ITimetableModel value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(writer, value, value.GetType(), options);
    }
    
    private class InheritedType
    {
        public Type Type { get; }
        private HashSet<string> JsonFields { get; }
        
        public InheritedType(Type runtimeType)
        {
            Type = runtimeType;
            JsonFields = runtimeType.GetProperties()
                .SelectMany(e => e.GetCustomAttributes(true))
                .Where(e => e is JsonPropertyNameAttribute)
                .Select(e => ((JsonPropertyNameAttribute)e).Name)
                .ToHashSet();
        }

        public bool Is(JsonDocument document)
        {
            JsonElement element = document.RootElement;
            return JsonFields.All(e => element.TryGetProperty(e, out _));
        }
    }
}

public class ModelConverter<T> :  JsonConverter<T>
{
    private static readonly ReadOnlyDictionary<Type, Type> SModelToDto = TimetableModelConverter
        .CreateDtoToModel()
        .ToDictionary(e => e.Value, e => e.Key)
        .AsReadOnly();

    private object _lock = new(); //for _cache
    private MethodInfo? _cache;

    private const string Method = nameof(GroupModel.FromDto);
    private readonly Type _modelType;

    public ModelConverter()
    {
        _modelType = typeof(T);
        if (!SModelToDto.ContainsKey(_modelType))
            throw new ArgumentException($"Unsupported model type {_modelType.Name}");
    }
    
    public override bool CanConvert(Type typeToConvert)
    {
        return typeToConvert == _modelType;
    }

    public override T? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (!SModelToDto.TryGetValue(typeToConvert, out var dtoType))
            throw new JsonException($"Unsupported model type {typeToConvert}");
        
        using var jsonDocument = JsonDocument.ParseValue(ref reader);

        object? dto = jsonDocument.Deserialize(dtoType, options);

        if (dto is null)
            return default;

        MethodInfo? instantiateMethod;
        lock (_lock)
        {
            instantiateMethod = _cache;
            if (_cache is null)
            { 
                instantiateMethod = typeToConvert.GetMethod(Method, BindingFlags.Public | BindingFlags.Static);
                if (instantiateMethod is null)
                    throw new JsonException($"Instantiate method {Method} not found for model {_modelType.Name}");
                lock (_lock) _cache = instantiateMethod;
            }
        }
        
        return (T)instantiateMethod!.Invoke(null, [dto])!;
    }

    public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
    {
        if (value is not IDtoTransformable transformable)
            throw new JsonException($"Unsupported model type {value!.GetType().Name}");
        object? dto = transformable.ToDto();
        JsonSerializer.Serialize(writer, dto, options);
    }
}

public class GroupModelConverter : ModelConverter<GroupModel>;
public class TeacherModelConverter : ModelConverter<TeacherModel>;
public class RoomModelConverter : ModelConverter<RoomModel>;
public class WeekModelConverter : ModelConverter<WeekModel>;
public class LessonModelConverter : ModelConverter<LessonModel>;
public class TimetableClientFilterModelConverter : ModelConverter<TimetableClientFilter>;
public class MetaClientFilterModelConverter : ModelConverter<MetaClientFilter>;

public class DifferenceListConverter :  JsonConverter<IDifferenceList>
{
    private static readonly ReadOnlyDictionary<DtoType, Type> DtoTypes = CreateDtoTypes().AsReadOnly();
    
    private static readonly ReadOnlyDictionary<Type, DtoType> DtoTypesReverse = CreateDtoTypes()
        .ToDictionary(e => e.Value, e => e.Key)
        .AsReadOnly();

    private static Dictionary<DtoType, Type> CreateDtoTypes() => new()
    {
        { DtoType.Group, typeof(GroupModel) },
        { DtoType.Teacher, typeof(TeacherModel) },
        { DtoType.Room, typeof(RoomModel) },
        { DtoType.Week, typeof(WeekModel) },
        { DtoType.Timetable, typeof(LessonModel) }
    };
    
    private static readonly string AddedPropertyName = nameof(Models.ChangeTracker.DifferenceList<GroupModel>.Added); 
    private static readonly string RemovedPropertyName = nameof(Models.ChangeTracker.DifferenceList<GroupModel>.Removed); 
    
    private static readonly string TypeName;
    private static readonly string RemovedName;
    private static readonly string AddedName;

    static DifferenceListConverter()
    {
        Type ofDifference = typeof(TimetableDto.Hook.DifferenceList<object>);
        string propType = nameof(TimetableDto.Hook.DifferenceList<object>.Type);
        TypeName = GetJsonName(ofDifference.GetProperty(propType));
        string propRemoved = nameof(TimetableDto.Hook.DifferenceList<object>.Removed);
        RemovedName = GetJsonName(ofDifference.GetProperty(propRemoved));
        string propAdded = nameof(TimetableDto.Hook.DifferenceList<object>.Added);
        AddedName = GetJsonName(ofDifference.GetProperty(propAdded));
    }

    private static string GetJsonName(MemberInfo? member)
    {
        if (member == null)
            throw new JsonException();
        foreach (var attribute in member.GetCustomAttributes(true))
            if (attribute is JsonPropertyNameAttribute nameAttribute)
                return nameAttribute.Name;
        return member.Name;
    }
    
    public override bool CanConvert(Type typeToConvert)
    {
        return typeToConvert.IsAssignableTo(typeof(IDifferenceList));
    }

    public override IDifferenceList? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using JsonDocument doc = JsonDocument.ParseValue(ref reader);
        var rootElement = doc.RootElement;
        
        var type = rootElement.GetProperty(TypeName).GetString();
        if (!Enum.TryParse<DtoType>(type, true, out var dtoType)
            || !DtoTypes.TryGetValue(dtoType, out var modelType))
            throw new JsonException("Unknown difference type");

        var arrType = typeof(IEnumerable<>).MakeGenericType(modelType);
        
        var removed = rootElement.GetProperty(RemovedName).Deserialize(arrType, options);
        var added = rootElement.GetProperty(AddedName).Deserialize(arrType, options);

        return (IDifferenceList?)Activator.CreateInstance(
            typeof(Models.ChangeTracker.DifferenceList<>).MakeGenericType(modelType), removed, added);
    }

    public override void Write(Utf8JsonWriter writer, IDifferenceList value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();

        var ofValue = value.GetType();
        var genericArguments = ofValue.GetGenericArguments();
        if (genericArguments is { Length: > 1 })
            throw new JsonException("More than one generic");
        var valueGeneric = genericArguments[0];
        if (!DtoTypesReverse.TryGetValue(valueGeneric, out var dtoType))
            throw new JsonException("Dto type not found for model");

        writer.WriteNumber("$type", (int)dtoType);
        writer.WriteString(TypeName, dtoType.ToString());
        
        writer.WriteStartArray(RemovedName);
        object? removeValue = ofValue.GetProperty(RemovedPropertyName)!.GetValue(value);
        JsonSerializer.Serialize(writer, removeValue, options);
        writer.WriteEndArray();

        writer.WriteStartArray(AddedName);
        object? addedValue = ofValue.GetProperty(AddedPropertyName)!.GetValue(value);
        JsonSerializer.Serialize(writer, addedValue, options);
        writer.WriteEndArray();

        writer.WriteEndObject();
    }
}
