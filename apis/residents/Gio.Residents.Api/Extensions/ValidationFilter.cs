using FluentValidation;
using Microsoft.AspNetCore.Http;

namespace Gio.Residents.Api.Extensions;

/// <summary>
/// Minimal-API endpoint filter that validates the first argument of type
/// <typeparamref name="T"/> using its registered <see cref="IValidator{T}"/>,
/// returning a 400 ValidationProblem when invalid.
/// </summary>
public sealed class ValidationFilter<T> : IEndpointFilter
    where T : class
{
    private readonly IValidator<T> _validator;

    public ValidationFilter(IValidator<T> validator) => _validator = validator;

    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next)
    {
        var model = context.Arguments.OfType<T>().FirstOrDefault();
        if (model is not null)
        {
            var result = await _validator.ValidateAsync(model, context.HttpContext.RequestAborted);
            if (!result.IsValid)
            {
                return TypedResults.ValidationProblem(result.ToDictionary());
            }
        }

        return await next(context);
    }
}
