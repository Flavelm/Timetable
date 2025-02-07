using System.Net.Http.Headers;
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
                hookCtx.Database.Migrate();
            }
        }
        
        app.Run();
    }

    private static void ConfigureServices(IServiceCollection services, IHostApplicationBuilder builder)
    {
        services.AddAuthentication()
            .AddScheme<ApiKeyAuthenticationOptions, ApiKeyAuthenticationHandler>("ApiKey", 
                opt => opt.ApiKey = builder.Configuration["ApiKey"]);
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

        services.AddDistributedMemoryCache(); //TODO REDIS

        services.AddTransient<IChangeTrackerFactory, ChangeTrackerFactory>();
        services.AddTransient<IChangeTrackerReceiver, ClientReceiver>();
        
        services.AddSingleton<IChangeCollector, ChangeCollector>();
        
        services.AddHostedService<TimerTrigger>();

        services.AddHttpClient<ITimetableClient, TimetableClient>(hc =>
        {
            hc.Timeout = TimeSpan.FromSeconds(5);
            hc.BaseAddress = new Uri(builder.Configuration["Url"]);
            hc.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("TimetableHook", "0.1"));
            hc.DefaultRequestHeaders.ConnectionClose = false;
        }).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
        {
            MaxConnectionsPerServer = 16
        });
        services.AddHttpClient<IHookClient, HookClient>(hc =>
        {
            hc.Timeout = TimeSpan.FromSeconds(5);
            hc.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("TimetableHook", "0.1"));
            hc.DefaultRequestHeaders.ConnectionClose = false;
        });
    }
}
