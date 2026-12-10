# ADR-0014: Use the built-in `TimeProvider`

- **Status:** Accepted
- **Date:** 2026-12-10

## Context
A custom `IClock` port duplicated what .NET already provides.

## Decision
Inject `TimeProvider` where time is needed; use `FakeTimeProvider` in tests. No custom clock interfaces.

## Consequences
- One less port; standard tooling for tests.
