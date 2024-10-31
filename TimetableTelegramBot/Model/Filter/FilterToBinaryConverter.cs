namespace TimetableTelegramBot.Model.Filter;

public class FilterToBinaryConverter
{
    public static byte[]? Convert(IEventFilter[]? filters)
    {
        if (filters is null || filters.Length == 0)
            return null;
        
        MemoryStream stream = new();
        
        stream.Write(BitConverter.GetBytes(filters.Length));

        foreach (IEventFilter filter in filters)
        {
            byte[] bFilter = filter.ToBlob();
            stream.Write(BitConverter.GetBytes(bFilter.Length));
            stream.Write(bFilter);
        }
        
        return stream.ToArray();
    }
    
    public static IEventFilter[]? Convert(byte[]? bFilters)
    {
        if (bFilters is null || bFilters.Length == 0)
            return [];
        
        int length = BitConverter.ToInt32(bFilters, 0);
        
        IEventFilter[] filters = new IEventFilter[length];
        
        MemoryStream stream = new(bFilters)
        {
            Position = 4
        };
        
        for (int i = 0; i < length; i++)
        {
            byte[] bbFilterLen = new byte[4];
            int readLen = stream.Read(bbFilterLen, 0, bbFilterLen.Length);
            if (readLen != bbFilterLen.Length)
                throw new FormatException("Invalid length");
            int bFilterLen = BitConverter.ToInt32(bbFilterLen, (int)stream.Position + 1);
            
            byte[] bFilter = new byte[bFilterLen];
            var readLen0 = stream.Read(bFilter, 0, bFilter.Length);
            if (readLen0 != bbFilterLen.Length)
                throw new FormatException("Invalid length");
            
            filters[i] = IEventFilter.Parse(bFilter);
        }

        return filters;
    }
}