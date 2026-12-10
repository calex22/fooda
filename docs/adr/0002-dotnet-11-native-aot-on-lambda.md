# ADR-0002: Use .NET 11 Native AOT on Lambda `provided.al2023` arm64

- **Status:** Accepted
- **Date:** 2026-12-10

## Context
The backend serves two people plus an iOS app and Claude, so traffic is low and spiky; cold starts dominate latency. AWS ships managed .NET runtimes only for LTS releases, and .NET 11 is STS.

## Decision
Publish `Fooda.Host.Lambda` as a Native AOT binary named `bootstrap` for `linux-arm64` and run it on the OS-only `provided.al2023` runtime on Graviton (arm64).

## Consequences
- Measured on staging: ~150–170 ms init, 1–2 ms warm requests, ~39 MB memory.
- No reflection: source-generated JSON, low-level DynamoDB client, no MVC (see ADR-0005), no reflection-based libraries.
- AOT can't cross-compile from macOS: CI builds on an arm64 Linux runner; local builds need a Linux container.
- Moving to a newer .NET is a csproj change, not a runtime migration.
