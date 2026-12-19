using FluentValidation;
using MediatR;

namespace Application.Core;

// A MediatR pipeline behavior runs around every handler, like middleware for mediator.Send.
// This one looks for a validator for the request; if the request is invalid, the handler never runs.
public class ValidationBehavior<TRequest, TResponse>(IValidator<TRequest>? validator = null)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        // Queries and DeleteActivityCommand have no validator, so they go straight through.
        if (validator is null) return await next();

        var result = await validator.ValidateAsync(request, cancellationToken);

        // ExceptionMiddleware in the API turns this into a 400 response listing the errors.
        if (!result.IsValid) throw new ValidationException(result.Errors);

        return await next();
    }
}
