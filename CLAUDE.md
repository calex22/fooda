# Fooda

Personal backend for recipes, meal plans and grocery prices (Danish chains). Full design: `docs/design.md`. Decisions and their reasoning: `docs/adr/` (one ADR per decision).

## Stack
.NET 11 · Native AOT · AWS Lambda `provided.al2023` **arm64** · API Gateway HTTP API · DynamoDB (single table) ·
Terraform · GitHub Actions (OIDC to AWS) · region `eu-north-1`. Public repo – never commit secrets, account ids or `*.tfvars` with real values.

## Architecture rules (DDD + ports and adapters)
- `Fooda.Domain` references **nothing** (no AWS, no ASP.NET, no JSON attributes).
- `Fooda.Application` references only Domain. Ports (repository/clock/id interfaces) live here.
- Adapters (`Fooda.Adapters.*`) reference Application (+ Domain). Adapters never reference each other.
- Driving adapters (Http, Mcp) only call use cases – never repositories or aggregates directly.
- `Fooda.Host.Lambda` is the only composition root.
- Bounded contexts (Cookbook, Catalog, Household, Planning) reference each other **by id only**.
- Domain errors are returned, not thrown: `Result<T>` is a C# 15 union `(T, Error)`, and `Error` is a union of
  `ValidationError | NotFoundError | ConflictError`. Consume with exhaustive `switch` (missing case = CS8509 error).
- Time: inject the built-in `TimeProvider` (`FakeTimeProvider` in tests). No custom clock interfaces.
- These rules are enforced by `tests/Fooda.ArchitectureTests` – don't weaken those tests to make code compile.

## Code conventions
- Extension methods use C# 14 extension blocks (`extension(IServiceCollection services) { public void AddX() … }`)
  and live in an `Extensions/` folder per project (`<Project>.Extensions` namespace), one static `*Extensions`
  class per extended type. Exception: a feature's `Map<Feature>()` stays in its `*Endpoints` class next to its handlers.
- Methods return `void` unless a caller actually uses the return value. No "fluent" `return this`/`return builder`
  (e.g. `Map*`/`Add*` extension methods) just in case someone might chain – add a return type when a real caller needs it.

## Logging
- Serilog via `ILogger<T>` (Microsoft.Extensions.Logging abstractions in code; Serilog is configured only in the
  host, `Logging.cs`). Configuration is in code – no `Serilog.Settings.Configuration`/`Serilog.AspNetCore` (AOT).
- Message templates with named scalar properties (`"Recipe {RecipeId} created"`); no `{@Object}` destructuring
  of complex types (reflection) and never log tokens, passwords or emails.

## Tests
- xUnit + **Shouldly** for assertions (`x.ShouldBe(y)`, no `Assert.*`) + **NSubstitute** for test doubles of ports.
- Prefer real objects and the InMemory adapter over substitutes; substitute ports at the boundary under test.
- Names: `Behaviour_in_plain_words` (underscores allowed in tests).

## HTTP adapter conventions (minimal APIs – MVC controllers are not AOT-compatible)
- Folders by role, not by feature:
  - `Endpoints/` – one static `<Feature>Endpoints` class per feature (routes + handlers).
  - `Contracts/<Feature>/` – request/response DTOs, one type per file (`Contracts/Recipes/RecipeResponse.cs`);
    types shared across features (e.g. paging) at the `Contracts/` root. This is the public API and the source of
    the OpenAPI document.
    `FoodaHttpJsonContext` lives here and lists every contract type.
  - `Authentication/` – the `ICurrentUser` implementation (claims).
  - `Extensions/` – registration/mapping entry points and `ToProblem()`.
- Each `*Endpoints` class:
  `extension(RouteGroupBuilder v1) { public void Map<Feature>() … }` + named private handler methods (no inline lambdas),
  wired up in `Extensions/EndpointRouteBuilderExtensions.MapFoodaHttp()`.
- Handlers inject the use case per method and return typed results (`Results<Ok<T>, NotFound<ProblemDetails>>`),
  switching over `Result<T>`; `Error` maps to 400/404/409 problem details in one shared place.
- Contracts use primitives (`Guid`, `string`, `decimal`) – never domain types; endpoints map between them.

## Native AOT rules
- `System.Text.Json` source generation only; register every DTO in the adapter's `JsonSerializerContext`.
- Low-level `AmazonDynamoDBClient` with hand-written mapping. Never `DynamoDBContext`.
- No reflection-based libraries in `src/` (MediatR, AutoMapper, assembly scanning). Register use cases explicitly.
- Strongly typed ids carry an explicit `JsonConverter`.
- AOT/trim warnings are errors – fix the cause, don't suppress.

## Host ↔ infra contract
- `src/Fooda.Host.Lambda` publishes with `PublishAot=true`, `AssemblyName=bootstrap`, RID `linux-arm64`.
- CI zips `bootstrap` into `lambda.zip`; Terraform deploys it (`terraform/lambda.tf`).
- Runtime env: `TABLE_NAME` (DynamoDB table), `AWS_REGION` (set by Lambda).
- Environments: `staging` and `prod`; resources are named `fooda-<env>-*`, state in `fooda/<env>.tfstate`.
- Health check: `GET /v1/health` → 200 (public). Everything else needs a Cognito access token; API Gateway
  rejects missing/invalid tokens with 401 before the Lambda runs.
- Current user: `ICurrentUser` (Application port) ← `ClaimsCurrentUser` (Http adapter) reads `sub` and the
  `hh-<uuid>` group from `cognito:groups`. Locally (Development) a fixed dev user is injected.

## Commands
```bash
dotnet format Fooda.slnx           # .editorconfig; CI runs --verify-no-changes
dotnet build -c Release            # AOT + style analyzers run here
dotnet test -c Release             # DynamoDB contract tests need DYNAMODB_ENDPOINT (DynamoDB Local)
docker run -d -p 8000:8000 amazon/dynamodb-local
docker build -f build/Dockerfile.aot -o out .   # local linux-arm64 AOT build → out/lambda.zip
terraform -chdir=terraform fmt -recursive
terraform -chdir=terraform init -backend-config=backend.hcl -backend-config="key=fooda/staging.tfstate"
terraform -chdir=terraform plan -var environment=staging
terraform -chdir=terraform/bootstrap init -backend-config=backend.hcl   # bootstrap state: bootstrap/terraform.tfstate
scripts/add-user.sh staging you@example.com [household-id]   # admin: create user + household group
TOKEN=$(scripts/get-token.sh you@example.com)                # staging access token (dev client)
```

## Architecture decisions
- A significant decision (technology, structure, API contract, security, infrastructure) gets a new ADR in
  `docs/adr/` from `template.md`, plus a row in `docs/adr/README.md`. Number = next free `NNNN`.
- Never rewrite an accepted ADR; supersede it with a new one and update the old one's status line only.

## Git
- Never set Claude as author or co-author: no `Co-Authored-By: Claude` trailer, no `--author` override.
- Work on branches, merge to `main` via PR.
- Merge to `main` → deploys to **staging**. A published GitHub **release** (not pre-release) → deploys to **prod**.
