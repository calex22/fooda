namespace Fooda.Domain.Household;

public readonly record struct HouseholdId(Guid Value)
{
    public override string ToString() => Value.ToString();
}