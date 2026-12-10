using System.Net;
using System.Security.Claims;
using Fooda.Adapters.Http.Contracts.Identity;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace Fooda.Adapters.Http.Tests.Endpoints;

public class MeEndpointTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private const string User = "8f1c2b7e-3a4d-4e5f-9a6b-7c8d9e0f1a2b";
    private const string Household = "0193f6c2-2222-7000-8000-000000000002";

    [Fact]
    public async Task Returns_the_user_and_household_from_the_token_claims()
    {
        using var client = ClientAs(User, $"[hh-{Household}]");

        var me = await client.GetFromJsonAsync<MeResponse>(new Uri("/v1/me", UriKind.Relative));

        me.ShouldBe(new MeResponse(Guid.Parse(User), Guid.Parse(Household)));
    }

    [Fact]
    public async Task Without_a_user_returns_401_problem_details()
    {
        using var client = ClientAs(subject: null, groups: null);

        using var response = await client.GetAsync(new Uri("/v1/me", UriKind.Relative));

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        response.Content.Headers.ContentType?.MediaType.ShouldBe("application/problem+json");
    }

    [Fact]
    public async Task A_subject_that_is_not_a_uuid_returns_401()
    {
        using var client = ClientAs("not-a-uuid", $"hh-{Household}");

        using var response = await client.GetAsync(new Uri("/v1/me", UriKind.Relative));

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Without_a_household_returns_403()
    {
        using var client = ClientAs(User, "admins");

        using var response = await client.GetAsync(new Uri("/v1/me", UriKind.Relative));

        response.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Development_uses_the_fixed_dev_user()
    {
        using var client = factory.WithWebHostBuilder(b => b.UseEnvironment("Development")).CreateClient();

        var me = await client.GetFromJsonAsync<MeResponse>(new Uri("/v1/me", UriKind.Relative));

        me.ShouldNotBeNull().UserId.ShouldBe(Guid.Parse("0193f000-0000-7000-8000-00000000d0e5"));
    }

    /// <summary>Simulates what the Lambda hosting library does with API Gateway's validated JWT claims.</summary>
    private HttpClient ClientAs(string? subject, string? groups) =>
        factory.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Production");
            builder.ConfigureTestServices(services =>
                services.AddSingleton<IStartupFilter>(new ClaimsStartupFilter(subject, groups)));
        }).CreateClient();

    private sealed class ClaimsStartupFilter(string? subject, string? groups) : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
        {
            app.Use((context, nextDelegate) =>
            {
                if (subject is not null)
                {
                    Claim[] claims = groups is null
                        ? [new Claim("sub", subject)]
                        : [new Claim("sub", subject), new Claim("cognito:groups", groups)];
                    context.User = new ClaimsPrincipal(new ClaimsIdentity(claims, "AuthorizerIdentity"));
                }

                return nextDelegate(context);
            });
            next(app);
        };
    }
}