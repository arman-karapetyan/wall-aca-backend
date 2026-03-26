namespace wall_aca_backend.Models;

public class ApiError
{
    public string Field { get; set; }
    public string Message { get; set; }
}

public class ApiResponse
{
    public bool Success { get; protected set; }
    public string? Message { get; protected set; }
    public List<ApiError>? Errors { get; protected set; }

    protected ApiResponse()
    {
    }

    public static ApiResponse Ok(string? message = null) => new()
    {
        Success = true,
        Message = message,
    };

    public static ApiResponse Fail(string? message = null, List<ApiError>? errors = null) =>
        new()
        {
            Success = false,
            Message = message,
            Errors = errors
        };
}

public class ApiResponse<T> : ApiResponse
{
    public T? Data { get; private set; }

    private ApiResponse()
    {
    }

    public static ApiResponse<T> Ok(T? data = default, string? message = null) => new()
    {
        Success = true,
        Message = message,
        Data = data
    };
}