# Architecture decision records

Why the system looks the way it does. One file per decision: `NNNN-kebab-title.md`, from [template.md](template.md).
Accepted ADRs aren't edited; a changed decision gets a new ADR that supersedes the old one.

| ADR | Decision | Status |
|---|---|---|
| [0001](0001-record-architecture-decisions.md) | Record architecture decisions | Accepted |
| [0002](0002-dotnet-11-native-aot-on-lambda.md) | Use .NET 11 Native AOT on Lambda `provided.al2023` arm64 | Accepted |
| [0003](0003-ddd-with-ports-and-adapters.md) | Structure the backend as DDD with ports and adapters | Accepted |
| [0004](0004-dynamodb-single-table.md) | Store all aggregates in one DynamoDB table | Accepted |
| [0005](0005-minimal-apis-not-mvc.md) | Use minimal APIs, not MVC controllers | Accepted |
| [0006](0006-result-and-error-as-unions.md) | Model `Result<T>` and `Error` as C# 15 unions | Accepted |
| [0007](0007-terraform-github-actions-oidc.md) | Deploy with Terraform and GitHub Actions using OIDC | Accepted |
| [0008](0008-immutable-oidc-subject.md) | Trust GitHub's immutable OIDC subject | Accepted |
| [0009](0009-authentication-before-write-endpoints.md) | Add Cognito authentication before any write endpoint | Accepted |
| [0010](0010-optimistic-concurrency-version-in-body.md) | Optimistic concurrency with a `version` field in request bodies | Accepted |
| [0011](0011-reference-aggregates-by-id.md) | Requests reference other aggregates by id | Accepted |
| [0012](0012-cursor-pagination-over-uuidv7.md) | Cursor pagination over UUIDv7 ids | Accepted |
| [0013](0013-inmemory-adapter-for-local-runs.md) | Run locally against an in-memory adapter for now | Accepted |
| [0014](0014-timeprovider-not-custom-clock.md) | Use the built-in `TimeProvider` | Accepted |
| [0015](0015-goma-price-source-via-mcp.md) | Get Goma prices through Goma's MCP server, behind a price-source port | Accepted (deferred) |
| [0016](0016-staging-dev-client-password-auth.md) | Staging-only dev client with username/password sign-in | Accepted |
| [0017](0017-household-membership-at-user-creation.md) | Assign users to their household when they are created | Accepted |
| [0018](0018-serilog-configured-in-code.md) | Log with Serilog, configured in code | Accepted |
