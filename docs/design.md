# Fooda – backend design (v1)

Personal service for recipes, meal plans and grocery cost across Danish chains.
Goma (goma.gg) is the source of live prices; Fooda stores what Goma can't:
own recipes, ingredient→product links, manual prices, pantry and household rules.

## Goals
- Keep recipes with structured ingredients (amount + unit).
- Price a recipe / meal plan per store, cheapest split, or single store, with a store preference for ties.
- Fill gaps with manually entered prices (dated, so staleness is visible).
- Subtract pantry ("already have") from shopping lists and cost.
- Be usable from Claude (MCP) now and from a native iOS app (Swift) later.

## Non-goals (v1)
- Calling Goma from the backend in the first milestones. It comes later through an `IPriceSource` port and a
  Goma MCP-client adapter (ADR-0015); until then prices are entered manually or recorded by Claude.
- Nutrition, receipts, multi-household sharing beyond one household.

## Stack
| Concern | Choice |
|---|---|
| Runtime | .NET 11, Native AOT, Lambda `provided.al2023`, **arm64** |
| API | ASP.NET Core minimal API (`CreateSlimBuilder`, Request Delegate Generator) hosted via `Amazon.Lambda.AspNetCoreServer.Hosting` |
| Entry | API Gateway **HTTP API** with Cognito JWT authorizer |
| Data | DynamoDB, single table, on-demand |
| Auth | Cognito user pool (iOS app later: Sign in with Apple / hosted UI via OIDC) |
| Contract | OpenAPI document generated at build (`Microsoft.AspNetCore.OpenApi`) → `swift-openapi-generator` for the iOS app |
| MCP | `ModelContextProtocol.AspNetCore` on `/mcp` (AOT compatibility to be verified – spike) |
| IaC | Terraform, S3 backend with native lockfile (`use_lockfile = true`) |
| Build | CI: native `dotnet publish -r linux-arm64` on a GitHub Actions arm64 runner. Local: same publish inside a `linux/arm64` container (AOT can't cross-compile from macOS) |
| CI/CD | GitHub Actions, AWS access via OIDC (no stored keys) – see below |

### AOT rules
- `System.Text.Json` source generation only; every DTO registered in a `JsonSerializerContext` per driving adapter.
- Low-level `AmazonDynamoDBClient` + hand-written mapping in the DynamoDB adapter. No `DynamoDBContext`.
- `<IsAotCompatible>true</IsAotCompatible>`, `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>` in `Directory.Build.props`.
- No reflection-based DI scanning, AutoMapper, MediatR. Use cases are plain classes registered explicitly.
- Strongly typed IDs get an explicit `JsonConverter` (attribute on the type) so source gen picks them up.

## Architecture: DDD + ports and adapters (hexagonal)
```
          driving adapters                         driven adapters
   ┌──────────────────────┐                  ┌───────────────────────────┐
   │ Http (minimal API)   │──┐            ┌──│ DynamoDb (repositories)   │
   │ Mcp (tools on /mcp)  │──┤            ├──│ InMemory (tests, local)   │
   └──────────────────────┘  │            │  │ SystemClock, IdGenerator  │
                             ▼            │  └───────────────────────────┘
                   ┌───────────────────┐  │
                   │   Application     │──┘  ports = interfaces owned by
                   │ use cases + ports │      Application (driven) and
                   └─────────┬─────────┘      use case API (driving)
                             ▼
                   ┌───────────────────┐
                   │      Domain       │  aggregates, value objects,
                   │  (no dependencies)│  domain services (pricing)
                   └───────────────────┘
```
Dependency rule: arrows point inwards. Domain references nothing; Application references Domain;
adapters reference Application; the Lambda host is the only composition root.

### Bounded contexts
One deployable, one domain project, contexts separated by namespace/folder (split into projects only if one grows).

| Context | Owns | Notes |
|---|---|---|
| **Cookbook** | `Recipe`, `Ingredient` | What we cook and what it needs. |
| **Catalog** | `Product`, `PriceHistory` | What can be bought where, and for how much. |
| **Household** | `Household`, `Pantry`, `Preferences` | Who we are, what we have, how we like to shop. |
| **Planning** | `MealPlan`, `ShoppingList` (read model) | What we eat when; produces the priced shopping list. |

Contexts reference each other **by id only** (`IngredientId`, `RecipeId`, `ProductId`), never by object.

### Aggregates and invariants
- **Recipe** (root) – `RecipeIngredient` entities inside. Invariants: servings > 0; quantities > 0;
  an ingredient appears once per group; title required. `Scale(servings)` returns requirements.
- **Ingredient** (root) – canonical name (unique per household), base unit, `UnitConversions`.
  Invariant: every conversion resolves to the base unit.
- **Product** (root) – store, external ref (Goma id, optional), name, pack `Quantity`, linked `IngredientId`.
  Holds `CurrentPrice` (latest observation). Invariant: pack unit convertible to the ingredient's base unit.
- **PriceHistory** – append-only observations per product (separate from `Product` so the aggregate stays small).
  `Product.RecordPrice(observation)` updates current price and raises `PriceRecorded`; the history is
  appended in the same transaction (DynamoDB `TransactWriteItems`).
- **Pantry** (root, one per household) – set of `PantryItem(IngredientId, Quantity?)`; null quantity = "have plenty".
- **Preferences** (root, one per household) – store preference order, tie margin (`Money`), stale-after days.
- **MealPlan** (root, per household + ISO week) – entries (day, `RecipeId`, servings). Invariant: max one entry per day/meal slot.

### Value objects
`Quantity(decimal Amount, Unit Unit)`, `Unit` (g, kg, ml, l, dl, stk, spsk, tsk, fed …),
`Money(decimal Amount)` (DKK only, rounded to øre), `Store` (normalized chain name),
`ExternalProductRef(Source, Id)`, `PriceObservation(Money Price, Money? Normal, bool OnSale, DateOnly? ValidTo, PriceSource Source, DateTimeOffset ObservedAt)`,
strongly typed ids (`readonly record struct RecipeId(Guid Value)` …).

### Domain services
- **UnitConverter** – shared default table (spsk = 15 ml, tsk = 5 ml, dl = 100 ml, kg = 1000 g …) +
  per-ingredient overrides (`1 stk løg = 150 g`, `1 fed hvidløg = 5 g`, density for ml↔g).
- **BasketPricer** – pure function: requirements + pantry + products (with current prices) + preferences → `PricedBasket`.
  1. Sum requirements per ingredient (base unit), subtract pantry.
  2. Per ingredient per store: cheapest way to cover the amount (v1: N × best single pack; later: mixed packs).
  3. Mode `CheapestSplit` or `SingleStore(store)`; ties within the margin → preferred store.
  4. Lines carry product, quantity, cost, source, price age; plus `Missing` and `Stale` lists.

### Domain events (in-process only, v1)
`RecipeCreated`, `PriceRecorded`, `ProductLinked`, `PantryChanged`. Collected on the aggregate,
dispatched by the Application layer after a successful save. No bus in v1; the seam exists for later
(e.g. price alerts, notifying the iOS app).

### Application layer
- **Use cases** – one class per command/query, e.g. `CreateRecipe`, `LinkProduct`, `RecordPrice`,
  `SetPantryItem`, `CostMealPlan`, `ListMissingPrices`. Each takes a request record, returns a result type
  (`Result<T>` + `Error`; no exceptions for domain errors).
- **Driven ports** (interfaces in Application): `IRecipeRepository`, `IIngredientRepository`,
  `IProductRepository`, `IPantryRepository`, `IPreferencesRepository`, `IMealPlanRepository`,
  `ICurrentHousehold`, `IUnitOfWork` (time: built-in `TimeProvider`; ids: `Guid.CreateVersion7()`) (wraps `TransactWriteItems`).
  Later (pricing work): `IPriceSource`, implemented by `Fooda.Adapters.Goma` calling Goma's MCP server (ADR-0015).
- **Driving ports** = the use cases themselves; HTTP and MCP adapters both call them, so behaviour is identical.
- Repositories load/save whole aggregates; optimistic concurrency via a `Version` attribute
  (conditional write, `ConcurrencyConflict` error on mismatch).

## Repo layout
```
fooda/
  .github/workflows/
    ci.yml             # PRs: build, test, AOT publish, terraform plan
    deploy.yml         # main: AOT publish → terraform apply
  Directory.Build.props
  Fooda.slnx
  src/
    Fooda.Domain/                 # Cookbook/ Catalog/ Household/ Planning/ SharedKernel/
    Fooda.Application/            # use cases, ports, result/error types
    Fooda.Adapters.DynamoDb/      # driven: repositories, mapping, unit of work
    Fooda.Adapters.InMemory/      # driven: test/local implementations of the same ports
    Fooda.Adapters.Http/          # driving: minimal API endpoints, DTOs, JsonSerializerContext
    Fooda.Adapters.Mcp/           # driving: MCP tools → use cases
    Fooda.Host.Lambda/            # composition root; AOT publish target (bootstrap)
  tests/
    Fooda.Domain.Tests/           # aggregates, UnitConverter, BasketPricer
    Fooda.Application.Tests/      # use cases against InMemory adapters
    Fooda.Adapters.DynamoDb.Tests/# repository contract tests vs DynamoDB Local
    Fooda.Adapters.Http.Tests/    # endpoint tests (WebApplicationFactory, InMemory adapters)
    Fooda.ArchitectureTests/      # dependency rule enforced (Domain refs nothing, etc.)
  terraform/
    bootstrap/         # state bucket, GitHub OIDC provider + roles (applied once)
    main.tf  dynamodb.tf  lambda.tf  apigw.tf  cognito.tf  outputs.tf  variables.tf
  build/
    Dockerfile.aot     # local linux/arm64 AOT publish → bootstrap binary → zip
  docs/
```
**Repository contract tests:** one abstract test suite per port, run against both InMemory and DynamoDb,
so the in-memory fakes can't drift from the real thing.

**Architecture tests:** reflection-based test libraries are fine here — tests don't run under AOT.

## DynamoDB adapter: single table `fooda`
| Aggregate / item | PK | SK |
|---|---|---|
| User → household | `USER#{sub}` | `PROFILE` |
| Preferences | `HH#{hid}` | `PREFS` |
| Pantry | `HH#{hid}` | `PANTRY` |
| Ingredient | `HH#{hid}` | `ING#{ingredientId}` |
| Ingredient name uniqueness | `HH#{hid}` | `INGNAME#{normalizedName}` |
| Recipe (ingredients embedded) | `HH#{hid}` | `RECIPE#{recipeId}` |
| Product (incl. current price) | `HH#{hid}` | `PROD#{productId}` |
| Products by ingredient (GSI1) | `GSI1PK = HH#{hid}#ING#{ingredientId}` | `GSI1SK = PROD#{store}#{productId}` |
| Price history | `HH#{hid}#PROD#{productId}` | `PRICE#{observedAt:o}` |
| Meal plan | `HH#{hid}` | `PLAN#{isoWeek}` |

Every aggregate item has `Version` for optimistic concurrency. Pantry is a single item (small set).

## API (v1)
All routes under `/v1` require a Cognito JWT (API Gateway authorizer), except `GET /v1/health`.
The household is resolved from the token's `sub`.

### Conventions
- **References by id.** Requests reference other aggregates by id, never by name
  (a recipe line carries `ingredientId`; unknown id → 400 validation error). Ingredients are created
  explicitly via `POST /ingredients`; a duplicate name → 409 with the existing id in the problem details.
- **Optimistic concurrency.** Every aggregate response includes `version`. `PUT` bodies must send the
  `version` they were based on; mismatch → 409 `ConflictError`. `DELETE` takes `?version=`.
- **Lists: cursor pagination over UUIDv7 ids.** Ids are UUIDv7, so id order = creation order.
  `GET /recipes?limit=50&cursor=<last id>` returns items with id > cursor, ascending:
  ```json
  { "items": [ ... ], "nextCursor": "0193f6c2-…" }   // nextCursor null on the last page
  ```
  `limit` default 50, max 100. Filters are query parameters on the same endpoint and are added as needed
  (none yet); the cursor is only valid with the same filters. DynamoDB: `Query PK = HH#{hid}`,
  `SK > RECIPE#{cursor}`, `begins_with` the entity prefix – UUIDv7 strings sort lexicographically by time.
- **Errors:** RFC 9457 problem details; `ValidationError` → 400, `NotFoundError` → 404, `ConflictError` → 409.

```
GET/POST        /recipes            GET/PUT/DELETE /recipes/{id}
GET/POST        /ingredients        GET/PUT        /ingredients/{id}
GET/POST        /products           POST           /products/{id}/prices
GET/PUT/DELETE  /pantry/{ingredientId}   GET /pantry
GET/PUT         /plans/{weekStart}
POST            /plans/{weekStart}/cost      { mode, stores[] } → priced shopping list
POST            /recipes/{id}/cost           { servings, mode, stores[] }
GET             /prices/missing              ingredients without any usable price
GET/PUT         /preferences
```
MCP tools on `/mcp` mirror the useful subset: `list_recipes`, `get_recipe`, `upsert_recipe`,
`record_price`, `link_product`, `set_pantry`, `cost_plan`, `missing_prices`.

## CI/CD (GitHub Actions)
**Environments:** `staging` and `prod`, fully separate: resources `fooda-<env>-*`, state `fooda/<env>.tfstate`,
one deploy role per environment.

| Trigger | Workflow | Result |
|---|---|---|
| Pull request to `main` | `ci.yml` | build, test, AOT publish, `terraform plan` against staging (job summary) |
| Merge / push to `main` | `staging.yml` | build → `terraform apply` to **staging** → smoke test |
| GitHub release published (not pre-release) | `production.yml` | build from the release tag → `terraform apply` to **prod** → smoke test |

Shared pieces: `build.yml` (reusable build/test/AOT publish → `lambda` artifact) and
`deploy.yml` (reusable apply + smoke test, input `environment`).

**AWS access:** GitHub OIDC provider + roles, created by `terraform/bootstrap` (applied locally; its state is in the
same bucket under `bootstrap/`, unreadable by the CI roles):
- `fooda-gha-plan` – `ReadOnlyAccess` + state read; trust: `<sub prefix>:pull_request`.
- `fooda-gha-deploy-staging` – trust: `<sub prefix>:environment:Staging`; may only touch `fooda-staging*`.
- `fooda-gha-deploy-prod` – trust: `<sub prefix>:environment:Production`; may only touch `fooda-prod*`.
`<sub prefix>` is GitHub's immutable OIDC subject (`repo:<owner>@<ownerId>/fooda@<repoId>`), so a renamed or
re-created repo can't inherit access. No AWS keys in GitHub. Repository variables: `TF_STATE_BUCKET`, `AWS_PLAN_ROLE_ARN`.
Environment variable `AWS_DEPLOY_ROLE_ARN` set separately in the `Staging` and `Production` GitHub environments.

**GitHub environment protection**
- `Staging`: deployment branches = `main` only.
- `Production`: deployment tags = `v*` only; optional required reviewer.

**Notes**
- Arm64 runners (`ubuntu-24.04-arm`) are free for public repos.
- Prod rebuilds from the release tag rather than promoting the staging artifact (simpler; AOT output from the
  same commit and SDK is equivalent). Can switch to promoting the artifact later if needed.
- Fork PRs get no OIDC token; the plan job is skipped for them.
- Concurrency groups per environment (`cancel-in-progress: false`) so applies never overlap or get cut off.
- Actions pinned to commit SHAs; Dependabot for actions, NuGet and Terraform.

## Milestones
1. **Skeleton** – solution with all layers + architecture tests, AOT host, `GET /health`, Docker AOT build, Terraform (table, Lambda, HTTP API),
   bootstrap (state bucket, OIDC roles), CI + staging/prod workflows, deployed to staging from main.
2. **Auth** – Cognito user pool per environment, JWT authorizer on the HTTP API (health stays public),
   current user → household mapping. Done before any write endpoint exists (public repo, public staging URL).
3. **Recipes + ingredients** – ingredient + recipe CRUD (by id, `version` in bodies, cursor-paginated lists),
   InMemory adapter (local runs, no Docker yet) + DynamoDB adapter with contract tests; seed this week's 4 recipes.
4. **Products + prices** – link products, record observations (manual first; Goma MCP adapter per ADR-0015).
5. **Pricing engine** – `UnitConverter` + `BasketPricer` domain services, `CostMealPlan` use case; thorough unit tests.
6. **MCP endpoint** – spike AOT compatibility first; fall back to hand-rolled JSON-RPC if needed.
7. **OpenAPI** – published contract for the iOS app.

## Decisions
Architecture decisions and their reasoning: [docs/adr](adr/README.md).

## Open questions
- Unit conversions: per-ingredient table vs. a shared default table (spsk/tsk/dl/fed/stk) + overrides (milestone 5).
- MCP auth for Claude: Cognito OAuth (managed login) vs. a separate machine client (milestone 6).
- Sign in with Apple: planned together with the iOS app.
