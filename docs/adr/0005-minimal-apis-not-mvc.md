# ADR-0005: Use minimal APIs, not MVC controllers

- **Status:** Accepted
- **Date:** 2026-12-10

## Context
Controllers were considered for structure. A test publish of a single `HealthController` with `PublishAot` on .NET 11 produced IL2026/IL3053 trim and AOT warnings from model binding, the JSON input formatter and application-part discovery.

## Decision
Use minimal APIs with the Request Delegate Generator. Get controller-like structure from one folder and one static `*Endpoints` class per feature, with named handler methods and typed results.

## Consequences
- Stays AOT-clean with warnings as errors.
- Typed results describe every response for the OpenAPI document (iOS client generation).
- Conventions are in `CLAUDE.md`.
