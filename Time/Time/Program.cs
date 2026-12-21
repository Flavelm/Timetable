using System.Text.Json.Serialization;
using Dto.Converters;
using Dto.Timetable;
using Time;
using Time.Client;
using Time.Model;
using Time.Model.Lesson;
using Time.Model.Mapper;
using Time.Options;
using Time.Service;
using Time.Service.JsEngine;
using Time.Service.LessonTimeService;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: false, reloadOnChange: true) ;

using var loggerFactory = LoggerFactory.Create(b => b.AddSimpleConsole(opt =>
{
    opt.IncludeScopes = true;
    opt.TimestampFormat = "HH:mm:ss ";
}));

var services = builder.Services;

services.AddOptions<TimeModelOptions>().BindConfiguration("TimeModelOptions");
services.AddOptions<TimetableClientOptions>().BindConfiguration("TimetableClientOptions");
services.AddOptions<LessonClientOptions>().BindConfiguration("LessonClientOptions");
services.AddOptions<CacheOptions>().BindConfiguration("CacheOptions");

services.AddMapper<LessonModelDtoMapper, LessonDto, LessonModel>();
services.AddMapper<LessonTimeDtoMapper, LessonTimeDto, LessonTime>();
services.AddMapper<LessonModelSourceDtoMapper, Dto.Source.LessonDto, LessonModel>();

services.AddTimeHttpClient<LessonClient>();
services.AddTimeHttpClient<ScriptClient>();

services.AddEnyimMemcached(builder.Configuration.GetSection("EnyimMemcached"));

services.AddSingleton<IEngineProvider, EnginePool>();
services.AddSingleton<IScriptProvider, CachedScriptProvider>();

services.AddSingleton<ILessonTimeService>(p => p.GetRequiredKeyedService<ILessonTimeService>("Cache"));
services.AddSingleton<ILessonTimeCache>(p => (ILessonTimeCache)p.GetRequiredKeyedService<ILessonTimeService>("Cache"));
services.AddKeyedSingleton<ILessonTimeService, CachedLessonTimeService>("Cache");
services.AddKeyedTransient<ILessonTimeService, PriorityLessonTimeService>("Priority");
services.AddKeyedTransient<ILessonTimeService, ScriptLessonTimeService>("Script");
services.AddKeyedSingleton<ILessonTimeService, AppOptionsLessonTimeService>("Local");

services.AddHostedService<PeriodicScriptUpdateService>();
services.AddHostedService<StartupTimeCache>();

services.AddControllers()
    .AddJsonOptions(opt =>
    {
        opt.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()); //Имеет смысл, в Dto в некоторых местах string
        opt.JsonSerializerOptions.Converters.Add(new LessonModelDtoMapper().GetConverter());
        opt.JsonSerializerOptions.Converters.Add(new LessonTimeDtoMapper().GetConverter());
    });
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
services.AddEndpointsApiExplorer();
services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
        
app.UseAuthorization();


app.MapControllers();

app.Run();
//TODO Добавить логирование в Seq
//TODO Уведомление за пару минут для пары, а почему бы и нет?
