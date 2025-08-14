namespace Dto.Converters;

public interface IDtoMapper
{
    public Type OfTDto { get; }
    public Type OfTModel { get; }
}

public abstract class DtoMapper<TDto, TModel> : IDtoMapper where TDto : IDto
{
    public Type OfTDto => typeof(TDto);
    public Type OfTModel => typeof(TModel);
    
    public abstract TModel Convert(TDto dto); 
    public abstract TDto ConvertBack(TModel model);
}