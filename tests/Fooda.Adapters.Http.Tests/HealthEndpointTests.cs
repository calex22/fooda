using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Fooda.Adapters.Http.Tests;

public class HealthEndpointTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Get_health_returns_ok()
    {
        using var client = factory.CreateClient();

        using var response = await client.GetAsync(new Uri("/v1/health", UriKind.Relative));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(/*lang=json,strict*/ """{"status":"ok"}""", await response.Content.ReadAsStringAsync());
    }
}