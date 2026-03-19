namespace wall_aca_backend.Models;

public class ApiError
{
    public string Field { get; set; }
    public string Message { get; set; }
}

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public T? Data { get; set; }
    public List<ApiError>? Errors { get; set; }

    private ApiResponse()
    {
    }

    public static ApiResponse<T> Ok(T data, string? message = null) => new()
    {
        Success = true,
        Message = message,
        Data = data
    };

    public static ApiResponse<T> Fail(string? message = null, List<ApiError>? errors = null) =>
        new()
        {
            Success = false,
            Message = message,
            Errors = errors
        };
}