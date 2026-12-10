# ADR-0015: Get Goma prices through Goma's MCP server, behind a price-source port

- **Status:** Accepted (implementation deferred)
- **Date:** 2026-12-10

## Context
Goma (goma.gg) has live Danish grocery prices and offers. Pricing recipes and meal plans needs those prices.
Goma exposes no documented REST API, only an MCP server (`https://mcp.goma.gg/mcp`) authenticated as the user (OAuth).

## Decision
Fooda will call Goma's MCP server itself when it prices recipes and meal plans. The Application layer gets a
driven port (`IPriceSource`: search/compare products and offers), implemented by a `Fooda.Adapters.Goma`
MCP-client adapter. Prices it returns are stored as `PriceObservation`s (`source = goma`, `observedAt`), next to
manually entered ones (`source = manual`).

Deferred: until the adapter exists, prices are entered manually or recorded by Claude (which can use Goma's MCP
server directly). The port is introduced together with the pricing work, not before.

## Consequences
- Pricing works without a human or Claude in the loop once the adapter exists.
- To resolve before implementing: how the backend holds Goma credentials (user OAuth tokens stored server-side,
  refresh handling), whether Goma's terms allow server-side use, MCP client support under Native AOT, rate limits
  and caching of results.
- The domain and pricing engine don't depend on Goma: tests use a fake `IPriceSource`.
