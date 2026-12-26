<div align="center">
  <img src="Frontend/Resources/Images/brand/hatchmate-spark.svg" width="230" alt="HatchMate egg mascot artwork" />
  <h1>HatchMate</h1>
  <p><strong>Make progress feel alive.</strong></p>
  <p>A gamified productivity companion where completed goals help a tiny pet grow, react, and keep you moving.</p>
</div>

<p align="center">
  <img src="https://img.shields.io/badge/client-.NET%20MAUI-6D5DFB?style=flat-square" alt=".NET MAUI client" />
  <img src="https://img.shields.io/badge/API-ASP.NET%20Core%208-512BD4?style=flat-square" alt="ASP.NET Core 8 API" />
  <img src="https://img.shields.io/badge/data-MongoDB-47A248?style=flat-square" alt="MongoDB" />
  <img src="https://img.shields.io/badge/status-experimental-FF8A65?style=flat-square" alt="Experimental project" />
</p>

## The idea

Most productivity apps ask you to care about a checklist. HatchMate gives that
checklist a pulse.

You choose a companion, name them, add a few real-life goals, and return to a
small world that changes as you make progress. A completed task is not just a
tick — it is a tiny bit of care for a pet that is growing alongside you.

> **The product principle:** make consistency feel warmer, more visible, and a
> little more fun.

## What you can do today

- Sign in through GitHub OAuth.
- Create a HatchMate profile and choose an egg companion.
- Name and hatch your pet through the onboarding flow.
- Add, edit, delete, filter, and complete daily goals.
- Watch an animated pet idle, react to emotes, and evolve through the pet loop.
- Keep the app connected to a local ASP.NET Core API from a physical Android
  device over Wi-Fi or USB forwarding.
- Receive readable, actionable feedback when the API or sign-in flow needs
  attention.

## A tiny journey through the app

```text
Sign in with GitHub
        ↓
Choose an egg → Name your companion → Add a few goals
        ↓
Complete real-life tasks → Grow your pet → Keep the momentum going
```

## The visual world

The current UI uses a warm lilac canvas, soft cards, bold type, and small
illustrated moments instead of a wall of plain forms. The artwork below is the
actual visual library bundled with the app.

### Brand and dashboard artwork

| HatchMate spark | Goal garden |
| --- | --- |
| <img src="Frontend/Resources/Images/brand/hatchmate-spark.svg" width="230" alt="HatchMate spark illustration" /> | <img src="Frontend/Resources/Images/brand/goal-garden.svg" width="300" alt="Goal garden illustration" /> |
| Login, hatching, and brand moments | Goals dashboard header illustration |

### Eggs and hatching

| Egg 1 | Egg 2 | Egg 3 |
| --- | --- | --- |
| <img src="Frontend/Resources/Images/eggs/egg1.png" width="120" alt="First egg" /> | <img src="Frontend/Resources/Images/eggs/egg2.png" width="120" alt="Second egg" /> | <img src="Frontend/Resources/Images/eggs/egg3.png" width="120" alt="Third egg" /> |
| Onboarding choice and hatch animation | Onboarding choice | Bundled egg variant |

### Companions and animation frames

| Hatchling | Cow companion | Dragon Warrior |
| --- | --- | --- |
| <img src="Frontend/Resources/Images/pets/chicklet.png" width="120" alt="Chicklet hatchling" /> | <img src="Frontend/Resources/Images/pets/cow/cute/c1.png" width="120" alt="Cow companion frame" /> | <img src="Frontend/Resources/Images/pets/DragonWarrior/idle/idle_01.png" width="120" alt="Dragon Warrior idle frame" /> |
| The first post-hatch companion state | Cute, feed, sleep, and walk sprite sets | Idle, walk, strike, dizzy, and die sprite sets |

### Supporting UI imagery

| Asset group | Examples | Where it appears |
| --- | --- | --- |
| Backgrounds | [`eggbg.jpg`](Frontend/Resources/Images/bg/eggbg.jpg), [`CowBg.webp`](Frontend/Resources/Images/bg/CowBg.webp) | Egg and pet atmosphere |
| Pet states | [`pets/cow/`](Frontend/Resources/Images/pets/cow), [`pets/DragonWarrior/`](Frontend/Resources/Images/pets/DragonWarrior) | Animated pet emotes and idle loops |
| Navigation | [`pet.png`](Frontend/Resources/Images/tabs/pet.png), [`trophy.png`](Frontend/Resources/Images/tabs/trophy.png), [`settings.png`](Frontend/Resources/Images/tabs/settings.png) | Goals, Pet, and Settings tabs |
| Goal controls | [`cross.png`](Frontend/Resources/Images/mis/cross.png), [`right.png`](Frontend/Resources/Images/mis/right.png) | Goal editing and task actions |

The two brand SVGs are original HatchMate artwork. Existing sprites and fonts
are tracked in [`THIRD_PARTY_ASSETS.md`](THIRD_PARTY_ASSETS.md) so provenance is
not lost as the visual library grows.

