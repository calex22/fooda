# ADR-0015: Don't call Goma from the backend

- **Status:** Accepted
- **Date:** 2026-12-10

## Context
Goma (goma.gg) has live Danish grocery prices but only exposes an MCP endpoint authenticated as the user; there is no documented server API.

## Decision
Fooda stores what Goma can't (recipes, ingredient↔product links, manual prices, pantry, rules). Claude orchestrates: it reads prices from Goma and records them in Fooda through Fooda's own MCP endpoint.

## Consequences
- No scraping or impersonation from AWS.
- Prices are only as fresh as the last time Claude recorded them; observations carry `observedAt` so staleness is visible.
- A future `IPriceSource` adapter remains possible if Goma offers server access.
