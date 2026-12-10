using System.Security.Claims;
using Fooda.Application.Identity;
using Fooda.Domain.Household;
using Fooda.Domain.SharedKernel;
using Microsoft.AspNetCore.Http;

namespace Fooda.Adapters.Http.Authentication;

/// <summary>
/// <see cref="ICurrentUser"/> from the request's claims. In Lambda, API Gateway's JWT authorizer has already
/// validated the Cognito access token and the hosting library maps its claims onto <c>HttpContext.User</c>.
/// </summary>
internal sealed class ClaimsCurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    public Result<CurrentUser> Get()
    {
        var user = httpContextAccessor.HttpContext?.User;
        var subject = user?.FindFirst("sub")?.Value ?? user?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (user?.Identity?.IsAuthenticated != true || !Guid.TryParse(subject, out var userId))
        {
            return Error.Unauthorized("auth.unauthenticated", "Sign-in required.");
        }

        var households = HouseholdGroups.Parse(user.FindAll("cognito:groups").Select(c => c.Value));
        return households switch
        {
            [var household] => new CurrentUser(new UserId(userId), household),
            [] => Error.Forbidden("auth.no_household", "The user isn't a member of a household."),
            _ => Error.Forbidden("auth.multiple_households", "The user is a member of more than one household."),
        };
    }
}