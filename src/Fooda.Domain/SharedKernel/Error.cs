namespace Fooda.Domain.SharedKernel;

public sealed record ValidationError(string Code, string Message);

public sealed record NotFoundError(string Code, string Message);

public sealed record ConflictError(string Code, string Message);

/// <summary>No authenticated caller.</summary>
public sealed record UnauthorizedError(string Code, string Message);

/// <summary>Authenticated, but not allowed (e.g. not a member of any household).</summary>
public sealed record ForbiddenError(string Code, string Message);

/// <summary>
/// An expected domain/application failure. Returned inside a <see cref="Result{T}"/>, never thrown.
/// Driving adapters switch over the cases (e.g. HTTP 400/401/403/404/409); the compiler enforces exhaustiveness.
/// </summary>
public readonly union Error(ValidationError, NotFoundError, ConflictError, UnauthorizedError, ForbiddenError)
{
    public static Error Validation(string code, string message) => new ValidationError(code, message);

    public static Error NotFound(string code, string message) => new NotFoundError(code, message);

    public static Error Conflict(string code, string message) => new ConflictError(code, message);

    public static Error Unauthorized(string code, string message) => new UnauthorizedError(code, message);

    public static Error Forbidden(string code, string message) => new ForbiddenError(code, message);
}