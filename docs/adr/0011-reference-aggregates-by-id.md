# ADR-0011: Requests reference other aggregates by id

- **Status:** Accepted
- **Date:** 2026-12-10

## Context
A recipe line points to an `Ingredient` aggregate. Clients could send ingredient names (server finds or creates) or ingredient ids.

## Decision
Requests reference other aggregates by id only. Ingredients are created explicitly via `POST /v1/ingredients`; a duplicate name returns 409 with the existing id. An unknown id in a request is a 400 validation error.

## Consequences
- Typos can't silently create duplicate ingredients.
- Clients (and Claude) need extra calls to look up or create ingredients before saving a recipe.
