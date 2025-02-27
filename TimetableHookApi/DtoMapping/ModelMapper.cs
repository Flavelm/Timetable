using System.Collections;
using System.Collections.ObjectModel;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using TimetableDto.Timetable;
using TimetableHookApi.Client.Filter;
using TimetableHookApi.Models.Abstracts;
using TimetableHookApi.Models.ChangeTracker;
using TimetableHookApi.Models.Timetable;

namespace TimetableHookApi.DtoMapping;

public static class ModelMapper
{
    private static readonly Type DtoTransformable = typeof(IDtoTransformable);
    //Model, Dto types
    private static readonly ReadOnlyDictionary<Type, Type> Types;
    //Dto, Model types
    private static readonly ReadOnlyDictionary<Type, Type> ReverseTypes;

    static ModelMapper()
    {
        Types = new Dictionary<Type, Type>
        {
            { typeof(GroupModel), typeof(GroupDto) },
            { typeof(LessonModel), typeof(TimetableLessonDto) },
            { typeof(TeacherModel), typeof(TeacherDto) },
            { typeof(RoomModel), typeof(RoomDto) },
            { typeof(WeekModel), typeof(WeekDto) },
            { typeof(DifferenceList<>), typeof(TimetableDto.Hook.DifferenceList<>) },
            { typeof(TimetableClientFilter), typeof(TimetableClientFilter) }
        }.AsReadOnly();
        
        foreach (var type in Types.Keys)
            if (!type.IsAssignableTo(DtoTransformable))
                throw new ArgumentException("All keys would be convertable to dto");

        ReverseTypes = Types.ToDictionary(e => e.Value, e => e.Key).AsReadOnly();
    }
    
    public static object? ToDto(this IDtoTransformable? o)
    {
        if (o is null)
            return null;
        if (o.IsDirectDto)
            return o.ToDirectDto();
        
        Type ofO = o.GetType();
        
        if (!ofO.IsAssignableTo(DtoTransformable))
            throw new ArgumentException($"All keys would be convertable to dto: excepted: {DtoTransformable.Name} actual {ofO.Name}", nameof(o));

        Type[] generics = ofO
            .GetGenericArguments();
        
        Type? oDto;
        if (!Types.TryGetValue(ofO.GetGenericTypeDefinition(), out oDto))
            throw new ArgumentException($"Dto type for {ofO.Name} is undefined", nameof(o));
        
        foreach (var generic in generics)
            if (!generic.IsAssignableTo(DtoTransformable) || !Types.ContainsKey(generic))
                throw new ArgumentException("All generics most be convertible to Dto", generic.Name);
        
        //Model, Dto
        Dictionary<Type, Type> genericsDto = generics
            .ToDictionary(e => e, e => Types[e]);

        var map = o.ReflectionMap;
        if (map is null)
            throw new ArgumentException("Either direct conversion or reflection map is expected", nameof(o.ReflectionMap));

        oDto = oDto.MakeGenericType(genericsDto.Values.ToArray());
        object? dto = Activator.CreateInstance(oDto);
        if (dto is null)
            throw new ArgumentException("Failed to activate dto!");
        foreach (var propertyMap in map.PropertyMaps)
        {
            if (propertyMap.ToDto is null && propertyMap.ToModel is null)
                throw new ArgumentException("The function for conversion is required");
            
            var modelProperty = ofO.GetProperty(propertyMap.ModelProperty);
            var dtoProperty = oDto.GetProperty(propertyMap.DtoProperty);

            if (modelProperty == null)
                throw new ArgumentException("Property not found in model", propertyMap.ModelProperty);
            if (dtoProperty == null)
                throw new ArgumentException("Property not found in dto", propertyMap.DtoProperty);

            if (propertyMap.ToDto == null)
                throw new ArgumentException($"ToDto is empty for {propertyMap.DtoProperty}", nameof(o));
            
            object? modelValue = modelProperty.GetValue(o);
            
            if (modelValue == null)
                continue;
            Type ofModelValue = modelValue.GetType();
            object? dtoValue;
            if (ofModelValue.IsAssignableTo(typeof(IEnumerable)))
            {
                var dtoPropertyType = dtoProperty.PropertyType;
                if (!dtoPropertyType.IsAssignableTo(typeof(IEnumerable)))
                    throw new ArgumentException("If the source is enumerable, then the dest must also be enumerable.");
                
                IEnumerable newValues = (IEnumerable)Activator.CreateInstance(typeof(List<>).MakeGenericType(dtoPropertyType.GetGenericArguments()[0]))!;
                MethodInfo listAdd = newValues.GetType().GetMethod("Add")!;
                void Add(object? o0)
                    => listAdd.Invoke(newValues, [o0]);
                
                IEnumerable enumerable = (IEnumerable)modelValue;
                foreach (var value in enumerable)
                {
                    Add(propertyMap.ToDto.Invoke(modelProperty.Name, value));
                }

                dtoValue = newValues;
            }
            else
            {
                dtoValue = propertyMap.ToDto.Invoke(modelProperty.Name, modelValue);
            }
            
            if (!dtoProperty.CanWrite && dtoProperty.SetMethod != null)
            {
                dtoProperty.SetMethod.Invoke(dto, [dtoValue]);
            }
            else
            {
                dtoProperty.SetValue(dto, dtoValue);
            }
        }
        
        map.PostMapping.Invoke(o, dto);

        return dto;
    }
    
    static IEnumerable<MethodInfo> GetExtensionMethods(Assembly assembly, Type extendedType)
    {
        var isGenericTypeDefinition = extendedType.IsGenericType && extendedType.IsTypeDefinition;
        var query = from type in assembly.GetTypes()
            where type.IsSealed && !type.IsGenericType && !type.IsNested
            from method in type.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
            where method.IsDefined(typeof(ExtensionAttribute), false)
            where isGenericTypeDefinition
                ? method.GetParameters()[0].ParameterType.IsGenericType && method.GetParameters()[0].ParameterType.GetGenericTypeDefinition() == extendedType
                : method.GetParameters()[0].ParameterType == extendedType
            select method;
        return query;
    }

}