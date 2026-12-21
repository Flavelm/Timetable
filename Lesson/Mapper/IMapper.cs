namespace Lesson.Mapper;

public interface IMapper<in TFrom, out TTo>
{
    public TTo Convert(TFrom dto);
}