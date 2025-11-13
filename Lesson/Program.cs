using System.Text.Json.Serialization;
using Dto.Converters;
using Dto.Timetable;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Lesson.Contexts;
using Lesson.Mapper;
using Lesson.Model;
using Lesson.Model.Lesson;
using Lesson.Services;

//README
//Небольшой комментарий для будущего меня
//Сервис предоставляет только CRUD операции над основными моделями
//Так вот, по идее, урок собирается из его моделей
//Группа, Преподаватель, Предмет, etc,
//Но мне очень лень делать связи в БД и это не очень нужно.
//Ключевое слово "не очень нужно", модели тут рассматриваются как обёртки
//Вот так вот
//Дополню, кста оптимистичный параллелизм получается.
//Ранее был DifferenceList, который позволял уложиться в одну транзакцию.
//ВАЖНО: если writer'ов больше одного, то тебе ПРИЙДЁТСЯ переписывать сервис на эту транзакцию
//README END

//А, ну ещё и строка для драйвера БД.
// `"Npgsql": "Server=127.0.0.1:5432;Database=lesson;User Id=lesson;Password=password;Include Error Detail=true;"`

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

var services = builder.Services;

services.AddDbContext<LessonContext>(opt =>
{
    if (builder.Environment.IsProduction())
    {
        opt.UseNpgsql(builder.Configuration.GetConnectionString("Npgsql"));
    }
    if (builder.Environment.IsDevelopment())
    {
        opt.UseInMemoryDatabase("DB");
        opt.EnableSensitiveDataLogging();
    }
});

services.AddControllers(opt =>
    {
        opt.Filters.Add(new KeyNotFoundExceptionFilter());
    })
    .AddJsonOptions(opt =>
    {
        opt.JsonSerializerOptions.Converters.Add(new GroupMapper().GetConverter());
        opt.JsonSerializerOptions.Converters.Add(new LessonMapper().GetConverter());
        opt.JsonSerializerOptions.Converters.Add(new LessonTimeMapper().GetConverter());
        opt.JsonSerializerOptions.Converters.Add(new RoomMapper().GetConverter());
        opt.JsonSerializerOptions.Converters.Add(new TeacherMapper().GetConverter());
        opt.JsonSerializerOptions.Converters.Add(new WeekMapper().GetConverter());
        opt.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

services.AddEndpointsApiExplorer();
services.AddSwaggerGen();

services.AddScoped<IMapper<LessonDto, LessonModel>, LessonMapper>();
services.AddScoped<IMapper<LessonModel, LessonDto>, LessonMapper>();
services.AddScoped<IMapper<GroupDto, GroupModel>, GroupMapper>();
services.AddScoped<IMapper<GroupModel, GroupDto>, GroupMapper>();
services.AddScoped<IMapper<TeacherDto, TeacherModel>, TeacherMapper>();
services.AddScoped<IMapper<TeacherModel, TeacherDto>, TeacherMapper>();
services.AddScoped<IMapper<RoomDto, RoomModel>, RoomMapper>();
services.AddScoped<IMapper<RoomModel, RoomDto>, RoomMapper>();
services.AddScoped<IMapper<WeekDto, WeekModel>, WeekMapper>();
services.AddScoped<IMapper<WeekModel, WeekDto>, WeekMapper>();


//TODO Ты кучу дерьма написал по моему, одни и те же методы без базы
services.AddScoped<ILessonService, LessonService>();
services.AddScoped<IGroupService, GroupService>();
services.AddScoped<ITeacherService, TeacherService>(); 
services.AddScoped<IRoomService, RoomService>(); 
services.AddScoped<IWeekService, WeekService>(); 

var app = builder.Build();
    
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();

var sp = app.Services;

using (var scope = sp.CreateScope())
{
    var scopeSp = scope.ServiceProvider;
    await using var lessonCtx = scopeSp.GetRequiredService<LessonContext>();
    try { lessonCtx.Database.Migrate(); }
    catch (Exception e) 
    {
        app.Logger.LogInformation(e, "{} is already migrated", nameof(LessonContext));
    }
}

app.MapControllers();

app.Logger.LogInformation($"Application started at: {DateTime.Now}");

app.Run();