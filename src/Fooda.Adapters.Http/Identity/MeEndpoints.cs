using Fooda.Adapters.Http.Extensions;
using Fooda.Application.Identity;
using Fooda.Domain.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;

namespace Fooda.Adapters.Http.Identity;

internal static class MeEndpoints
{
    extension(RouteGroupBuilder v1)
    {
        public void MapMe() => v1.MapGet("/me", Get).WithName("GetMe").WithTags("Identity");
    }

    private static Results<Ok<MeResponse>, ProblemHttpResult> Get(GetMe useCase) => useCase.Handle() switch
    {
        CurrentUser user => TypedResults.Ok(new MeResponse(user.UserId.Value, user.HouseholdId.Value)),
        Error error => error.ToProblem(),
    };
}

public sealed record MeResponse(string UserId, Guid HouseholdId);