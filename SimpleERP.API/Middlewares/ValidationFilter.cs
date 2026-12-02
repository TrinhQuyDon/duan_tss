using System.ComponentModel.DataAnnotations;
using SimpleERP.API.Models;
namespace SimpleERP.API.Middlewares;
public class ValidationFilter<T> : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var argToValidate = context.Arguments.FirstOrDefault(a => a?.GetType() == typeof(T));
        if (argToValidate is null)
        {
            return await next(context);
        }
        var validationResults = new List<ValidationResult>();
        var validationContext = new ValidationContext(argToValidate);
        var isValid = Validator.TryValidateObject(argToValidate, validationContext, validationResults, true);
        if (!isValid)
        {
            var errors = validationResults.Select(r => r.ErrorMessage).ToList();
            var response = new ApiResponse<object>
            {
                Success = false,
                Message = "Dữ liệu đầu vào không hợp lệ",
                Data = errors
            };
            return Results.BadRequest(response);
        }
        return await next(context);
    }
}
