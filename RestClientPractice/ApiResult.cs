using System.Net;

namespace RestClientPractice;

public class ApiResult<T>
{
    public bool IsSuccess { get; init; }

    public HttpStatusCode StatusCode { get; init; }

    public T? Data { get; init; }

    public string? ErrorMessage { get; init; }

    public static ApiResult<T> Success(
        HttpStatusCode statusCode,
        T data)
    {
        return new ApiResult<T>
        {
            IsSuccess = true,
            StatusCode = statusCode,
            Data = data
        };
    }

    public static ApiResult<T> Failure(
        HttpStatusCode statusCode,
        string errorMessage)
    {
        return new ApiResult<T>
        {
            IsSuccess = false,
            StatusCode = statusCode,
            ErrorMessage = errorMessage
        };
    }
}