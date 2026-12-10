using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;

namespace Fooda.Adapters.Http.Health;

internal static class HealthEndpoints
{
    extension(RouteGroupBuilder v1)
    {
        public void MapHealth() => v1.MapGet("/health", Get).WithName("Health").WithTags("Health");
    }

    private static Ok<HealthResponse> Get() => TypedResults.Ok(new HealthResponse("ok"));
}

public sealed record HealthResponse(string Status);