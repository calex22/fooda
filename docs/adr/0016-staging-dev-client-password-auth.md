# ADR-0016: Staging-only dev client with username/password sign-in

- **Status:** Accepted
- **Date:** 2026-12-10

## Context
Until the iOS app exists there is no browser-based sign-in flow, but the API needs tokens for manual testing.

## Decision
The Staging user pool gets an extra app client `dev` with `ALLOW_USER_PASSWORD_AUTH`, so `aws cognito-idp initiate-auth` returns tokens directly. Production never gets this client; its clients only allow authorization code + PKCE (managed login).

## Consequences
- Manual testing works from a terminal with no extra tooling.
- Password auth sends the password to Cognito directly (TLS) instead of SRP; acceptable for a staging test client.
- Remove or keep the client when the iOS app's PKCE flow exists; decide then.
