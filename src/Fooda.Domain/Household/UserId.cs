namespace Fooda.Domain.Household;

/// <summary>The user's stable identity: the Cognito <c>sub</c>, which is always a UUID (also for federated sign-ins).</summary>
public readonly record struct UserId(Guid Value)
{
    public override string ToString() => Value.ToString();
}