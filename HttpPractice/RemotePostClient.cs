using System.Net.Http.Json;
using System.Text.Json;

namespace HttpPractice;

public class RemotePostClient(HttpClient httpClient)
{
    private readonly HttpClient _httpClient = httpClient;

    public async Task<RemotePost?> GetPostAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        using HttpResponseMessage response =
            await _httpClient.GetAsync(
                $"posts/{id}",
                cancellationToken
            );

        response.EnsureSuccessStatusCode();

        return await response.Content
            .ReadFromJsonAsync<RemotePost>(
                cancellationToken
            );
    }

    public async Task<RemotePost?[]> GetManyAsync(
        IEnumerable<int> ids,
        CancellationToken cancellationToken = default)
    {
        Task<RemotePost?>[] tasks = ids
            .Select(id => GetPostAsync(id, cancellationToken))
            .ToArray();

        return await Task.WhenAll(tasks);
    }
}