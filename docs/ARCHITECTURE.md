# HatchMate architecture audit

## Current system

```mermaid
flowchart LR
    MAUI[.NET MAUI client\nXAML + ViewModels]
    API[ASP.NET Core Web API\nControllers + services]
    MONGO[(MongoDB)]
    GH[GitHub OAuth API]

    MAUI -->|generated REST client\nJWT bearer| API
    API -->|MongoDB.Driver| MONGO
    API -->|authorization code exchange\nuser profile lookup| GH
```

The solution contains three projects:

- `Frontend/MauiApp1.csproj`: .NET MAUI app targeting Android and Windows on
  `net10.0`, with CommunityToolkit.Maui, CommunityToolkit.Mvvm, SkiaSharp, and
  an NSwag-generated client.
- `backend/WebApplication1.csproj`: ASP.NET Core 8 Web API. `Program.cs` wires
  controllers, NSwag/Swagger, JWT bearer authentication, AutoMapper, MongoDB,
  and seed services.
- `models/models.csproj`: .NET 8 shared entities and DTOs used by the backend and
  client.

## Runtime request flows

### Authentication

```mermaid
sequenceDiagram
    participant App as MAUI app
    participant Api as API
    participant GitHub
    participant Db as MongoDB

    App->>Api: GET /api/auth/github-config
    App->>GitHub: OAuth authorization
    GitHub-->>App: authorization code
    App->>Api: POST /api/auth/githubCollect {code}
    Api->>GitHub: exchange code and query profile
    GitHub-->>Api: profile
    Api-->>App: profile/email
    App->>Api: POST /api/auth/github-login {email}
    Api->>Db: find user by client-supplied email
    Api-->>App: seven-day JWT
```

The final two steps are a critical security boundary: the current login endpoint
accepts an email supplied by the client rather than binding JWT issuance directly
to the verified GitHub exchange. This is the first security refactor target.

### Task and XP completion

```mermaid
flowchart TD
    A[PATCH /api/Task] --> B[For each supplied task ID]
    B --> C[Update task by user ID]
    C --> D[Look for LogDetails record by task ID]
    D -->|not found| E[Insert XP log]
    E --> F[Update user TodayXp and TotalTaskXp]
    F --> G[Read level seed]
    D -->|found| G
```

The flow is split across several non-transactional operations. It currently
awards a log even when a task is being unchecked, has no unique index/idempotent
insert guarantee, and performs a separate read for level calculation. The
correctness workstream will make the state transition explicit and test it under
duplicate and concurrent requests.

## Persistence map

| Collection | Entity | Current ownership key | Notes |
| --- | --- | --- | --- |
| `UserDetails` | `UserEntity` | `_id`/`Id` | XP totals, email, username |
| `TaskDetails` | `TaskEntity` | `UserId` + `Id` | Task text, completion, local-time default |
| `LogDetails` | `LogEntity` | `UserId` + `TaskId` intended | XP grant audit; no observed unique index |
| `PetDetails` | `PetEntity` | `UserId` | Pet identity and level |
| `LevelDetails` | `LevelSeedEntity` | seed level | XP thresholds |
| `EmoteDetails` | `EmoteSeedEntity` | seed icon | Pet emotes/animations |

## Findings

### High priority

- `Program.cs` registers MongoDB-backed services as singletons. This is not
  inherently invalid for the thread-safe MongoDB driver, but it couples mutable
  application behavior to process lifetime and makes testing/ownership boundaries
  unclear. Configuration and application services should be separated and
  registered deliberately.
- Controllers frequently catch `Exception`, write to `Console`, return `null`,
  or return a successful response after a failed write. This prevents consistent
  client behavior and hides operational failures.
- Claims are parsed with `Guid.Parse` in several controllers. Invalid/missing
  claims become 500s rather than a controlled 401/403 response.
- GitHub access tokens and full GitHub profile JSON are written to logs in
  `GitHubService`. This is a credential and privacy exposure.
- `github-login` can mint a JWT from a client-provided email after a separate
  profile call. The API must own the verified identity handoff.
- Task completion, XP log insertion, and user XP update are separate operations;
  duplicate/concurrent requests can produce inconsistent results. The log check
  also filters only on `TaskId`, and the task update is not conditioned on a
  state transition.
- Backend and MAUI code contain hard-coded private HTTP endpoints. Runtime
  configuration is not portable and the transport is not safe for production.
- Configuration files contain blank credential placeholders and a private IP
  issuer/audience. Secrets must be externalized and issuer/audience must be
  environment-specific.

### Medium priority

- DTOs have inconsistent naming (`Pet_Type`, `code`, `getPetInfo`) and weak
  nullability/validation. No request validation package or standardized error
  contract is configured.
- Pagination uses a nonstandard route (`{skip}, {take}`) and has an off-by-one
  `HasMoreTask` condition.
- The documented daily cap is 100 XP, while the pipeline update uses 200.
  `TaskEntity.CreatedAt` uses local time while XP dates use UTC dates.
- Startup performs seed writes synchronously before the app starts serving and
  seed operations do not use unique indexes or cancellation.
- The MAUI client registers stateful services as singletons, stores its base URL
  in source, and uses broad `catch` blocks/`async void` for interaction flows.
- `Frontend/Services/Generated/ApiClient.cs` is checked in, but its source
  contract and regeneration workflow are not documented.

### Low priority / maintainability

- Naming and namespace conventions are inconsistent, and several files contain
  template leftovers (`Class1.cs`, duplicate solution files, old project names).
- The current visual layer uses repeated literal colors and dimensions instead of
  a complete design-token system.
- The root README describes the concept but not the actual setup, architecture,
  testing, security, or deployment model.

## Target architecture

```mermaid
flowchart LR
    Client[MAUI presentation\nViews + thin ViewModels]
    Session[Client session + secure token store]
    Http[Typed API gateway\nendpoint/options + resilience]
    Api[API layer\nvalidated DTOs + ProblemDetails]
    App[Application layer\nuse cases + authorization]
    Domain[Domain rules\nXP/task transitions]
    Infra[Infrastructure\nMongo repositories + GitHub client]
    Db[(MongoDB)]

    Client --> Session --> Http --> Api --> App --> Domain
    App --> Infra --> Db
    Infra --> GitHub[GitHub OAuth]
```

The target is a pragmatic feature-oriented separation, not a multi-service
rewrite. Controllers own transport concerns, application services own use cases,
domain code owns XP/task invariants, and infrastructure owns MongoDB/GitHub
integration. Existing collection names and API compatibility should be preserved
where practical, with explicit versioning for breaking changes.

## Non-functional requirements

- Every user-owned query is scoped by the authenticated user ID.
- Task completion is idempotent and concurrency-safe.
- Errors use `ProblemDetails` with correlation IDs and no secrets.
- Configuration is supplied through environment variables/options in deployed
  environments; no private endpoints or credentials are committed.
- Backend unit/integration tests cover the XP policy, authorization boundaries,
  date/time behavior, and duplicate completion.
- The MAUI app has explicit loading, empty, error, offline, and retry states and
  uses secure platform storage for tokens.
