# ADR-0001: Record architecture decisions

- **Status:** Accepted
- **Date:** 2026-12-10

## Context
Decisions were piling up in chat and in a table at the end of `docs/design.md`. Without the reasoning, later changes risk undoing a decision by accident.

## Decision
Every significant decision gets its own ADR in `docs/adr/`, numbered `NNNN-kebab-title.md`, using `template.md`. ADRs are immutable once accepted: to change a decision, write a new ADR and mark the old one `Superseded by ADR-NNNN`. `docs/adr/README.md` is the index.

## Consequences
- Design doc describes *what* the system is; ADRs explain *why*.
- Small conventions (formatting, naming) stay in `CLAUDE.md`, not ADRs.
