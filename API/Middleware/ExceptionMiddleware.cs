using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace API.Middleware;

// Wraps every request. Validation failures from ValidationBehavior become a 400 with the
// list of errors, in the same ProblemDetails format [ApiController] uses for its own 400s.
public class ExceptionMiddleware : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (ValidationException ex)
        {
            // Group the messages by property: { "Title": ["Title is required"], ... }
            var errors = ex.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

            var problem = new ValidationProblemDetails(errors)
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Validation failed",
            };

            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsJsonAsync(problem);
        }
    }
}
