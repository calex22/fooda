# ADR-0009: Add Cognito authentication before any write endpoint

- **Status:** Accepted
- **Date:** 2026-12-10

## Context
The repository is public and the staging URL appears in public Actions logs. Recipe endpoints would let anyone write to the table.

## Decision
Implement Cognito (user pool per environment, JWT authorizer on the HTTP API, user → household mapping) as milestone 2, before recipes. Only `GET /v1/health` stays public.

## Consequences
- No period with unauthenticated writes, in any environment.
- Recipes move to milestone 3.
