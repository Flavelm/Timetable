using Microsoft.Extensions.Options;
using Time.Model.Lesson;
using Time.Options;

namespace Time.Client;

public class LessonClient(HttpClient client, IOptions<LessonClientOptions> options)
{
    public IAsyncEnumerable<LessonModel?> GetLessonsAsync(CancellationToken cancellationToken = default)
    {
        if (options.Value.Enabled is false)
            throw new InvalidOperationException("Client disabled");
        
        if (!client.DefaultRequestHeaders.Contains("ApiKey"))
            client.DefaultRequestHeaders.Add("ApiKey", options.Value.ApiKey);

        var lessons = 
            client.GetFromJsonAsAsyncEnumerable<LessonModel>(
                options.Value.LessonUrl, 
                cancellationToken);
        return lessons;
    }
}