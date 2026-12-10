using System.Reflection;

namespace Fooda.ArchitectureTests;

/// <summary>
/// Enforces the ports-and-adapters dependency rule on the compiled assemblies (see CLAUDE.md).
/// Add new projects to <see cref="Adapters"/> when they are created.
/// </summary>
public class DependencyRuleTests
{
    private static readonly Assembly Domain = typeof(Domain.SharedKernel.Error).Assembly;
    private static readonly Assembly Application = Assembly.Load("Fooda.Application");

    public static TheoryData<string> Adapters =>
    [
        typeof(Adapters.DynamoDb.DynamoDbSettings).Assembly.GetName().Name!,
        typeof(Adapters.Http.HttpAdapter).Assembly.GetName().Name!,
    ];

    private static readonly string[] Infrastructure = ["AWSSDK", "Amazon.", "Microsoft.AspNetCore", "System.Text.Json"];

    private static bool IsInfrastructure(string reference) =>
        Infrastructure.Any(i => reference.StartsWith(i, StringComparison.Ordinal));

    private static string[] References(Assembly assembly) =>
        [.. assembly.GetReferencedAssemblies().Select(r => r.Name!)];

    [Fact]
    public void Domain_depends_on_nothing_from_fooda_or_infrastructure()
    {
        var refs = References(Domain);

        Assert.DoesNotContain(refs, r => r.StartsWith("Fooda.", StringComparison.Ordinal));
        Assert.DoesNotContain(refs, IsInfrastructure);
    }

    [Fact]
    public void Application_depends_only_on_domain()
    {
        var refs = References(Application);

        Assert.All(refs.Where(r => r.StartsWith("Fooda.", StringComparison.Ordinal)), r => Assert.Equal("Fooda.Domain", r));
        Assert.DoesNotContain(refs, IsInfrastructure);
    }

    [Theory]
    [MemberData(nameof(Adapters))]
    public void Adapters_do_not_depend_on_other_adapters_or_the_host(string adapter)
    {
        var refs = References(Assembly.Load(adapter));

        Assert.DoesNotContain(refs, r => r.StartsWith("Fooda.Adapters.", StringComparison.Ordinal) && r != adapter);
        Assert.DoesNotContain("bootstrap", refs);
    }
}