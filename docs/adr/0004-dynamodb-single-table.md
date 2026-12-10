# ADR-0004: Store all aggregates in one DynamoDB table

- **Status:** Accepted
- **Date:** 2026-12-10

## Context
Data volume is tiny (hundreds of items per household) and access patterns are known: by household, by id, products by ingredient, price history by product. An always-on relational database would cost money every month.

## Decision
One on-demand DynamoDB table per environment with generic `PK`/`SK` keys and one GSI (`GSI1PK`/`GSI1SK`); key design in `docs/design.md`. Aggregates are stored whole; multi-aggregate writes use `TransactWriteItems`.

## Consequences
- Effectively free at this scale; point-in-time recovery and deletion protection on.
- New access patterns may need a new GSI.
- Mapping is hand-written (AOT, see ADR-0002).
