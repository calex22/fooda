# ADR-0018: Log with Serilog, configured in code

- **Status:** Accepted
- **Date:** 2026-12-10

## Context
The service needs structured logs that CloudWatch Logs Insights can query. Serilog is the preferred logging
framework. Its usual setup (`Serilog.AspNetCore`, `ReadFrom.Configuration` via `Serilog.Settings.Configuration`)
binds configuration with reflection, which Native AOT doesn't support (ADR-0002).

## Decision
Use Serilog as the logging provider behind `Microsoft.Extensions.Logging`: packages `Serilog`,
`Serilog.Extensions.Hosting`, `Serilog.Sinks.Console`, `Serilog.Formatting.Compact`, configured in code in
`Fooda.Host.Lambda/Logging.cs`. In AWS, write rendered compact JSON (one object per line) to stdout; locally,
plain console text. Application code logs through `ILogger<T>` only.

## Consequences
- Structured JSON in CloudWatch without a log agent; queryable fields in Logs Insights.
- No `appsettings.json`-driven log levels: changes are code changes (environment variables could be added later).
- No `UseSerilogRequestLogging` (lives in `Serilog.AspNetCore`); API Gateway access logs cover requests, and a
  small request-logging middleware can be added if needed.
- No `{@Object}` destructuring of complex types.
