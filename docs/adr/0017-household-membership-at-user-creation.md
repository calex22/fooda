# ADR-0017: Assign users to their household when they are created

- **Status:** Accepted
- **Date:** 2026-12-10

## Context
Recipes, pantry and plans belong to a household. Membership could be created on first sign-in with a later invite flow, or assigned up front by an admin.

## Decision
Users are created by an admin (no self sign-up) and assigned to their household in the same step. The household is a Cognito group (`hh-<uuidv7>`), so the access token's `cognito:groups` claim carries it and the API resolves the household without a database lookup. A `Household` record in DynamoDB holds its metadata.

## Consequences
- No invite or join flow to build.
- Adding a person is an admin task (script), which fits a two-person system.
- One household per user; supporting several would need a household selector.
