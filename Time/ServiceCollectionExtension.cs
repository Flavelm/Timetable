using System.Net;
using System.Net.Http.Headers;
using Dto.Converters;
using Microsoft.Extensions.Options;
using Time.Model.Mapper;
using Time.Options;

namespace Time;

public static class ServiceCollectionExtension
{
    public static void AddTimeHttpClient<C>(this IServiceCollection services) where C : class
    {
        services.AddHttpClient<C>(opt =>
        {
            opt.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("TimetableBot", "0.2"));
        }).ConfigurePrimaryHttpMessageHandler(opt =>
        {
            TimetableClientOptions options = opt.GetRequiredService<IOptions<TimetableClientOptions>>().Value;
            WebProxy? proxy = null;
            if (options is { Proxy: not null })
                proxy = new WebProxy(new Uri(options.Proxy));
            /*else
                logger.LogWarning("Proxy for time not set");*/
            if (proxy is { Address.UserInfo.Length: > 0 })
            {
                var auth = proxy.Address.UserInfo.Split(":");
                proxy.Credentials = new NetworkCredential(auth[0], auth[1]);
            }
            return new HttpClientHandler
            {
                UseProxy = proxy is { },
                Proxy = proxy
            };
        });
    }

    public static void AddMapper<T, TDto, TModel>(this IServiceCollection collection) where T : class, IMapper<TDto, TModel>
    {
        collection.AddTransient<IMapper<TDto, TModel>, T>();
    }
}