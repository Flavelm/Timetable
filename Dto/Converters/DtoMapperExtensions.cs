namespace Dto.Converters;

public static class DtoMapperExtensions
{
    //Ну, если тут что-то сломается, то выяснится это только в рантайме
    //А вообще, насколько так правильно делать??
    public static IDtoConverter GetConverter(this IDtoMapper mapper)
    {
        var ofMapper = mapper.GetType();

        var ofConverter = typeof(DtoConverter<,>);
        ofConverter = ofConverter.MakeGenericType(ofMapper.GetGenericArguments());

        return (IDtoConverter)Activator.CreateInstance(ofConverter, mapper);
    }
}