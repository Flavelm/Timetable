using Dto.Converters;
using Dto.Delta;

namespace Delta.Models;

public interface IComparisonResult
{
    public ComparisonResult<TC> Cast<TC>() where TC : IDto;
}

public class ComparisonResult<T>(List<T> newT, List<T> oldT, DifferenceList<T> difference) : IComparisonResult where T : IDto
{
    public List<T> NewList { get; } = newT;
    public List<T> OldList { get; } = oldT;
    public List<T> Added => Difference.Added;
    public List<T> Removed => Difference.Removed;
    public DifferenceList<T> Difference { get; } = difference;

    public ComparisonResult<TC> Cast<TC>() where TC : IDto => 
        new(NewList.Cast<TC>().ToList(), OldList.Cast<TC>().ToList(), Difference.Cast<TC>());
}