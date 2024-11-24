using System;
using System.IO;
using System.Linq;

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
            return null;
        
        int filtersCount = BitConverter.ToInt32(bFilters, 0);
        
        IEventFilter[] filters = new IEventFilter[filtersCount];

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
            
            filters[i] = IEventFilter.Parse(bFilter);
        }

        return filters;
    }
}