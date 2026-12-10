using Fooda.Domain.Household;

namespace Fooda.Adapters.Http.Authentication;

/// <summary>
/// Households are Cognito groups named <c>hh-&lt;uuid&gt;</c> (ADR-0017). Depending on the source, the
/// <c>cognito:groups</c> claim arrives as one claim per group, as API Gateway's flattened <c>[a b]</c>
/// form, or as a JSON array string.
/// </summary>
internal static class HouseholdGroups
{
    public const string Prefix = "hh-";

    private static readonly char[] Separators = [' ', ',', '[', ']', '"'];

    public static HouseholdId[] Parse(IEnumerable<string> claimValues) =>
    [
        .. claimValues
            .SelectMany(v => v.Split(Separators, StringSplitOptions.RemoveEmptyEntries))
            .Where(g => g.StartsWith(Prefix, StringComparison.Ordinal))
            .Select(g => Guid.TryParse(g.AsSpan(Prefix.Length), out var id) ? id : (Guid?)null)
            .OfType<Guid>()
            .Distinct()
            .Select(id => new HouseholdId(id)),
    ];
}