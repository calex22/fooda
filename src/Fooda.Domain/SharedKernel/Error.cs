namespace Fooda.Domain.SharedKernel;

public sealed record ValidationError(string Code, string Message);

public sealed record NotFoundError(string Code, string Message);

public sealed record ConflictError(string Code, string Message);

/// <summary>
/// An expected domain/application failure. Returned inside a <see cref="Result{T}"/>, never thrown.
/// Driving adapters switch over the cases (e.g. HTTP 400/404/409); the compiler enforces exhaustiveness.
/// </summary>
public readonly union Error(ValidationError, NotFoundError, ConflictError)
{
    public static Error Validation(string code, string message) => new ValidationError(code, message);

    public static Error NotFound(string code, string message) => new NotFoundError(code, message);

    public static Error Conflict(string code, string message) => new ConflictError(code, message);
}