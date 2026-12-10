# ADR-0006: Model `Result<T>` and `Error` as C# 15 unions

- **Status:** Accepted
- **Date:** 2026-12-10

## Context
Expected failures (validation, not found, conflicts) must not be exceptions, and callers must handle every case. C# 15 on .NET 11 has union types with compiler-checked exhaustiveness.

## Decision
`public readonly union Result<T>(T, Error);` and `public readonly union Error(ValidationError, NotFoundError, ConflictError);` with static factories (`Error.NotFound(...)`). Consumers use `switch`; a missing case is error CS8509.

## Consequences
- No hand-written result class; values and errors convert implicitly.
- A concrete error record doesn't convert to `Result<T>` transitively: use the `Error.*` factories.
- Avoid `Result<Error>`.
- IDE0072 is disabled because it doesn't understand unions; the compiler check replaces it.
