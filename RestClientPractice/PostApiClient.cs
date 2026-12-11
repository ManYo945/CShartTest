using System.Net;
using System.Net.Http.Json;

namespace RestClientPractice;

public class PostApiClient
{
    private readonly HttpClient _client;

    public PostApiClient(HttpClient client)
    {
        _client = client;
    }

    public async Task<ApiResult<RemotePost>> GetAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        using HttpResponseMessage response =
            await _client.GetAsync(
                $"/posts/{id}",
                cancellationToken
            );

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return ApiResult<RemotePost>.Failure(
                response.StatusCode,
                $"找不到文章 {id}"
            );
        }

        if (!response.IsSuccessStatusCode)
        {
            return ApiResult<RemotePost>.Failure(
                response.StatusCode,
                $"取得文章失敗：{response.StatusCode}"
            );
        }

        RemotePost? post =
            await response.Content
                .ReadFromJsonAsync<RemotePost>(
                    cancellationToken
                );

        if (post is null)
        {
            return ApiResult<RemotePost>.Failure(
                response.StatusCode,
                "Server 沒有回傳有效文章"
            );
        }

        return ApiResult<RemotePost>.Success(
            response.StatusCode,
            post
        );
    }

    public async Task<ApiResult<RemotePost>> CreateAsync(
        CreatePostRequest request,
        CancellationToken cancellationToken = default)
    {
        using HttpResponseMessage response =
            await _client.PostAsJsonAsync(
                "/posts",
                request,
                cancellationToken
            );

        if (!response.IsSuccessStatusCode)
        {
            return ApiResult<RemotePost>.Failure(
                response.StatusCode,
                $"新增文章失敗：{response.StatusCode}"
            );
        }

        RemotePost? createdPost =
            await response.Content
                .ReadFromJsonAsync<RemotePost>(
                    cancellationToken
                );

        if (createdPost is null)
        {
            return ApiResult<RemotePost>.Failure(
                response.StatusCode,
                "Server 沒有回傳新增結果"
            );
        }

        return ApiResult<RemotePost>.Success(
            response.StatusCode,
            createdPost
        );
    }

    public async Task<ApiResult<bool>> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        using HttpResponseMessage response =
            await _client.DeleteAsync(
                $"/posts/{id}",
                cancellationToken
            );

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return ApiResult<bool>.Failure(
                response.StatusCode,
                $"找不到文章 {id}"
            );
        }

        if (!response.IsSuccessStatusCode)
        {
            return ApiResult<bool>.Failure(
                response.StatusCode,
                $"刪除文章失敗：{response.StatusCode}"
            );
        }

        return ApiResult<bool>.Success(
            response.StatusCode,
            true
        );
    }
}