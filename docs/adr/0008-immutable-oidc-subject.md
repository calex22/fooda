# ADR-0008: Trust GitHub's immutable OIDC subject

- **Status:** Accepted
- **Date:** 2026-12-10

## Context
The first CI run couldn't assume the AWS roles: GitHub issues this repo's `sub` claim as `repo:calex22@2474806/fooda@1491582779:...` (owner and repo ids), not `repo:calex22/fooda:...`.

## Decision
Role trust policies match `<sub prefix>:pull_request` and `<sub prefix>:environment:<Staging|Production>`, with the prefix read from `gh api repos/<owner>/<repo>/actions/oidc/customization/sub`.

## Consequences
- A renamed repo, or a deleted and re-created repo with the same name, does not inherit AWS access.
- The prefix is a bootstrap input variable.
