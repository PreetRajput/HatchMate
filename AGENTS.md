# HatchMate agent guidelines

## Scope

These instructions apply to the HatchMate repository. Preserve user changes and
keep work on a feature branch; never commit directly to `main`/`master`, merge a
pull request, approve a pull request, force-push, or rewrite shared history.

## Stack and structure

- Backend: ASP.NET Core 8 Web API in `backend/`.
- Client: .NET MAUI in `Frontend/`, currently targeting .NET 10 Android/Windows.
- Shared DTOs/entities: `models/`.
- Persistence: MongoDB collections named in `docs/ARCHITECTURE.md`.

## Engineering rules

- Keep controllers thin. Put business rules in testable application/domain code.
- Treat the authenticated subject as the only source of user ownership; never
  trust a user ID or email supplied by a client request.
- Make task completion and XP awarding idempotent and concurrency-safe. Preserve
  existing user data and collection names unless a migration is documented.
- Use UTC for persisted timestamps and make user timezone behavior explicit.
- Use `ILogger`/structured logs. Never log JWTs, OAuth access tokens, secrets,
  authorization codes, or full provider payloads.
- Use options/configuration for endpoints and credentials. Do not add private IPs,
  localhost-only assumptions, or secrets to source files.
- Prefer cancellation-aware async APIs. Avoid `async void` except framework event
  handlers. Return consistent HTTP status codes and `ProblemDetails` errors.
- Add or update tests for business logic and security-sensitive behavior before
  changing the corresponding implementation.
- Keep generated NSwag code generated; change its source contract or generation
  workflow instead of hand-editing generated output.

## Verification and reporting

- Inspect `git status` before editing and keep unrelated changes untouched.
- Run the narrowest relevant tests/builds and report passed, failed, and blocked
  checks separately. Do not claim a build or test passed without executing it.
- For UI changes, include screenshots when the environment supports them.
- Update `docs/ROADMAP.md`, `docs/ARCHITECTURE.md`, ADRs, and the README only with
  capabilities that exist and have been verified.
- Each PR should explain the summary, rationale, architecture decisions, tests,
  breaking changes, limitations, and configuration requirements.
