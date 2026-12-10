using Fooda.Adapters.Http.Authentication;
using Fooda.Adapters.Http.Contracts;
using Fooda.Application.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Fooda.Adapters.Http.Extensions;

public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>Registers the HTTP adapter: JSON contracts, problem details and the HTTP-backed ports.</summary>
        public void AddFoodaHttp()
        {
            services.ConfigureHttpJsonOptions(options =>
                options.SerializerOptions.TypeInfoResolverChain.Insert(0, FoodaHttpJsonContext.Default));
            services.AddProblemDetails();
            services.AddHttpContextAccessor();
            services.AddScoped<ICurrentUser, ClaimsCurrentUser>();
        }
    }
}