# ADR-0010: Optimistic concurrency with a `version` field in request bodies

- **Status:** Accepted
- **Date:** 2026-12-10

## Context
Two people (and Claude) can edit the same recipe or plan. Lost updates must be detected. Options were ETag/If-Match headers or a version in the body.

## Decision
Every aggregate carries a `Version`. Responses include `version`; `PUT` bodies must send the version they were based on; `DELETE` takes `?version=`. A mismatch returns 409 (`ConflictError`). DynamoDB writes are conditional on the version.

## Consequences
- Visible in the OpenAPI schema; simple for the Swift client and for MCP tools.
- Not standard HTTP caching semantics (no ETag support for intermediaries).
