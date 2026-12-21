namespace Time.Model.Mapper;

public interface IMapper<TDto, TModel>
{
    public TModel Convert(TDto dto);

    public TDto Convert(TModel model);
}