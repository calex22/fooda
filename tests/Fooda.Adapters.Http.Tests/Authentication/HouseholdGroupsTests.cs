using Fooda.Adapters.Http.Authentication;

namespace Fooda.Adapters.Http.Tests.Authentication;

public class HouseholdGroupsTests
{
    private const string Id = "0193f6c2-1111-7000-8000-000000000001";

    [Theory]
    [InlineData($"hh-{Id}")]
    [InlineData($"[hh-{Id}]")]
    [InlineData($"[admins hh-{Id}]")]
    [InlineData($"[\"admins\",\"hh-{Id}\"]")]
    public void Parses_the_household_from_every_claim_format(string claim)
    {
        var households = HouseholdGroups.Parse([claim]);

        households.ShouldHaveSingleItem().Value.ShouldBe(Guid.Parse(Id));
    }

    [Theory]
    [InlineData("admins")]
    [InlineData("hh-not-a-guid")]
    [InlineData("[]")]
    public void Ignores_groups_that_are_not_households(string claim) => HouseholdGroups.Parse([claim]).ShouldBeEmpty();

    [Fact]
    public void Same_household_twice_counts_once() =>
        HouseholdGroups.Parse([$"hh-{Id}", $"[hh-{Id}]"]).ShouldHaveSingleItem();
}