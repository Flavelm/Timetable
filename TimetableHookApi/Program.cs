using System.Net.Http.Headers;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TimetableDto.Backend;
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
            {
                hookCtx.Database.EnsureCreated();
                try
                {
                    hookCtx.Database.Migrate();
                }
                catch (SqliteException) { /*ignored*/ }

            }
        }
        
        app.Run();
    }

    private static void ConfigureServices(IServiceCollection services, IHostApplicationBuilder builder)
    {
        services.AddAuthentication()
            .AddScheme<ApiKeyAuthenticationOptions, ApiKeyAuthenticationHandler>("ApiKey", 
                opt => opt.ApiKey = builder.Configuration["ApiKey"] ?? throw new ArgumentException("ApiKey must be set in appsettings.json"));
        services.AddAuthorization(opt =>
        {
            opt.AddPolicy("ApiToken",
                policy =>
                    policy.AddAuthenticationSchemes("ApiKey")
                        .RequireAuthenticatedUser());
        });
        
        services.AddDbContext<HookContext>(opt =>
        {
            if (builder.Environment.IsDevelopment())
                opt.UseSqlite(builder.Configuration.GetConnectionString("Sqlite"));
            if (builder.Environment.IsProduction())
                opt.UseNpgsql(builder.Configuration.GetConnectionString("Npgsql"));
        });
        
        services.AddControllers();
        
        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();

        //services.AddDistributedMemoryCache();
        services.AddStackExchangeRedisCache(opt =>
        {
            opt.Configuration = builder.Configuration.GetConnectionString("Redis");
        });

        services.AddTransient<IChangeTrackerFactory, ChangeTrackerFactory>();
        services.AddTransient<IChangeTrackerReceiver, ClientReceiver>();
        
        services.AddSingleton<IChangeCollector, ChangeCollector>();
        
        services.AddHostedService<TimerTrigger>();

        services.AddHttpClient<ITimetableClient, TimetableClient>(hc =>
        {
            hc.Timeout = TimeSpan.FromSeconds(45);
            hc.BaseAddress = new Uri(builder.Configuration["Url"] ?? throw new ArgumentException("Url must be set in appsettings.json"));
            hc.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("TimetableHook", "0.1"));
            hc.DefaultRequestHeaders.ConnectionClose = false;
        }).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
        {
            MaxConnectionsPerServer = builder.Configuration.GetSection("MaxConnectionsPerServer").Get<int?>() ?? 16
        });
        services.AddHttpClient<IHookClient, HookClient>(hc =>
        {
            hc.Timeout = TimeSpan.FromSeconds(45);
            hc.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("TimetableHook", "0.1"));
            hc.DefaultRequestHeaders.ConnectionClose = false;
        });
    }
}
