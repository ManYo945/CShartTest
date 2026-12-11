using System.Net.Http.Json;
using System.Text.Json;
using HttpPractice;
using System.Diagnostics;

using HttpClient httpClient = new()
{
    BaseAddress =
        new Uri("https://jsonplaceholder.typicode.com/")
};

RemotePostClient postClient = new(httpClient);

using CancellationTokenSource source =
    new(TimeSpan.FromSeconds(10));

try
{
    Stopwatch stopwatch =
        Stopwatch.StartNew();

    int[] ids = [1, 2, 3, 4, 5];

    RemotePost?[] posts =
        await postClient.GetManyAsync(ids, source.Token);

    stopwatch.Stop();

    Console.WriteLine(
        $"耗時：{stopwatch.ElapsedMilliseconds} ms"
    );

    foreach (RemotePost? post in posts)
    {
        if (post != null)
        {
            Console.WriteLine($"{post.Id}｜{post.Title}");
        }
    }
}
catch (OperationCanceledException)
{
    Console.WriteLine("HTTP 要求已取消或等待逾時");
}
catch (JsonException exception)
{
    Console.WriteLine(
        $"JSON 解析失敗：{exception.Message}"
    );
}
catch (HttpRequestException exception)
{
    Console.WriteLine(
        $"HTTP 呼叫失敗：{exception.Message}"
    );
}