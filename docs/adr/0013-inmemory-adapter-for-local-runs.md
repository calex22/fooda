# ADR-0013: Run locally against an in-memory adapter for now

- **Status:** Accepted
- **Date:** 2026-12-10

## Context
Docker isn't installed on the development Mac, so DynamoDB Local isn't available locally yet; CI has it as a service container.

## Decision
Add `Fooda.Adapters.InMemory` implementing the same ports. Local runs and fast tests use it; a shared repository contract test suite runs against InMemory and, in CI, DynamoDB Local.

## Consequences
- `dotnet run` works without extra tools.
- Contract tests keep the fake honest.
- Revisit when Docker/OrbStack is installed (always use DynamoDB Local locally).
