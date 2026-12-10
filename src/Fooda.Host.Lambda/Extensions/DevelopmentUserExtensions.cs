using System.Security.Claims;

namespace Fooda.Host.Lambda.Extensions;

/// <summary>
/// Local runs have no API Gateway in front, so there is no validated token. In Development only,
/// requests without a user get a fixed dev user in a fixed household.
/// </summary>
internal static class DevelopmentUserExtensions
{
    public static readonly Guid Subject = new("0193f000-0000-7000-8000-00000000d0e5");
    public static readonly Guid Household = new("0193f000-0000-7000-8000-000000000001");

    extension(WebApplication app)
    {
        public void UseDevelopmentUser() =>
            app.Use((context, next) =>
            {
                if (context.User.Identity?.IsAuthenticated != true)
                {
                    context.User = new ClaimsPrincipal(new ClaimsIdentity(
                        [new Claim("sub", Subject.ToString()), new Claim("cognito:groups", $"hh-{Household}")],
                        authenticationType: "Development"));
                }

                return next(context);
            });
    }
}