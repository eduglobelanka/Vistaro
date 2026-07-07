namespace Vistro.Application.Common;

public sealed record ApiResponse<T>(
    bool Succeeded,
    string Message,
    T? Data,
    IReadOnlyCollection<string> Errors)
{
    public static ApiResponse<T> Success(T data, string message = "Request completed successfully.")
    {
        return new ApiResponse<T>(true, message, data, []);
    }

    public static ApiResponse<T> Failure(string message, IReadOnlyCollection<string>? errors = null)
    {
        return new ApiResponse<T>(false, message, default, errors ?? []);
    }
}
