using System.Net;
using System.Text.Json;
using SimpleERP.API.Models;
namespace SimpleERP.API.Middlewares;
public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    private readonly IWebHostEnvironment _env;
    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger, IWebHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Đã xảy ra lỗi hệ thống (Unhandled Exception): {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }
    private Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = exception switch
        {
            KeyNotFoundException => (int)HttpStatusCode.NotFound,
            UnauthorizedAccessException => (int)HttpStatusCode.Unauthorized,
            ArgumentException => (int)HttpStatusCode.BadRequest,
            _ => (int)HttpStatusCode.InternalServerError
        };
        string errorMessage;
        if (context.Response.StatusCode == 500)
        {
            errorMessage = _env.IsDevelopment()
                ? $"Lỗi nội bộ: {exception.Message} - {exception.InnerException?.Message}"
                : "Đã xảy ra lỗi hệ thống. Vui lòng thử lại sau.";
        }
        else
        {
            errorMessage = exception.Message;
        }
        var response = new ApiResponse<object>
        {
            Success = false,
            Message = errorMessage,
            Data = null
        };
        var jsonResponse = JsonSerializer.Serialize(response, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        return context.Response.WriteAsync(jsonResponse);
    }
}
