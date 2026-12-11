using System.Net.Http.Headers;
using RestClientPractice;

using HttpClient httpClient = new()
{
    BaseAddress = new Uri(
        "https://jsonplaceholder.typicode.com"
    ),
    Timeout = TimeSpan.FromSeconds(10)
};

httpClient.DefaultRequestHeaders.Accept.Add(
    new MediaTypeWithQualityHeaderValue(
        "application/json"
    )
);

PostApiClient apiClient = new(httpClient);

while (true)
{
    Console.WriteLine();
    Console.WriteLine("=== REST Client ===");
    Console.WriteLine("1. 查詢文章");
    Console.WriteLine("2. 新增文章");
    Console.WriteLine("3. 刪除文章");
    Console.WriteLine("0. 離開");
    Console.Write("請選擇：");

    string? choice = Console.ReadLine();

    try
    {
        switch (choice)
        {
            case "1":
                await GetPostAsync(apiClient);
                break;

            case "2":
                await CreatePostAsync(apiClient);
                break;

            case "3":
                await DeletePostAsync(apiClient);
                break;

            case "0":
                return;

            default:
                Console.WriteLine("無效選項");
                break;
        }
    }
    catch (TaskCanceledException)
    {
        Console.WriteLine("Request 已取消或逾時");
    }
    catch (HttpRequestException exception)
    {
        Console.WriteLine(
            $"無法連線至 API：{exception.Message}"
        );
    }
}

static async Task GetPostAsync(
    PostApiClient apiClient)
{
    Console.Write("文章 ID：");
    string? input = Console.ReadLine();

    if (!int.TryParse(input, out int id) || id <= 0)
    {
        Console.WriteLine("ID 必須是正整數");
        return;
    }

    ApiResult<RemotePost> result =
        await apiClient.GetAsync(id);

    if (!result.IsSuccess)
    {
        PrintError(result);
        return;
    }

    RemotePost post = result.Data!;

    Console.WriteLine($"狀態碼：{result.StatusCode}");
    Console.WriteLine($"ID：{post.Id}");
    Console.WriteLine($"標題：{post.Title}");
    Console.WriteLine($"內容：{post.Body}");
}

static async Task CreatePostAsync(
    PostApiClient apiClient)
{
    Console.Write("標題：");
    string? title = Console.ReadLine();

    Console.Write("內容：");
    string? body = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(title) ||
        string.IsNullOrWhiteSpace(body))
    {
        Console.WriteLine("標題和內容不可為空");
        return;
    }

    CreatePostRequest request = new()
    {
        UserId = 1,
        Title = title.Trim(),
        Body = body.Trim()
    };

    ApiResult<RemotePost> result =
        await apiClient.CreateAsync(request);

    if (!result.IsSuccess)
    {
        PrintError(result);
        return;
    }

    RemotePost post = result.Data!;

    Console.WriteLine($"狀態碼：{result.StatusCode}");
    Console.WriteLine($"新增成功，ID：{post.Id}");
    Console.WriteLine($"標題：{post.Title}");
}

static async Task DeletePostAsync(
    PostApiClient apiClient)
{
    Console.Write("文章 ID：");
    string? input = Console.ReadLine();

    if (!int.TryParse(input, out int id) || id <= 0)
    {
        Console.WriteLine("ID 必須是正整數");
        return;
    }

    ApiResult<bool> result =
        await apiClient.DeleteAsync(id);

    if (!result.IsSuccess)
    {
        PrintError(result);
        return;
    }

    Console.WriteLine(
        $"刪除成功，狀態碼：{result.StatusCode}"
    );
}

static void PrintError<T>(ApiResult<T> result)
{
    Console.WriteLine(
        $"操作失敗：{(int)result.StatusCode} " +
        $"{result.StatusCode}"
    );

    Console.WriteLine(result.ErrorMessage);
}