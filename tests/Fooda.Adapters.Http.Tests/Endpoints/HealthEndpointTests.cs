using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Fooda.Adapters.Http.Tests.Endpoints;

public class HealthEndpointTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Get_health_returns_ok()
    {
        using var client = factory.CreateClient();

        using var response = await client.GetAsync(new Uri("/v1/health", UriKind.Relative));

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await response.Content.ReadAsStringAsync()).ShouldBe(/*lang=json,strict*/ """{"status":"ok"}""");
    }
}