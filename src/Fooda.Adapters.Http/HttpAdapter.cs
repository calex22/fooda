using Fooda.Adapters.Http.Health;
using Fooda.Adapters.Http.Identity;
using Fooda.Application.Identity;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace Fooda.Adapters.Http;

/// <summary>Driving adapter: HTTP endpoints under <c>/v1</c>, one <c>*Endpoints</c> class per feature folder.</summary>
public static class HttpAdapter
{
    public static void AddFoodaHttp(this IServiceCollection services)
    {
        services.ConfigureHttpJsonOptions(options =>
            options.SerializerOptions.TypeInfoResolverChain.Insert(0, FoodaHttpJsonContext.Default));
        services.AddProblemDetails();
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, ClaimsCurrentUser>();
    }

    public static void MapFoodaHttp(this IEndpointRouteBuilder app)
    {
        var v1 = app.MapGroup("/v1");
        v1.MapHealth();
        v1.MapMe();
    }
}