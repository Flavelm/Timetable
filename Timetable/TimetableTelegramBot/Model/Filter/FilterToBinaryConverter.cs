namespace TimetableTelegramBot.Model.Filter;

public class FilterToBinaryConverter
{
    public static byte[]? Convert(IFilter[]? filters)
    {
        if (filters is null || filters.Length == 0)
            return null;
        
        MemoryStream stream = new();
        
        stream.Write(BitConverter.GetBytes(filters.Length));

        foreach (IFilter filter in filters)
        {
            byte[] bFilter = filter.ToBlob();
            stream.Write(BitConverter.GetBytes(bFilter.Length));
            stream.Write(bFilter);
        }
        
        return stream.ToArray();
    }
    
    public static IFilter[]? Convert(byte[]? bFilters)
    {
        if (bFilters is null || bFilters.Length == 0)
            return null;
        
        int filtersCount = BitConverter.ToInt32(bFilters, 0);
        
        IFilter[] filters = new IFilter[filtersCount];

        MemoryStream stream = new(bFilters.Skip(4).ToArray());
        
        for (int i = 0; i < filtersCount; i++)
        {
            byte[] bbFilterLen = new byte[4];
            int readLen = stream.Read(bbFilterLen, 0, bbFilterLen.Length);
            if (readLen != bbFilterLen.Length)
                throw new FormatException("Invalid length");
            int bFilterLen = BitConverter.ToInt32(bbFilterLen, 0);
            
            byte[] bFilter = new byte[bFilterLen];
            var readLen0 = stream.Read(bFilter, 0, bFilter.Length);
            if (readLen0 != bFilter.Length)
                throw new FormatException("Invalid length");
            
            filters[i] = IFilter.Parse(bFilter);
        }

        return filters;
    }
}