namespace Fooda.Domain.SharedKernel;

/// <summary>
/// Either a value or an <see cref="Error"/>. Both convert implicitly; consume with a switch:
/// <code>result switch { Recipe r => ..., Error e => ... }</code>
/// Don't use <c>Result&lt;Error&gt;</c> (ambiguous cases).
/// </summary>
public readonly union Result<T>(T, Error);