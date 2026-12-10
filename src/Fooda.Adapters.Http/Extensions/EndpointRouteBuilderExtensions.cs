using Fooda.Adapters.Http.Health;
using Fooda.Adapters.Http.Identity;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Fooda.Adapters.Http.Extensions;

public static class EndpointRouteBuilderExtensions
{
    extension(IEndpointRouteBuilder app)
    {
        /// <summary>Maps all endpoints under <c>/v1</c>, one <c>*Endpoints</c> class per feature folder.</summary>
        public void MapFoodaHttp()
        {
            var v1 = app.MapGroup("/v1");
            v1.MapHealth();
            v1.MapMe();
        }
    }
}