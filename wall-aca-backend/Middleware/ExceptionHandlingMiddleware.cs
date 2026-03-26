using System.Net;
using wall_aca_backend.Models;

namespace wall_aca_backend.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "An unhandled exception occurred.");
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";
            var response = ApiResponse.Fail("An unexpected error occurred.", new List<ApiError>
            {
                new ApiError()
                {
                    Field = "Unknown",
                    Message = e.Message
                }
            });
            await context.Response.WriteAsJsonAsync(response);
        }
    }
}