## How it is built

```mermaid
flowchart LR
    A[.NET MAUI Android app\nXAML + MVVM] -->|typed REST client\nJWT bearer| B[ASP.NET Core 8 API]
    B --> C[(MongoDB)]
    B -->|OAuth code exchange| D[GitHub]
    B --> E[Health checks\nSwagger / OpenAPI]
```

### Repository map

```text
Frontend/                 .NET MAUI client and visual assets
backend/                  ASP.NET Core Web API
models/                   Shared DTOs and models
docs/                     Architecture, roadmap, and local-device notes
scripts/                  Developer convenience scripts
HM.nswag                 API client generation contract
```

### Technology

- **Client:** .NET MAUI, XAML, CommunityToolkit.Maui, CommunityToolkit.Mvvm,
  SkiaSharp, and an NSwag-generated API client.
- **API:** ASP.NET Core 8, JWT bearer authentication, GitHub OAuth, Swagger /
  OpenAPI, health checks, and Problem Details.
- **Persistence:** MongoDB via the official MongoDB driver.
- **Pattern:** MVVM on the client with typed service boundaries around the API.

## Run it locally

### Prerequisites

- .NET 8 SDK for the backend.
- .NET 10 SDK with the MAUI Android workload for the client.
- A MongoDB database (MongoDB Atlas works well for development).
- A GitHub OAuth application with the redirect URI used by the app.
- An Android phone for the intended local-device workflow.

### 1. Configure the API

The backend requires a MongoDB connection string, GitHub OAuth credentials, and
a JWT key of at least 32 bytes. Keep these in user secrets or environment
variables; do not commit them to `appsettings.json`.

```bash
dotnet user-secrets -p backend/WebApplication1.csproj set \
  "ConnectionStrings:MongoDb" "<mongodb-connection-string>"
dotnet user-secrets -p backend/WebApplication1.csproj set \
  "Jwt:Key" "<32+-character-development-key>"
dotnet user-secrets -p backend/WebApplication1.csproj set \
  "Jwt:Issuer" "http://192.168.1.3:5000"
dotnet user-secrets -p backend/WebApplication1.csproj set \
  "Jwt:Audience" "hatchmate-client"
dotnet user-secrets -p backend/WebApplication1.csproj set \
  "GitHub:ClientId" "<github-client-id>"
dotnet user-secrets -p backend/WebApplication1.csproj set \
  "GitHub:ClientSecret" "<github-client-secret>"
```

Start the API on all network interfaces:

```bash
dotnet run --project backend/WebApplication1.csproj --urls "http://0.0.0.0:5000"
```

Verify it locally:

```bash
curl http://127.0.0.1:5000/health
```

### 2. Connect a physical Android phone

The client currently defaults to `http://192.168.1.3:5000/` for local Wi-Fi
development. For a different laptop address, update the optional
`api_base_url` preference or the local development value in
[`ApiEndpoint.cs`](Frontend/Configuration/ApiEndpoint.cs).

For Wi-Fi:

1. Put the phone and laptop on the same network.
2. Start the API.
3. Open `http://<laptop-lan-ip>:5000/health` in the phone browser.
4. Allow inbound TCP port `5000` through the laptop firewall if necessary.

Use the USB alternative when Wi-Fi access is inconvenient:

```bash
./scripts/connect-android-local.sh
```

That runs `adb reverse tcp:5000 tcp:5000` and requires the USB connection to
stay active. A phone must not use `localhost`, `127.0.0.1`, or `0.0.0.0` as the
laptop's address over Wi-Fi.

### 3. Build the Android app

```bash
dotnet build Frontend/MauiApp1.csproj -f net10.0-android36.0
```

Deploy the resulting app to the connected device through your usual MAUI / ADB
workflow. The app is currently configured for Android only.

## Development notes

- The generated client lives at
  [`Frontend/Services/Generated/ApiClient.cs`](Frontend/Services/Generated/ApiClient.cs).
- The API contract is described in [`HM.nswag`](HM.nswag).
- Local Android networking details are in [`docs/LOCAL_ANDROID.md`](docs/LOCAL_ANDROID.md).
- The architecture audit is in [`docs/ARCHITECTURE.md`](docs/ARCHITECTURE.md).
- The prioritized engineering plan is in [`docs/ROADMAP.md`](docs/ROADMAP.md).
- The project is experimental: there are currently no automated test projects or
  CI workflows in the repository.

## Where HatchMate goes next

The strongest next steps are:

1. Make task completion and XP awarding idempotent and concurrency-safe.
2. Add a streak and lightweight progress summary without turning the app into a
   noisy analytics dashboard.
3. Expand pet moods and evolution with more readable, attributed art packs.
4. Add backend and client tests plus a repeatable Android build pipeline.
5. Ship a small deployment path for the API so local LAN setup is no longer
   required outside development.

## License

HatchMate is an experimental learning and development project. Review the
asset notes and individual dependency licenses before redistributing a build.
