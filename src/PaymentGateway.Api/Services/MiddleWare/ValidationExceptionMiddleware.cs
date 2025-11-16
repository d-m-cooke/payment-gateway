using System.Text.Json;
using FluentValidation;

public class ValidationExceptionMiddleware
{
    private readonly RequestDelegate _next;
    public ValidationExceptionMiddleware(RequestDelegate next) => _next = next;

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException ex)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            context.Response.ContentType = "application/json";

            var errors = ex.Errors.Select(e => new { field = e.PropertyName, error = e.ErrorMessage });

            var payload = JsonSerializer.Serialize(new { message = "Validation failed", errors });
            await context.Response.WriteAsync(payload);
        }
    }
}