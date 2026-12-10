# ADR-0003: Structure the backend as DDD with ports and adapters

- **Status:** Accepted
- **Date:** 2026-12-10

## Context
The domain (recipes, ingredients, products, prices, pricing rules) is the valuable part and must be testable without AWS. The same behaviour is exposed through HTTP (iOS app) and MCP (Claude).

## Decision
Layers `Domain` → `Application` → `Adapters.*` → `Host.Lambda`. Domain references nothing; Application owns the ports; driving adapters (Http, Mcp) only call use cases; driven adapters (DynamoDb, InMemory) implement ports; the host is the only composition root. Bounded contexts (Cookbook, Catalog, Household, Planning) reference each other by id.

## Consequences
- The dependency rule is enforced by `tests/Fooda.ArchitectureTests`.
- HTTP and MCP behave identically because they share use cases.
- More projects and mapping code than a single-project API.
