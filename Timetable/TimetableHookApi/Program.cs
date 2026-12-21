using System.Net;
using System.Net.Http.Headers;
using Microsoft.EntityFrameworkCore;
using Dto.Backend;
using TimetableHookApi.Client;
using TimetableHookApi.Contexts;
using TimetableHookApi.Services;
using TimetableHookApi.Services.ChangeTracker;

namespace TimetableHookApi;

public class Program
{
    public static void Main(string[] args)
    {
        AppContext.SetSwitch("Microsoft.AspNetCore.Authentication.SuppressAutoDefaultScheme", true);
        
        var builder = WebApplication.CreateBuilder(args);
        
        builder.Configuration
            .AddJsonFile("appsettings.json")
            .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true)
            .AddJsonFile("appsettings.secrets.json", optional: true)
            .AddEnvironmentVariables();
        
        ConfigureServices(builder.Services, builder);
        
        builder.Services.AddSingleton<StatusReport>();

        builder.Logging.AddSimpleConsole(opt =>
        {
            opt.IncludeScopes = true;
            opt.TimestampFormat = "HH:mm:ss ";
        });

        var app = builder.Build();
        
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();
        
        StatusReport statusReport = app.Services.GetRequiredService<StatusReport>();

        AppDomain.CurrentDomain.UnhandledException += (obj, e) =>
        {
            statusReport.Report(BackendStatus.FatalException, e.ExceptionObject as Exception);
            Environment.Exit(127);
        };

        using (IServiceScope scope = app.Services.CreateScope())
        {
            using (HookContext hookCtx = scope.ServiceProvider.GetRequiredService<HookContext>())
                hookCtx.Database.EnsureCreated();
            using (LastReceiveContext lastReceiveContext = scope.ServiceProvider.GetRequiredService<LastReceiveContext>())
                lastReceiveContext.Database.EnsureCreated();
            using (DifferenceLogContext differenceLogContext = scope.ServiceProvider.GetRequiredService<DifferenceLogContext>())
                differenceLogContext.Database.EnsureCreated();
        }
        
        app.Run();
    }

    private static void ConfigureServices(IServiceCollection services, IHostApplicationBuilder builder)
    {
        services.AddAuthentication()
            .AddScheme<ApiKeyAuthenticationOptions, ApiKeyAuthenticationHandler>("ApiKey",
                opt => opt.ApiKey = builder.Configuration["ApiKey"] ??
                                    throw new ArgumentException("ApiKey must be set in appsettings.json"));
        services.AddAuthorization(opt =>
        {
            opt.AddPolicy("ApiToken",
                policy =>
                    policy.AddAuthenticationSchemes("ApiKey")
                        .RequireAuthenticatedUser());
        });

        void ConfigureDbContext(DbContextOptionsBuilder opt)
        {
            opt.UseNpgsql(builder.Configuration.GetConnectionString("Npgsql"));
            /*if (builder.Environment.IsDevelopment())
                opt.EnableSensitiveDataLogging();*/
        }

        services.AddDbContext<HookContext>(ConfigureDbContext);
        services.AddDbContext<LastReceiveContext>(ConfigureDbContext);
        services.AddDbContext<DifferenceLogContext>(ConfigureDbContext);

        services.AddControllers()
            .AddJsonOptions(o => new JsonSerializerOptionsHolder().AppendTo(o.JsonSerializerOptions));

        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();

        //services.AddDistributedMemoryCache();
        /*services.AddStackExchangeRedisCache(opt =>
        {
            opt.Configuration = builder.Configuration.GetConnectionString("Redis");
        });*/

        services.AddTransient<IChangeTrackerFactory, ChangeTrackerFactory>();
        services.AddTransient<IChangeTrackerReceiver, ClientReceiver>();
        services.AddScoped<IFilterPersistent, FilterDbPersistent>();
        services.AddTransient<ILog, LogDbPersistent>();

        services.AddSingleton<IJsonSerializerOptions, JsonSerializerOptionsHolder>();

        services.AddSingleton<IChangeCollector, ChangeCollector>();

        services.AddHostedService<TimerTrigger>();

        WebProxy? timetableProxy = null;
        if (builder.Configuration[$"Proxy:{nameof(TimetableClient)}"] is { } timetableProxyStr)
        {
            timetableProxy = new WebProxy(timetableProxyStr);
            if (timetableProxy is { Address.UserInfo.Length: > 0 })
            {
                var auth = timetableProxy.Address.UserInfo.Split(":");
                timetableProxy.Credentials = new NetworkCredential(auth[0], auth[1]);
            }
        }

        services.AddHttpClient<ITimetableClient, TimetableClient>(hc =>
        {
            hc.Timeout = TimeSpan.FromSeconds(45);
            hc.BaseAddress = new Uri(builder.Configuration["Url"] ??
                                     throw new ArgumentException("Url must be set in appsettings.json"));
            hc.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("TimetableHook", "0.1"));
            hc.DefaultRequestHeaders.ConnectionClose = false;
        }).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
        {
            UseProxy = timetableProxy is not null,
            Proxy = timetableProxy,
            MaxConnectionsPerServer = builder.Configuration.GetSection("MaxConnectionsPerServer").Get<int?>() ?? 16
        });

        WebProxy? hookProxy = null;
        if (builder.Configuration[$"Proxy:{nameof(HookClient)}"] is { } hookProxyStr)
        {
            hookProxy = new WebProxy(hookProxyStr);
            if (hookProxy is { Address.UserInfo.Length: > 0 })
            {
                var auth = hookProxy.Address.UserInfo.Split(":");
                hookProxy.Credentials = new NetworkCredential(auth[0], auth[1]);
            }
        }

        services.AddHttpClient<IHookClient, HookClient>(hc =>
        {
            hc.Timeout = TimeSpan.FromSeconds(45);
            hc.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("TimetableHook", "0.1"));
            hc.DefaultRequestHeaders.ConnectionClose = false;
        }).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
        {
            UseProxy = hookProxy is not null,
            Proxy = hookProxy,
            MaxConnectionsPerServer = builder.Configuration.GetSection("MaxConnectionsPerServer").Get<int?>() ?? 16
        });

        /*WebProxy? lessonProxy = null;
        if (builder.Configuration[$"Proxy:{nameof(LessonRepositoryClient)}"] is { } lessonProxyStr)
        {
            lessonProxy = new WebProxy(lessonProxyStr);
            if (lessonProxy is { Address.UserInfo.Length: > 0 })
            {
                var auth = lessonProxy.Address.UserInfo.Split(":");
                lessonProxy.Credentials = new NetworkCredential(auth[0], auth[1]);
            }
        }
        services.AddHttpClient<ILessonRepositoryClient, LessonRepositoryClient>(hc =>
        {
            hc.Timeout = TimeSpan.FromSeconds(45);
            hc.BaseAddress = new Uri(builder.Configuration["LessonRepository:Url"] ?? throw new ArgumentException("LessonRepository:Url must be set in appsettings.json"));
            hc.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("TimetableHook", "0.1"));
            hc.DefaultRequestHeaders.ConnectionClose = false;
        }).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
        {
            UseProxy = lessonProxy is not null,
            Proxy = lessonProxy,
            MaxConnectionsPerServer = builder.Configuration.GetSection("LessonRepository:MaxConnectionsPerServer").Get<int?>()
                ?? builder.Configuration.GetSection("MaxConnectionsPerServer").Get<int?>()
                ?? 16
        });*/
    }
}
