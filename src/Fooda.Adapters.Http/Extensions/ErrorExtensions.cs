using Fooda.Domain.SharedKernel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Fooda.Adapters.Http.Extensions;

/// <summary>The single mapping from <see cref="Error"/> to RFC 9457 problem details.</summary>
internal static class ErrorExtensions
{
    extension(Error error)
    {
        public ProblemHttpResult ToProblem() => error switch
        {
            ValidationError e => Problem(StatusCodes.Status400BadRequest, e.Code, e.Message),
            UnauthorizedError e => Problem(StatusCodes.Status401Unauthorized, e.Code, e.Message),
            ForbiddenError e => Problem(StatusCodes.Status403Forbidden, e.Code, e.Message),
            NotFoundError e => Problem(StatusCodes.Status404NotFound, e.Code, e.Message),
            ConflictError e => Problem(StatusCodes.Status409Conflict, e.Code, e.Message),
        };
    }

    private static ProblemHttpResult Problem(int status, string code, string message) =>
        TypedResults.Problem(statusCode: status, title: message, type: code);
}