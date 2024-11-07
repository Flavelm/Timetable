using System.Net.Http.Headers;
using Microsoft.EntityFrameworkCore;
using TimetableDto.Backend;
using TimetableHookApi.Client;
using TimetableHookApi.Collector;
using TimetableHookApi.Contexts;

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
            Console.WriteLine("Exception report");
            statusReport.Report(BackendStatus.FatalException, e.ExceptionObject);
            Environment.Exit(127);
        };
        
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
                opt.UseMySql(
                    builder.Configuration.GetConnectionString("MariaDb"),
                    new MariaDbServerVersion(new Version(10, 5, 4))
                );
        });
        
        services.AddControllers();
        
        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();

        services.AddSingleton<ChangeCollector>();
        services.AddSingleton<IChangeCollector>(sp => sp.GetRequiredService<ChangeCollector>());
        services.AddSingleton<IChangeNotifier>(sp => sp.GetRequiredService<ChangeCollector>());

        services.AddSingleton<ITimetableClient>(sp => sp.GetRequiredService<TimetableClient>());
        services.AddSingleton<IHookClient>(sp => sp.GetRequiredService<HookClient>());
        
        services.AddHostedService<TimerTrigger>();
        
        services.AddHttpClient<TimetableClient>(hc =>
        {
            hc.Timeout = TimeSpan.FromSeconds(5);
            hc.BaseAddress = new Uri(builder.Configuration["Url"]);
            hc.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("TimetableHook", "0.1"));
            hc.DefaultRequestHeaders.ConnectionClose = false;
        });
        services.AddHttpClient<HookClient>(hc =>
        {
            hc.Timeout = TimeSpan.FromSeconds(5);
            hc.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("TimetableHook", "0.1"));
            hc.DefaultRequestHeaders.ConnectionClose = false;
        });
    }
}
