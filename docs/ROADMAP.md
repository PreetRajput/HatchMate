# HatchMate engineering roadmap

## Audit baseline

This roadmap is based on the repository at commit `823b2aa` (branch `work`) and the
current .NET project files. The repository is a .NET MAUI client, an ASP.NET Core
8 Web API, and a shared MongoDB models project. There are no automated test
projects, GitHub Actions workflows, Docker files, or asset-attribution records in
the repository today.

The first implementation branch is intentionally limited to audit documentation.
Product behavior will change in focused branches after this baseline is reviewed.

## Prioritized workstreams

| Priority | Workstream | Outcome | Main risk / dependency |
| --- | --- | --- | --- |
| P0 | Build and configuration foundation | Reproducible backend build, explicit environment configuration, safe local defaults, and documented supported toolchains | MAUI workloads are not installed in the current Linux environment; platform builds need a supported runner |
| P0 | Authentication and API safety | Server-authoritative GitHub login, validated DTOs, consistent status codes, ownership checks, Problem Details, and secure token handling | OAuth redirect/client configuration and compatibility with existing users |
| P0 | Task/XP correctness | Idempotent completion, atomic XP awarding, documented daily cap, timezone policy, and concurrency tests | Existing MongoDB records and the current client contract |
| P1 | Backend boundaries and persistence | Scoped application services, options-based configuration, indexes, cancellation, structured logging, health checks, and a migration-safe data access layer | Preserve existing collection names and user data |
| P1 | Automated quality gates | Domain/application unit tests, API integration tests, authorization regression tests, and CI build/test checks | Test database strategy and GitHub Actions runner support for MAUI |
| P1 | MAUI architecture | Centralized API configuration, secure token storage, typed navigation/session state, cancellation, and reliable loading/error/empty states | Generated NSwag client regeneration and cross-platform behavior |
| P1 | Design system and UX | Cohesive HatchMate visual language, accessible reusable components, responsive onboarding, dashboard, pet, progress, and settings experiences | Asset licensing and device screenshots |
| P2 | Product differentiation | Pet moods/evolution, streaks/challenges, analytics, and focus sessions selected from validated user value | Avoid expanding scope before core reliability is proven |
| P2 | Delivery and observability | Docker/Compose for local backend development, health/readiness checks, correlation IDs, metrics/tracing evaluation, and deployment runbook | MongoDB environment and secrets management |
| P2 | Portfolio documentation | Accurate README, architecture diagrams, ADRs, API examples, screenshots, and release checklist | Document only implemented and verified capabilities |

## Phase exit criteria

1. **Audit:** `docs/ROADMAP.md`, `docs/ARCHITECTURE.md`, and `AGENTS.md` exist and reflect the actual repository.
2. **Foundation:** backend builds from a clean checkout with documented environment variables; no credentials or private IPs are committed.
3. **Correctness:** task completion and XP rules have deterministic tests for duplicate, concurrent, invalid, and cross-user requests.
4. **Security:** GitHub OAuth is the source of identity, JWT validation is explicit, and every user-owned query is scoped by the authenticated subject.
5. **Client quality:** the MAUI client has one configurable API endpoint, secure token storage, and observable UI states.
6. **Release readiness:** CI, deployment documentation, asset attribution, and a final verification report match the code that actually exists.

## Proposed branch / PR sequence

Each item should be a separate reviewable PR. Do not merge or approve PRs from the agent.

1. `audit/phase-1-roadmap` — this audit and engineering baseline.
2. `foundation/backend-configuration` — options, logging, health checks, exception handling, and safe configuration.
3. `security/auth-api-hardening` — OAuth/JWT flow, validation, ownership, and API contract corrections.
4. `correctness/task-xp-transaction` — atomic task completion, XP policy, indexes, and tests.
5. `quality/backend-test-suite` — unit/integration coverage and CI backend gate.
6. `client/maui-foundation` — endpoint/session/navigation/loading-state improvements.
7. `design/hatchmate-system` — design tokens and focused UX redesign with screenshots.
8. `product/progression-loop` — only the highest-value product slice selected after the foundations pass.
9. `delivery/ci-and-docs` — containerization, CI expansion, asset records, README, and release checklist.

Dependencies are sequential through item 5. Items 6 and 7 can proceed after the
API contract is stable. Product expansion depends on the correctness and test
workstreams.

## Known blockers and decisions to resolve

- The current environment has the .NET 10 SDK files but `dotnet` is not on PATH;
  invoking `/workspace/.dotnet/dotnet` fails before compilation because the
  environment cannot create the NuGet first-run `NuGet-Migrations` mutex. A
  supported build runner or environment fix is required before claiming a build.
- The client targets `net10.0` MAUI while the backend/models target `net8.0`.
  The target alignment and supported platform matrix should be chosen before CI.
- Existing README rules say 100 daily XP, while `TaskService` currently caps the
  MongoDB update at 200. This is a product decision with data/test implications;
  the implementation must not silently choose one.
- Existing collection names are `UserDetails`, `TaskDetails`, `LogDetails`,
  `PetDetails`, `LevelDetails`, and `EmoteDetails`. Preserve them unless a
  migration plan is approved.
- No production deployment, paid service, or external asset has been added by
  this audit.
