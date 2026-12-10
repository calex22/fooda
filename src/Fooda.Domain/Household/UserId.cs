namespace Fooda.Domain.Household;

/// <summary>The identity provider's stable subject (Cognito <c>sub</c>).</summary>
public readonly record struct UserId(string Value)
{
    public override string ToString() => Value;
}