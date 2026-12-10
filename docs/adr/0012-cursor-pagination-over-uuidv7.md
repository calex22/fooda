# ADR-0012: Cursor pagination over UUIDv7 ids

- **Status:** Accepted
- **Date:** 2026-12-10

## Context
List endpoints need stable paging that maps to an efficient DynamoDB query; offset paging would need scans. Filters will come later.

## Decision
Ids are UUIDv7 (`Guid.CreateVersion7()`), so id order is creation order and their strings sort lexicographically by time. Lists accept `limit` (default 50, max 100) and `cursor` (the last id seen) and return `{ items, nextCursor }` (null on the last page). Filters are query parameters on the same endpoint; a cursor is only valid with the same filters. DynamoDB: `SK > <ENTITY>#<cursor>`.

## Consequences
- One `Query` per page, no scans, stable under inserts.
- Ordering is by creation time only; other sort orders would need a GSI or a different cursor.
- Ids reveal creation time (acceptable).
