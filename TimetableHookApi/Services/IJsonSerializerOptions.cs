using System.Text.Json;

namespace TimetableHookApi.Services;

public interface IJsonSerializerOptions
{
    //ToDo Всё же стоит потом, когда-нибудь разделить конвертеры на базу данных и сеть 
    public JsonSerializerOptions Options { get; }

    public void AppendTo(JsonSerializerOptions options);
}