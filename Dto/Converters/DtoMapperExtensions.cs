namespace Dto.Converters;

public static class DtoMapperExtensions
{
    //Ну, если тут что-то сломается, то выяснится это только в рантайме
    //А вообще, насколько так правильно делать??
    public static DtoConverter<TDto, TModel> GetConverter<TDto, TModel>(this DtoMapper<TDto, TModel> mapper)
        where TDto : IDto =>
        new(mapper);
}