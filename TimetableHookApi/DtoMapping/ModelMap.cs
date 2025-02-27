namespace TimetableHookApi.DtoMapping;

public class ModelMap
{
    public Type Model { get; init; }
    public Type Dto { get; init; }
    public PropertyMap[] PropertyMaps { get; init; }
    public Action<object, object> PostMapping { get; init; } //in, out
}

public class PropertyMap
{
    public string ModelProperty { get; init; }
    public string DtoProperty { get; init; }
    //PropertyName in model, ModelValue, DtoValue
    public Func<string, object?, object?> ToDto { get; init; }
    //PropertyName in dto, ModelValue, DtoValue
    public Func<string, object?, object?> ToModel { get; init; }
}