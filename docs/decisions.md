# Architecture Decision Record (ADR) register

Architectural decisions that were non-obvious, had meaningful alternatives, or are likely to be revisited. Numbered permanently — never reuse an ID.

**Status** is one of: **Proposed** (not yet acted on), **Accepted** (in effect — this includes decisions later amended in place, with the amendment recorded in the entry body), **Deprecated** (no longer followed, with no replacement ADR), or **Superseded by ADR-XXX** (replaced by a specific later ADR — add the forward reference on both records).

| ID | Decision | Date | Status |
|----|----------|------|--------|
| [ADR-001](#adr-001-global-wasm-rendering-over-ssr--wasm-islands) | Global WASM rendering over SSR + WASM islands | 2026-06 | Accepted |
| [ADR-002](#adr-002-mudblazor-over-fluent-ui-blazor-and-bootstrap) | MudBlazor over Fluent UI Blazor and Bootstrap | 2026-05 | Accepted |
| [ADR-003](#adr-003-zero-cost-hosting-azure-f1--azure-sql-free) | Zero-cost hosting: Azure F1 + Azure SQL free | 2026-05 | Accepted |
| [ADR-004](#adr-004-vertical-slice-architecture-no-controllers-no-repositories) | Vertical Slice Architecture — no controllers, no repositories | 2026-05 | Accepted |
| [ADR-005](#adr-005-cookie-based-auth-over-jwt) | Cookie-based auth over JWT | 2026-05 | Accepted |
| [ADR-006](#adr-006-google-oauth-only--remove-usernamepassword-login) | Google OAuth only — remove username/password login | 2026-05 | Accepted |
| [ADR-007](#adr-007-keep-rest-api-layer-separate-from-blazor-pages) | Keep REST API layer separate from Blazor pages | 2026-05 | Accepted |
| [ADR-008](#adr-008-two-ef-core-dbcontexts-app--identity) | Two EF Core DbContexts — app + identity | 2026-05 | Accepted |
| [ADR-009](#adr-009-mapster-over-automapper) | Mapster over AutoMapper | 2026-05 | Accepted |
| [ADR-010](#adr-010-playwright-ci-auth--unauthenticated-tests-only-in-ci) | Playwright CI auth — unauthenticated tests only in CI | 2026-06 | Superseded by ADR-016 |
| [ADR-011](#adr-011-showcase--zero-changes-to-trackerclient) | Showcase — zero changes to TimeTracker.Client | 2026-06 | Accepted |
| [ADR-012](#adr-012-showcase--in-memory-persistence) | Showcase — in-memory persistence only | 2026-06 | Accepted |
| [ADR-013](#adr-013-showcase--demo-watermark-in-apprazor) | Showcase — demo watermark in App.razor | 2026-06 | Accepted |
| [ADR-014](#adr-014-showcase--github-pages-deployment) | Showcase — GitHub Pages deployment | 2026-06 | Accepted |
| [ADR-015](#adr-015-showcase-static-assets-isolated-to-wwwroot-showcase) | Showcase static assets isolated to `wwwroot-showcase/` | 2026-06 | Accepted |
| [ADR-016](#adr-016-playwright--full-suite-pre-push-ci-smoke-test-only) | Playwright — full suite pre-push, CI smoke test only | 2026-06 | Accepted |
| [ADR-017](#adr-017-cloudflare-free-plan-over-paid-cdnwaf) | Cloudflare free plan over paid CDN/WAF | 2026-06 | Accepted |
| [ADR-018](#adr-018-defence-in-depth-for-api-query-abuse--pagination-cap--global-rate-limiting--cancellation-tokens) | Defence-in-depth for API query abuse — pagination cap + global rate limiting + cancellation tokens | 2026-06 | Accepted |
| [ADR-019](#adr-019-serilog--health-endpoint--uptimerobot-over-application-insights) | Serilog + /health endpoint + UptimeRobot over Application Insights | 2026-06 | Accepted |
| [ADR-020](#adr-020-sql-server-row-level-security--audit-trail) | SQL Server Row-Level Security + audit trail | 2026-06 | Accepted |
| [ADR-021](#adr-021-nightly-bacpac-export-to-private-github-repo) | Nightly `.bacpac` export to private GitHub repo | 2026-06 | Accepted |
| [ADR-022](#adr-022-ef-core-migrateasync-at-startup) | EF Core `MigrateAsync()` at startup | 2026-06 | Superseded by ADR-031 |
| [ADR-023](#adr-023-single-tenant-architecture--one-company-shared-data) | Single-tenant architecture — one company, shared data | 2026-06 | Accepted |
| [ADR-024](#adr-024-projectuser-as-time-allocation-gate--orphaned-reference-pattern) | `ProjectUser` as time-allocation gate + orphaned reference pattern | 2026-06 | Accepted |
| [ADR-025](#adr-025-publicholiday-for-au-public-holiday-resolution) | `PublicHoliday` for AU public holiday resolution | 2026-06 | Accepted |
| [ADR-026](#adr-026-xunit-over-nunit-for-playwright--new-bunit-component-layer) | xUnit over NUnit for Playwright + new bUnit component layer | 2026-06 | Accepted |
| [ADR-027](#adr-027-showcase-css-unified-via-msbuild) | Showcase CSS unified via MSBuild | 2026-06 | Accepted |
| [ADR-028](#adr-028-testcontainers-for-rls-and-migration-smoke-tests) | Testcontainers for RLS and migration smoke tests | 2026-06 | Accepted |
| [ADR-029](#adr-029-dev-container--docker-compose-despite-single-user-app-scope) | Dev container + Docker Compose despite single-user app scope | 2026-06 | Accepted |
| [ADR-030](#adr-030-http-only-inside-the-dev-container) | HTTP-only inside the dev container | 2026-06 | Accepted |
| [ADR-031](#adr-031-pipeline-migrations--least-privilege-app-identity-supersedes-adr-022) | Pipeline migrations + least-privilege app identity (supersedes ADR-022) | 2026-07 | Accepted |
| [ADR-032](#adr-032-oidc-over-publish-profile-for-github-actions--azure-deploy-auth) | OIDC over publish-profile for GitHub Actions → Azure deploy auth | 2026-06 | Accepted |
| [ADR-033](#adr-033-named-rls_bypass-role-over-blanket-db_owner-rls-exemption) | Named `rls_bypass` role over blanket `db_owner` RLS exemption | 2026-07 | Accepted |
| [ADR-034](#adr-034-securitystamp-session-revocation-over-a-redis-backed-revocation-list) | `SecurityStamp` session revocation over a Redis-backed revocation list | 2026-06 | Accepted |
| [ADR-035](#adr-035-idesigntimedbcontextfactory-for-a-least-privilege-local-app-login) | `IDesignTimeDbContextFactory` for a least-privilege local app login | 2026-08 | Accepted |
| [ADR-036](#adr-036-bounded-connection-retry-over-keeping-the-database-warm) | Bounded connection retry over keeping the database warm | 2026-08 | Accepted |
| [ADR-037](#adr-037-persistent-component-state-for-wasm-auth-instead-of-a-client-side-api-call) | Persistent Component State for WASM auth instead of a client-side API call | 2026-08 | Accepted |
| [ADR-038](#adr-038-caller-supplied-iana-time-zone-for-local-date-queries) | Caller-supplied IANA time zone for local-date queries | 2026-10 | Accepted |
| [ADR-039](#adr-039-github-app-installation-token-over-fine-grained-pat-for-the-backup-push) | GitHub App installation token over fine-grained PAT for the backup push | 2026-10 | Accepted |

---

## ADR-001: Global WASM rendering over SSR + WASM islands

**Date:** 2026-06 — **Status:** Accepted — **Tracks:** [TD1](technical-debt.md#infrastructure--compute), [TD6](technical-debt.md#cicd--testing)

**Context:** Phase 10 originally targeted a hybrid model: SSR router with WASM islands for interactive components. This was abandoned.

**Decision:** All routed pages run as global `InteractiveWebAssembly`. `TimeTracker.Web` is a shell (API + `App.razor` only). All pages and layouts live in `TimeTracker.Client`.

**Consequences:**
- ✅ Eliminates `RenderFragment` cross-boundary serialisation errors
- ✅ Single DI scope; no per-island prerender workarounds
- ✅ Offloads all UI compute to the browser — critical on Azure F1 (60 CPU-min/day)
- ✅ Full SPA routing in the browser; no server round-trips on navigation
- ❌ ~5 MB WASM bundle download on first visit
- ❌ No SEO (acceptable — app requires auth)
- ❌ MudBlazor SSR limitations become the permanent reason to stay on global WASM

**Full justification:** [architecture.md — Why global WASM, not SSR + WASM islands](architecture.md#why-global-wasm--not-ssr--wasm-islands)

---

## ADR-002: MudBlazor over Fluent UI Blazor and Bootstrap

**Date:** 2026-05 (PR #38) — **Status:** Accepted — **Tracks:** [TD17](technical-debt.md#security)

**Context:** The app needed a full component library for a mobile-first UI (drawers, date pickers, data grids, dialogs, snackbars). Three options were evaluated.

**Decision:** MudBlazor. Material Design system, pure C# (no JS web component layer), 10k+ stars and monthly release cadence.

**Consequences:**
- ✅ Material Design — appropriate for a personal mobile app
- ✅ Pure C# — no JS runtime to debug
- ✅ Largest Blazor community component library by stars and contributors
- ❌ No SSR support (MudBlazor #9743) — locks in ADR-001 as a permanent constraint
- ❌ Inline style injection requires `unsafe-inline` in CSP `style-src` — this is a real security gap. Without it MudBlazor's runtime styling breaks; with it, CSS injection attacks (e.g. attribute-selector exfiltration of sensitive values via `input[value^="a"] { background: url(...) }`) cannot be blocked by CSP. See [TD17](technical-debt.md#security).
- ❌ Migration to Fluent UI Blazor estimated at 5–10 person-days if SSR ever becomes required

**Full justification:** [architecture.md — Why MudBlazor](architecture.md#why-mudblazor)

---

## ADR-003: Zero-cost hosting — Azure F1 + Azure SQL free

**Date:** 2026-05 — **Status:** Accepted — **Tracks:** [TD1–TD5](technical-debt.md#infrastructure--compute)

**Context:** The app is a personal billing tool for a single developer. No commercial requirement to pay for hosting.

**Decision:** Azure App Service F1 (free tier) for compute, Azure SQL Database free offer for persistence. Hard constraint: zero ongoing cost.

**Consequences:**
- ✅ Zero monthly cost
- ❌ F1: 60 CPU-min/day limit, single instance, no deployment slots, auto-sleep
- ❌ Azure SQL free: serverless auto-pause (cold start latency), 7-day backup retention only
- ❌ No staging environment — drives TD3, TD6, TD7, ADR-010 downstream

**Upgrade path:** Azure App Service Standard S1 (~$60/month) + Azure SQL Standard (~$20/month) removes the majority of constraints in the tech debt register.

---

## ADR-004: Vertical Slice Architecture — no controllers, no repositories

**Date:** 2026-05 (PR #25) — **Status:** Accepted

**Context:** The app was migrated from a classic layered architecture (`TimeTracker.API` with controllers) to Blazor SSR + minimal APIs. The layering added indirection without benefit at this scale.

**Decision:** Vertical Slice Architecture. Each feature owns its service interface, implementation, DTOs, and endpoint registration. No shared controller base class, no repository abstraction over EF Core.

**Consequences:**
- ✅ Each feature is self-contained — adding or removing a feature touches one folder
- ✅ EF Core is the persistence layer; no leaky repository abstraction hiding its capabilities
- ✅ Minimal API endpoints are co-located with the service they call
- ❌ No repository layer means test isolation requires EF InMemory (used in `TimeTracker.Tests`)
- ❌ Cross-feature queries (e.g. reports) require direct context access or a dedicated service

---

## ADR-005: Cookie-based auth over JWT

**Date:** 2026-05 — **Status:** Accepted

**Context:** Auth was redesigned for Google OAuth in PR #28. Two options for session management: HTTP-only cookies (ASP.NET Identity default) or JWT bearer tokens.

**Decision:** HTTP-only cookies via ASP.NET Identity's default cookie handler. `CookieCredentialHandler` in `TimeTracker.Client` sends `BrowserRequestCredentials.Include` so the cookie is forwarded with every WASM API request.

**Consequences:**
- ✅ Cookies are not accessible to JavaScript — XSS cannot steal session tokens
- ✅ ASP.NET Identity manages cookie issuance, renewal, and revocation hooks
- ✅ SameSite=Strict prevents CSRF from cross-origin requests
- ❌ Cookie is domain-scoped — Playwright auth state captured on `localhost` cannot be used against `timetracker-zak.azurewebsites.net` (the proximate cause of ADR-010)
- ❌ No bearer token means the API cannot be called from a native mobile app or CLI without a browser cookie store

---

## ADR-006: Google OAuth only — remove username/password login

**Date:** 2026-05 (PR #28) — **Status:** Accepted — **Tracks:** [TD10](technical-debt.md#authentication--authorisation)

**Context:** The original app had username/password registration and login backed by ASP.NET Identity. This was removed entirely in PR #28.

**Decision:** Google OAuth 2.0 only. No local credential store. `AllowedEmails` config list gates access.

**Consequences:**
- ✅ Eliminates password hashing, reset flows, account lockout, email verification — all complexity with no benefit for a single-user app
- ✅ Google handles credential security (MFA, breach detection, account recovery)
- ❌ Full dependency on Google OAuth availability — no fallback if Google is unreachable
- ❌ No path to enterprise SSO (SAML, Entra ID) without adding a second provider
- ❌ `AllowedEmails` list requires a redeploy to add a new user (TD9)

---

## ADR-007: Keep REST API layer separate from Blazor pages

**Date:** 2026-05 — **Status:** Accepted

**Context:** All data access could have been implemented directly in Blazor SSR pages (server-side EF calls). Instead, a REST API layer was retained with explicit endpoints and service interfaces.

**Decision:** Feature services (`ITimeEntryService`, `IProjectService`, `IClientService`) are exposed via minimal API endpoints (`MapTimeEntryEndpoints()` etc.) consumed by `TimeTracker.Client` HTTP services over HTTP/HTTPS.

**Consequences:**
- ✅ Required for global WASM (ADR-001) — WASM has no direct server access
- ✅ REST API is available for future automation (Zoho Books invoice export — see [roadmap](roadmap.md))
- ✅ Service interfaces can be mocked for `TimeTracker.Showcase` (Phase 11) without any changes to the API layer
- ❌ Extra HTTP round-trip for every data operation vs. direct EF calls in server components
- ❌ Doubles the code surface for each feature (server endpoint + client HTTP service)

---

## ADR-008: Two EF Core DbContexts — app + identity

**Date:** 2026-05 — **Status:** Accepted

**Context:** ASP.NET Identity has its own schema requirements. It can share a single DbContext or use a dedicated one.

**Decision:** Two DbContexts targeting the same SQL Server database (`TimeTrackerDb`): `TimeTrackerDataContext` (`app` schema) for business entities, `IdentityDataContext` (`id` schema) for ASP.NET Identity tables.

**Consequences:**
- ✅ Clean schema separation — Identity schema is owned by the framework, app schema is owned by the team
- ✅ EF migrations for app data and identity are fully independent — no cross-contamination
- ✅ `TimeTrackerDataContext` never touches Identity tables and vice versa
- ❌ Two connection strings to manage (identical credentials, different logical ownership)
- ❌ Cannot write a single EF query that joins app entities with Identity users — requires two context calls

---

## ADR-009: Mapster over AutoMapper

**Date:** 2026-05 — **Status:** Accepted

**Context:** Entity ↔ DTO mapping was needed for all features. AutoMapper is the traditional choice; Mapster is the performance-oriented alternative.

**Decision:** Mapster with per-feature `IRegister` classes scanned at startup via `TypeAdapterConfig.GlobalSettings.Scan()`.

**Consequences:**
- ✅ Mapster benchmarks show significantly lower allocation overhead than AutoMapper at mapping time
- ✅ `IRegister` pattern co-locates mapping configuration with the feature it belongs to — consistent with Vertical Slice (ADR-004)
- ✅ No dependency on AutoMapper's profile registration ceremony
- ❌ Mapster is less widely known — developers familiar with AutoMapper need to learn the API
- ❌ Fewer StackOverflow answers and community examples than AutoMapper

---

## ADR-010: Playwright CI auth — unauthenticated tests only in CI

**Date:** 2026-06 — **Status:** Superseded by [ADR-016](#adr-016-playwright-full-suite-pre-push-ci-smoke-test-only) — **Tracks:** [TD6](technical-debt.md#cicd--testing), [TD7](technical-debt.md#cicd--testing)

**Context:** The app uses Google OAuth. The OAuth flow cannot be automated in CI. Auth state captured locally against `localhost` uses domain-scoped cookies that are never sent to `timetracker-zak.azurewebsites.net`. All 29 authenticated Playwright tests were failing in CI.

**Decision:** Authenticated Playwright tests are excluded from CI. CI runs only the 9 unauthenticated tests. Authenticated tests run locally after `CaptureAuthState` is executed against `https://localhost:7006`.

**Implementation:**
- `AuthenticatedPageTest` and `AuthenticatedDesktopPageTest` carry `[Category("Authenticated")]`
- A `[OneTimeSetUp]` guard calls `Assert.Ignore()` when no auth state file is present — tests are skipped (not failed) in CI
- The pre-push hook (`.githooks/pre-push`) runs unauthenticated tests on push when app code changes

**Options considered and rejected:**

| Option | Why rejected |
|--------|-------------|
| Token-gated bypass endpoint in production (always-on, runtime-checked) | Privileged auth bypass in a production app handling real billing data — assessed as failing a security audit |
| Toggle token via Azure app settings per CI run | Two app restarts per deploy pipeline; same privileged endpoint concern |
| Commit localhost auth state as a GitHub secret | Cookie `domain: localhost` is never sent to `timetracker-zak.azurewebsites.net` — was the previous broken approach |

**Proper resolution:** Staging environment (ADR-003 / TD3) with a dedicated Google OAuth app registration. Authenticated tests run against staging in CI.

---

## ADR-011: Showcase — zero changes to TimeTracker.Client

**Date:** 2026-06 — **Status:** Accepted — **Phase:** 11 (not yet built)

**Context:** `TimeTracker.Showcase` needs to render all existing WASM pages as a portfolio demo. The question was whether to modify `TimeTracker.Client` to accommodate showcase-specific requirements.

**Decision:** `TimeTracker.Client` is used as a read-only dependency. No modifications to any page, layout, or component in that project. The showcase's own `Program.cs` registers mock DI implementations instead of the HTTP services.

**Consequences:**
- ✅ `TimeTracker.Client` never needs to know the showcase exists — zero ongoing coupling
- ✅ Showcase may break when Client changes, but Client is never constrained by showcase needs
- ✅ `MockAuthenticationStateProvider` returns a hardcoded "Demo User" — satisfies all `[Authorize]` attributes without a login flow
- ❌ `TimeTracker.Client` uses `Microsoft.NET.Sdk.BlazorWebAssembly` (a runnable app SDK, not a class library SDK) — referencing one WASM app from another is non-standard; if build tooling rejects it at implementation time this decision must be revisited

---

## ADR-012: Showcase — in-memory persistence

**Date:** 2026-06 — **Status:** Accepted — **Phase:** 11 (not yet built)

**Context:** Mock services need some form of persistence. Three options were evaluated.

| Option | Complexity | Refresh persistence | Offline PWA foundation |
|--------|-----------|--------------------|-----------------------|
| **A — In-memory** | None | ❌ Resets | ❌ Would require rewrite |
| B — localStorage | Low | ✅ Survives | Partial (size-limited, sync) |
| C — IndexedDB/SQLite | Medium–high | ✅ Survives | ✅ Right foundation |

**Decision:** Option A — in-memory only. Data resets on browser refresh.

**Consequences:**
- ✅ Zero complexity — mock services are plain C# classes with no storage dependency
- ✅ Acceptable for a portfolio demo — visitors explore, not manage real data
- ❌ Refresh resets all demo data — acknowledged and accepted
- ❌ Not a foundation for offline PWA — if that becomes a goal, the mock store requires a rewrite

---

## ADR-013: Showcase — demo watermark in App.razor

**Date:** 2026-06 — **Status:** Accepted — **Phase:** 11 (not yet built)

**Context:** Showcase visitors need to know they are using mock data, not the live system.

**Decision:** A "Demo Mode" banner is rendered above the `<Routes />` outlet in `TimeTracker.Showcase`'s own `App.razor`. Nothing in `TimeTracker.Client` is modified (see ADR-011).

**Consequences:**
- ✅ Banner is entirely outside `Client` — zero regression risk to the production app
- ✅ Impossible to miss — renders on every page

---

## ADR-015: Showcase static assets isolated to `wwwroot-showcase/`

**Date:** 2026-06 — **Status:** Accepted — **Phase:** 11 — **Tracks:** [TD22](technical-debt.md#cicd--testing)

**Context:** The showcase SPA hosting files (`index.html`, `404.html`, `showcase-app.css`) were initially placed in `TimeTracker.Client/wwwroot/`. Because `TimeTracker.Web` references `TimeTracker.Client`, the Blazor static web asset pipeline merges all `wwwroot/` content from referenced projects into the host's serving root. Any change to these files updated asset fingerprints (`blazor.boot.json`), staling the running dev server and causing spurious pre-push Playwright failures.

**Options considered:**

| Option | Prevents dev-server fingerprint churn | Excluded from hosted-mode publish |
|--------|--------------------------------------|----------------------------------|
| `CopyToPublishDirectory="Never"` | ❌ Still fingerprinted at build time | ✅ Excluded from publish only |
| `Content Remove` behind MSBuild condition | ✅ Files invisible to SDK in normal builds | ✅ |
| Separate `wwwroot-showcase/` folder + conditional mapping | ✅ Default glob never captures them | ✅ |

**Decision:** Move all showcase hosting files to `TimeTracker.Client/wwwroot-showcase/`. A conditional `ItemGroup` in the csproj maps them into the publish output only when `-p:Showcase=true` is passed. `#if SHOWCASE` (C# preprocessor) continues to gate the mock DI registrations — both flags are passed together in CI: `-p:Showcase=true -p:DefineConstants=SHOWCASE`.

**Consequences:**
- ✅ Showcase file changes never touch the `wwwroot/` asset pipeline — no fingerprint churn, no dev-server restarts
- ✅ Intent is explicit: `wwwroot-showcase/` is visually distinct from the real app's `wwwroot/`
- ✅ Default content glob never accidentally picks up showcase files
- ❌ Two MSBuild flags required for showcase publish (`Showcase=true` + `DefineConstants=SHOWCASE`)
- ❌ Requires researcher verification: `TargetPath` on `Content` items must correctly map into `wwwroot/` in the publish output — verified against SDK source (`DefineStaticWebAssets.cs`)

---

## ADR-014: Showcase — GitHub Pages deployment

**Date:** 2026-06 — **Status:** Accepted — **Phase:** 11 (not yet built)

**Context:** The showcase is static WASM — it needs a static file host. GitHub Pages is free and the repository is already public.

**Decision:** Deploy to `zkarachiwala.github.io/TimeTracker` via a `showcase` job in `deploy.yml`, publishing to the `gh-pages` branch. Base href `/TimeTracker/` set at publish time. `index.html` copied to `404.html` for SPA routing.

**Constraints verified at decision time:**
- GitHub Pages requires a public repository on a free personal account — `TimeTracker` is already public ✓
- 1 GB size limit, 100 GB/month bandwidth — no risk for a portfolio app ✓
- Source: [GitHub Pages limits](https://docs.github.com/en/pages/getting-started-with-github-pages/github-pages-limits)

**Consequences:**
- ✅ Zero cost, no additional infrastructure
- ✅ `showcase` job is fully isolated — no Azure credentials, cannot affect the production deploy
- ❌ GitHub Pages does not support custom headers or server-side redirects — SPA routing workaround (`404.html`) is required
- ❌ Sub-path deployment (`/TimeTracker/`) requires correct `<base href>` — must be set at publish time, not hardcoded

---

## ADR-016: Playwright — full suite pre-push, CI smoke test only

**Date:** 2026-06 — **Status:** Accepted — **Supersedes:** [ADR-010](#adr-010-playwright-ci-auth--unauthenticated-tests-only-in-ci) — **Tracks:** [TD6](technical-debt.md#cicd--testing)

**Context:** ADR-010's approach (unauthenticated tests only in CI, auth state captured manually) broke immediately — the 1-day cookie TTL meant the stored GitHub secret expired overnight, the `PLAYWRIGHT_AUTH_STATE_B64` secret had to be recaptured manually before every CI run, and all authenticated tests were silently skipped in CI regardless. There is no staging environment (ADR-003); the only ASP.NET Core `Development` environment is `localhost`.

**Decision:** Full authenticated Playwright suite runs locally via the pre-push hook. CI runs a smoke test only — curl the production login page and assert HTTP 200. This is the correct split given the infrastructure constraints.

**How it works:**
- `GlobalSetup.cs` (`[SetUpFixture]`) starts the app automatically if not running, then calls `/api/dev/login` (a Development-only endpoint) via Playwright's `APIRequestContext` to obtain a fresh auth cookie. `dotnet test` is the only command needed — no manual steps, no pre-generated tokens to capture or rotate by hand. (As of #341, the endpoint additionally requires a `DevTools:LoginToken` header as defense-in-depth against a misconfigured `ASPNETCORE_ENVIRONMENT`; `AppFixture.cs` reads the same config value the app does, so this remains fully automated — nothing for a human to type or keep in sync.)
- The pre-push hook runs the full suite when app code changes. Doc-only or test-only pushes skip it.
- CI (`deploy.yml` `smoke` job) curls `https://timetracker-zak.azurewebsites.net/login` after deploy and fails the pipeline if it does not return HTTP 200.

**Why not run authenticated tests in CI:**
- `/api/dev/login` is only available when `ASPNETCORE_ENVIRONMENT=Development` — it is not present in production
- Running a Development-mode app in CI just for Playwright would require a separate service container with a database, migrations, seeded admin user, and Google OAuth configuration — that is a staging environment
- The smoke test is sufficient to confirm the deploy succeeded; functional regression is caught by the pre-push hook before the code ever reaches CI

**If a staging environment is added (resolves TD3):**
1. Deploy the staging app with `ASPNETCORE_ENVIRONMENT=Development` and a seeded admin user
2. Point `PLAYWRIGHT_BASE_URL` at the staging URL in the CI workflow
3. The `GlobalSetup` will call `/api/dev/login` on staging, capture auth, and run the full suite in CI
4. The pre-push hook can be removed or kept as a fast local gate
5. Remove the `smoke` job and replace with `dotnet test TimeTracker.Playwright` in the CI pipeline

**Consequences:**
- ✅ `dotnet test` is fully automated — no manual token capture, no expiring secrets
- ✅ CI is reliable — smoke test cannot expire or fail due to auth state rot
- ✅ `PLAYWRIGHT_AUTH_STATE_B64` GitHub secret can be deleted
- ❌ Authenticated regression tests do not run in CI — a broken authenticated page can reach production if the developer skips the pre-push hook (e.g. `git push --no-verify`)
- ❌ The pre-push hook adds ~90 seconds to every push that touches app code (app startup + test run)

---

## ADR-018: Defence-in-depth for API query abuse — pagination cap + global rate limiting + cancellation tokens

**Date:** 2026-06 — **Status:** Accepted

**Context:** Three compounding vulnerabilities were identified in the API layer:

1. The `limit` parameter on paginated endpoints is caller-controlled with no server-side maximum — a caller can request an arbitrarily large result set in a single request.
2. Two unbounded `/all` endpoints (`/year/{year}/all`, `/project/{projectId}/all`) exist to serve the reports page and have no row limit at all.
3. No cancellation tokens are used — if a client disconnects mid-request, the server continues executing EF Core queries and holding SQL connections to completion.
4. Rate limiting was applied to auth endpoints only; all data endpoints were unprotected.

A stolen cookie combined with rapid-fire requests to the unbounded endpoints would exhaust the Azure SQL free-tier connection pool (75-connection limit) with no circuit breaker.

**Decision:** Three independent layers, implemented in order:

| Layer | What it does | Issue |
|-------|-------------|-------|
| Server-side pagination cap | `Math.Min(limit, 200)` in `ToWrapper` — caps cost of any single paginated request | #116 |
| Global rate limiting | Default policy (120 req/min) covers all endpoints; tighter explicit policy (10 req/min) on `/all` endpoints | #100 |
| Cancellation tokens | `CancellationToken` threaded through all service methods and EF Core calls — aborted requests release SQL connections immediately | #115 |

Each layer is independently valuable but they work together: the cap limits per-request cost, rate limiting limits request frequency, and cancellation tokens ensure abandoned requests don't linger.

**Why not just rate limiting:** Rate limiting controls frequency but not the cost of a single request that gets through. A 120/min limit still allows 120 expensive unbounded queries per minute.

**Why not just cancellation tokens:** Cancellation tokens release resources on disconnect but don't prevent an attacker who stays connected from hammering the endpoint.

**Why global default over per-endpoint decoration for rate limiting:** The endpoint count may grow; a global default ensures new endpoints are covered automatically. Named policies on the `/all` endpoints and auth endpoints override the default where a tighter limit is needed.

**Consequences:**
- ✅ Layered protection — no single missing piece leaves the app fully exposed
- ✅ Each layer is independently useful and teaches a transferable pattern
- ✅ Global rate limiting default prevents accidentally unprotected new endpoints
- ❌ `Math.Min(limit, 200)` silently truncates large requests — callers receive fewer records than requested with no error. Acceptable for a personal app; a public API would return 400 Bad Request instead.
- ❌ Cancellation tokens require threading through all service method signatures — largest refactor of the three

---

## ADR-017: Cloudflare free plan over paid CDN/WAF

**Date:** 2026-06 — **Status:** Accepted — **Tracks:** [TD21](technical-debt.md#cdn--networking)

**Context:** This decision was based on the incorrect assumption that a custom domain (`timetracker.dzk.com.au`) could be pointed at the app via Cloudflare. Two blockers make this unworkable at zero cost: (1) Azure App Service F1 free tier does not natively support custom domains, and (2) Cloudflare free tier URL redirections do not function as needed. The production URL has always been `https://timetracker-zak.azurewebsites.net`.

**Decision:** No CDN/WAF layer. The app is served directly from Azure App Service at `timetracker-zak.azurewebsites.net`. Azure provides TLS termination via the default `*.azurewebsites.net` certificate at no cost.

**Consequences:**
- ✅ Zero cost — consistent with ADR-003 zero-cost hosting constraint
- ❌ No CDN caching or DDoS mitigation
- ❌ No WAF
- ❌ No custom domain

**Upgrade path:** A custom domain and CDN/WAF (Cloudflare or Azure Front Door) become available by upgrading App Service to at least the Basic (B1) tier.

---

## ADR-019: Serilog + /health endpoint + UptimeRobot over Application Insights

**Date:** 2026-06 — **Status:** Accepted — **Tracks:** [TD23](technical-debt.md#observability), [TD26](technical-debt.md#infrastructure--compute)

**Context:** #97 required structured logging, a health check endpoint, and uptime monitoring. Application Insights is the natural Azure APM choice, but the current workspace-based model stores data in Log Analytics with pay-as-you-go pricing — no free monthly data allowance. Free hosting is a hard constraint ([ADR-003](#adr-003-zero-cost-hosting-azure-f1--azure-sql-free)).

**Options considered:**

| Option | Cost | Structured logs | Distributed tracing | Uptime monitoring |
|--------|------|----------------|---------------------|-------------------|
| **Serilog → console + UptimeRobot** | $0 | ✅ JSON stdout | ❌ | ✅ (free tier) |
| Application Insights | Pay-as-you-go per GB | ✅ | ✅ | ✅ |
| OpenTelemetry → Grafana Cloud | $0 (free tier) | ✅ | ✅ | ✅ |

**Decision:** Serilog with structured JSON console output (Azure App Service captures stdout and makes it queryable in the portal), a `/health` endpoint backed by EF Core DB connectivity checks, and UptimeRobot (free tier) monitoring `/health` externally. Application Insights deferred due to cost. OpenTelemetry → Grafana Cloud tracked as the future path in [#121](https://github.com/zkarachiwala/TimeTracker/issues/121).

**External monitoring service — options considered:**

All four services have a genuine free tier. Cost was therefore not the differentiator; the decision turned on maturity, interval, and feature set.

| Service | Free check interval | Free monitors | Established | Notes |
|---------|---------------------|---------------|-------------|-------|
| **UptimeRobot** | 5 min | 50 | 2010 | Industry default; status pages included on free tier |
| Freshping | 1 min | 50 | 2017 | Faster interval; Freshworks product (vendor lock-in risk) |
| Better Stack | 3 min | 10 | 2021 | Better incident management UI; newer, fewer references |
| StatusCake | 5 min | Unlimited | 2012 | More monitors but fewer community references |

**Why UptimeRobot:** Longest-established free monitoring service (15+ years), most community documentation, status pages included on the free tier, and 50 monitors is more than sufficient. The 5-minute interval is the free-tier minimum for all comparable services except Freshping. Freshping's 1-minute interval is better but Freshworks is a large SaaS vendor adding a dependency that could change the free tier terms; UptimeRobot's free tier has been stable for many years.

**Consequences:**
- ✅ Zero cost — structured logs available in Azure App Service log stream and deployments blade
- ✅ `/health` endpoint enables external monitoring and gives a reliable readiness signal
- ✅ Serilog is the .NET industry standard — high transferable skill value
- ❌ No distributed tracing or correlation IDs — individual requests cannot be traced end-to-end
- ❌ No performance baselines or alerting on error spikes (UptimeRobot only alerts on downtime, not degradation)
- ❌ Log retention is limited to what Azure App Service log stream keeps (short-lived); no queryable log store

**Update — 2026-06: UptimeRobot disabled**

The UptimeRobot monitor was paused after discovering it exhausted the Azure F1 60 CPU-min/day quota. A 5-minute ping prevents the .NET process from going idle — the process stays alive 24/7 and accumulates enough baseline CPU (GC, background threads, request processing) to exceed the daily limit even with no real user traffic. This conflict between F1's CPU quota and always-on monitoring was not identified at design time.

The `/health` liveness endpoint remains in place (correct to keep — useful for manual diagnostics and ready for monitoring if the app ever moves off F1). UptimeRobot monitoring should not be re-enabled while the app stays on F1. See [TD26](technical-debt.md#infrastructure--compute).

---

## ADR-020: SQL Server Row-Level Security + audit trail

**Date:** 2026-06 — **Status:** Accepted — **Supersedes:** [TD19](technical-debt.md#security)

**Context:** Data isolation was enforced only at the service layer (`IUserContextService`). A bug in the service layer, or direct `DbContext` access bypassing the service, could expose cross-user data. SQL Server Row-Level Security (RLS) is available on the free Azure SQL tier at zero cost.

**Decision:** Add RLS filter predicates to `TimeEntries`, `ProjectUsers`, and `Projects`. Add audit trail columns (`CreatedBy`, `UpdatedBy`, `DeletedBy`) to all entities via `SaveChangesAsync` override in `TimeTrackerDataContext`.

**How it works:**

- `UserSessionContextInterceptor` (`DbCommandInterceptor`) sets `SESSION_CONTEXT(N'UserId')` before every EF Core command. This fires per-command (not per-connection) because SQL Server connection pooling reuses physical connections without resetting session context.
- Three SQL Server predicate functions in the `app` schema:
  - `fn_filter_by_user_id` — reused for `TimeEntries` and `ProjectUsers` (direct `UserId` column)
  - `fn_filter_projects_by_user` — EXISTS join into `ProjectUsers` (Projects have no direct `UserId`)
- `SECURITY POLICY` on each table with `STATE = ON`
- Audit columns (`CreatedBy`, `UpdatedBy`, `DeletedBy`) populated in `TimeTrackerDataContext.SaveChangesAsync` from `IHttpContextAccessor`

**db_owner bypass (intentional):**

SQL Server exempts `db_owner` and `sysadmin` members from RLS by design. Local development uses `sa` (sysadmin), so policies are bypassed locally. Production uses Managed Identity with `db_datareader + db_datawriter` only — RLS is fully enforced there. This is the correct split: local dev has unrestricted access; production is locked down.

> **Correction (2026-07):** the paragraph above is factually wrong and is kept only as a record of what was believed at the time. SQL Server does **not** exempt `db_owner` or `sysadmin` from RLS filter predicates — [Microsoft's documentation](https://learn.microsoft.com/en-us/sql/relational-databases/security/row-level-security) states that a `dbo` user, a `db_owner` member or the table owner is filtered like anyone else. This repository's own history proves it: the original migration (`20260615211758_AddAuditTrailAndRowLevelSecurity`) had no exemption clause, and `20260628064918_ExemptDbOwnerFromRls` was written specifically because `sa` *was* being filtered.
>
> The conclusion drawn ("local bypasses, production enforces") was nonetheless accurate — but because of a clause we wrote, not a property of SQL Server. That exemption has since been replaced by the explicit `rls_bypass` role — see [ADR-033](#adr-033-named-rls_bypass-role-over-blanket-db_owner-rls-exemption) — and local development now enforces RLS the same as production. See `docs/rls-security-model.md`.

**Permission requirements for migration:**

The EF Core migration creates SQL functions and security policies. The app DB user requires two one-time grants (see `azure-deployment.md` Step 5b):
```sql
GRANT CREATE FUNCTION TO [timetracker-zak];
GRANT ALTER ANY SECURITY POLICY TO [timetracker-zak];
```
These are not in `db_datareader`/`db_datawriter`. Without them the migration fails at the RLS step.

**Local RLS verification:**


Because `sa` bypasses RLS, cross-tenant isolation cannot be verified locally with the default dev login. `RlsIntegrationTests` in `TimeTracker.Tests` provides three tests that:
1. Seed data via an admin (`sa`) connection
2. Create a temporary `timetracker_rls_test` login with `db_datareader + db_datawriter` only
3. Assert that querying as that login with `SESSION_CONTEXT` set to User A returns only User A's rows

Enable with: `SQL_SERVER_RLS_TESTS=true SQL_SERVER_ADMIN_CONNECTION=... SQL_SERVER_APP_CONNECTION=...`

**Clients not included:**

`Clients` has no direct `UserId` column and is linked to users via Projects → ProjectUsers (two hops). The service layer already scopes client access through projects. Applying RLS to `Clients` requires a multi-hop predicate that adds complexity with low additional security benefit at current scale. Deferred.

**Consequences:**

- ✅ Defence in depth — data isolation holds even if `IUserContextService` is bypassed
- ✅ Audit trail on all entities — who created, updated, and soft-deleted each record
- ✅ RLS is a standard enterprise pattern — high transferable skill value
- ✅ Zero cost — Azure SQL free tier supports RLS natively
- ❌ One extra `sp_set_session_context` round-trip per EF Core command (~0.1ms on localhost; negligible on Azure SQL in the same region)
- ❌ `sa` bypass means local dev cannot directly observe RLS filtering — requires opt-in integration tests
- ❌ `Clients` table not covered — service-layer isolation remains the only guard there

---

## ADR-021: Nightly `.bacpac` export to private GitHub repo

**Date:** 2026-06 — **Status:** Accepted — **Closes:** [#104](https://github.com/zkarachiwala/TimeTracker/issues/104)

**Context:** Azure SQL free tier provides only 7-day automated backup retention (see [ADR-003](#adr-003-zero-cost-hosting-azure-f1--azure-sql-free), [TD4](technical-debt.md#infrastructure--compute)). A longer-lived export was needed. Free hosting is a hard constraint.

**Options considered:**

| Option | Cost | Private by default | Notes |
|--------|------|--------------------|-------|
| **GitHub Actions → private repo** | $0 | ✅ | Fine-grained PAT scoped to one repo; no extra infrastructure |
| GitHub Actions → artifact | $0 | ❌ | Artifacts on public repos are publicly downloadable by anyone — not safe for personal data |
| Azure Blob Storage | ~$0.02/GB/month | ✅ | No true free tier; requires Storage Account and SAS token management |
| Azure SQL long-term retention | Paid tier only | ✅ | Not available on the free offer |

**Decision:** Export a `.bacpac` nightly via GitHub Actions to a dedicated private repository (`TimeTracker-backups`). Keep a rolling 30-day window; files older than 30 days are deleted before each commit.

**Credential model — why this specific setup:**

- **OIDC instead of a client secret** — the deploy SP already uses OIDC (no stored secrets, see [ADR-032](#adr-032-oidc-over-publish-profile-for-github-actions--azure-deploy-auth)); consistency and no secret rotation burden.
- **Dedicated SP (`timetracker-github-backup`)** — separate from the deploy SP so that if the backup credential is ever compromised it cannot deploy code.
- **Custom Azure RBAC role (firewall write/delete only)** — the SP needs to open and close a SQL firewall rule for the runner's ephemeral IP. The minimum built-in role that covers this (`SQL Server Contributor`) also grants the ability to modify the SQL server itself. A custom role with only `firewallRules/write` + `firewallRules/delete`, scoped to the SQL server resource, is the correct minimum.
- **~~`db_owner` on the database~~ `db_ddladmin` + `db_datareader` + `rls_bypass`** *(revised 2026-07, see [ADR-033](#adr-033-named-rls_bypass-role-over-blanket-db_owner-rls-exemption))* — two constraints drive this: (1) SqlPackage requires `DBCC SHOW_STATISTICS` to analyse indexes, which requires `db_owner` or `db_ddladmin`; `db_datareader` alone is insufficient. (2) RLS filter policies block all rows for a connection with no `SESSION_CONTEXT`, so the export needs an exemption or it produces empty tables.
  <br><br>
  Constraint (2) was originally solved with `db_owner`, on the incorrect belief that `db_owner` is exempt from RLS by design — it is not; it was exempt only because the predicates named it. Membership of the `rls_bypass` role now covers (2) explicitly, leaving only (1), which `db_ddladmin` satisfies. This is a real reduction: `db_owner` can manage role membership and so could add itself to `rls_bypass`; `db_ddladmin` cannot self-elevate. It also resolves the "worth reviewing" caveat recorded below.
- **~~Fine-grained PAT~~ GitHub App installation token for the repo push** *(revised 2026-10, see [ADR-039](#adr-039-github-app-installation-token-over-fine-grained-pat-for-the-backup-push))* — originally: OIDC cannot push to GitHub; a PAT is required. A fine-grained PAT scoped to `TimeTracker-backups` with `contents: write` only is the minimum possible credential. It cannot read or write any other repository.
- **Private repo over artifact** — GitHub Actions artifacts on public repositories are downloadable by any unauthenticated user. A `.bacpac` contains all user data; a private repository is the correct boundary.

**Consequences:**
- ✅ Zero cost — GitHub Actions minutes and private repos are free under the personal plan
- ✅ No stored client secrets anywhere — OIDC for Azure, fine-grained PAT for GitHub
- ✅ Backup credential is isolated — cannot deploy code or access any Azure resource other than firewall rules on one SQL server
- ✅ 30-day rolling retention is managed automatically — no manual cleanup
- ❌ ~~Fine-grained PATs expire (maximum 1 year) — requires a calendar reminder to rotate `BACKUP_REPO_TOKEN` annually~~ — this is exactly what broke: the PAT expired and backups failed silently for a week ([#441](https://github.com/zkarachiwala/TimeTracker/issues/441)). Resolved by [ADR-039](#adr-039-github-app-installation-token-over-fine-grained-pat-for-the-backup-push)
- ❌ `db_owner` on the database is broader than ideal — necessary given SqlPackage and RLS constraints, but worth reviewing if either changes in a future SqlPackage version

---

## ADR-022: EF Core `MigrateAsync()` at startup

**Date:** 2026-06 — **Status:** Superseded by [ADR-031](#adr-031-pipeline-migrations--least-privilege-app-identity-supersedes-adr-022) (2026-07)

> **Superseded:** this decision's trade-off was accepted on the grounds of operational simplicity and being safe under Azure F1's single-instance hosting — the multi-instance race it flags below never occurred. It was superseded for an unrelated reason: keeping the app's runtime identity able to run `MigrateAsync()` required granting it `CREATE FUNCTION` and `ALTER ANY SECURITY POLICY`, which meant the app could disable the RLS policies protecting its own data (see ADR-031). The original reasoning below is left intact for history.

**Context:** EF Core migrations need to reach the production database whenever schema changes are deployed. Options are: run migrations manually, add a migration step to the CI/CD pipeline, or call `MigrateAsync()` in `Program.cs` so the app migrates itself on startup.

**Decision:** Call `Database.MigrateAsync()` for both `TimeTrackerDataContext` and `IdentityDataContext` during app startup in `Program.cs`.

**Options considered:**

| Option | Effort | Risk |
|--------|--------|------|
| **`MigrateAsync()` at startup** | Zero — already in place | Race condition on multi-instance deploy |
| CI/CD pipeline step (`dotnet ef database update`) | Low — one workflow step | Requires prod connection string as CI secret |
| Manual (`dotnet ef database update` or SQL script) | High — manual step on every deploy | Human error; easy to forget |

**Consequences:**
- ✅ Zero operational overhead — migrations are automatic on every deploy
- ✅ No secrets needed in CI — the app already has DB credentials via Azure App Service config
- ✅ Correct for single-instance hosting (Azure F1 runs one instance at a time)
- ❌ If two instances start simultaneously (e.g. during a slot swap or scale-out), they can race on the same migration — one will fail with a constraint violation
- ❌ App startup is blocked until migrations complete — acceptable for a personal app, wrong for high-availability services

**Why the trade-off is acceptable:** Azure F1 is single-instance by definition. There is no slot swap or scale-out. The race condition cannot occur at current hosting tier. If the app ever moves to a paid tier with multiple instances, this decision should be revisited and replaced with a pipeline migration step.

---

## ADR-023: Single-tenant architecture — one company, shared data

**Date:** 2026-06 — **Status:** Accepted

**Context:** The system is built for a single company whose employees are the users. All users within that company share the same projects, clients, and time-entry data. The question arose whether multi-tenancy (company-level segregation) should be introduced as part of adding user management (#95).

**Decision:** The system remains explicitly single-tenant. There is no `Company` or `Tenant` entity. All authenticated users operate within the same data space.

**Multi-tenancy is explicitly out of scope.** If the system were ever extended to serve multiple companies it would require:
- A `Company` (tenant) entity with a global admin who bootstraps each tenant
- Foreign keys from every table to `CompanyId`
- Row-level security or query filters on every query
- Separate OAuth app registrations per tenant
- A complete redesign of the bootstrap and onboarding flow

This is a foundational change, not an incremental one. It is not justified for the current use case.

**What this means for the current design:**
- Projects and clients are not confidential between colleagues — all authenticated users can see all projects and clients
- `ProjectUser` controls who can *log time* against a project, not who can *see* it
- Reports and time entries remain user-scoped (you see your own time only)
- User management (adding users, assigning roles) is handled by the Admin UI — see [ADR-024](#adr-024-projectuser-as-time-allocation-gate--orphaned-reference-pattern)

**Consequences:**
- ✅ Zero complexity overhead — no tenant ID on any query
- ✅ Simple user management — one admin, one user table, one set of projects
- ❌ Cannot serve multiple companies from the same instance — a second company would see the first company's data

---

## ADR-024: `ProjectUser` as time-allocation gate + orphaned reference pattern

**Date:** 2026-06 — **Status:** Accepted — **Tracks:** [#95](https://github.com/zkarachiwala/TimeTracker/issues/95)

**Context:** Adding multi-user support required deciding what `ProjectUser` membership controls. Two options: (a) gate *visibility* — only see projects you're assigned to; (b) gate *time allocation* — only log time against projects you're assigned to, but see all projects.

**Decision:** `ProjectUser` is a time-allocation gate only. All authenticated users can see all projects and clients. Only the time-entry project dropdown is restricted to assigned projects.

**Rationale:**
- Projects and clients are not confidential between colleagues (see [ADR-023](#adr-023-single-tenant-architecture--one-company-shared-data))
- A user removed from a project must still be able to see their historical entries and navigate to the project — hiding it would create unexplained gaps in their records
- Reports must reconcile — YTD totals and project breakdowns must account for all the user's entries including those on projects they are no longer assigned to

**Orphaned reference pattern for dropdowns:**

When a user has a time entry referencing a project they are no longer assigned to, that entry's project is an *orphaned reference* — valid historical data pointing to something no longer selectable. The dropdown handles this as follows:

| Scenario | Dropdown contents | Behaviour |
|----------|-------------------|-----------|
| New entry | Assigned projects only | All items selectable |
| Editing entry, project still assigned | Assigned projects only | All items selectable; can freely change project |
| Editing entry, project no longer assigned | Assigned projects + current project (disabled, labelled *"(not assigned)"*) | Can change to any assigned project; orphaned project is visible but not selectable |

This pattern — showing a disabled placeholder for the current value when the referenced item is no longer available — prevents blank or broken fields while preserving the constraint. It is used widely in SaaS tools (Jira archived sprints, Xero deleted accounts, GitHub removed labels). See [UI Patterns — Orphaned reference in dropdowns](architecture.md#orphaned-reference-in-dropdowns) for the implementation pattern.

**`GetAssignedProjects` vs `GetAllProjects`:**
- `GetAllProjects` — returns all non-deleted projects; used by project list page, project detail page, and reports
- `GetAssignedProjects` — returns only projects where `ProjectUser.UserId == currentUser`; used exclusively by the time-entry form project dropdown

**Consequences:**
- ✅ Historical entries always visible and correctly labelled
- ✅ Reports reconcile — all user entries included regardless of current assignment
- ✅ Clear, auditable gate — project assignment is about time allocation, not data access
- ❌ A removed user can still navigate to the project detail page and see their own entries there — this is intentional and correct

---

## ADR-025: `PublicHoliday` for AU public holiday resolution

**Date:** 2026-06 — **Status:** Accepted — **Closes:** [#137](https://github.com/zkarachiwala/TimeTracker/issues/137) — **Tracks:** [TD25](technical-debt.md#business-rules)

**Context:** Issue #137 introduced award rates — a secondary billing rate applied automatically on weekends and public holidays. Weekend detection is trivial (`DayOfWeek`). Public holiday detection requires a data source.

**Options considered:**

| Option | Pros | Cons |
|--------|------|------|
| **`PublicHoliday` NuGet (MIT)** | Free, open-source, no key, offline, AU + state support, 6.6M downloads, actively maintained | NuGet dependency |
| `Nager.Date` NuGet | Well-known, AU support | **Rejected** — v2.22 requires a GitHub sponsor license key; throws `LicenseKeyException` at runtime without one. Not free. |
| Hardcoded DB seed table | Full control, editable | Manual update each year, migration required |
| Public holiday API | Always current | External dependency, rate limits, potential cost |

**Decision:** Use [`PublicHoliday`](https://github.com/martinjw/holiday) by martinjw (MIT licence, v3.13.0). Holiday resolution is a pure in-process call via `new AustraliaPublicHoliday().IsPublicHoliday(date)` — no network hop, no API key, no DB table to maintain. National AU holidays only for the initial implementation.

**Scope limitation:** Only national Australian public holidays are resolved at launch. State/territory holidays are supported by the library (`AustraliaPublicHoliday` accepts a state enum) but not enabled until the jurisdiction question is resolved — see [TD25](technical-debt.md#business-rules).

**Consequences:**
- ✅ Zero cost — MIT-licensed, resolves offline
- ✅ No DB schema or migration for holiday data
- ✅ Covers the core use case (national AU holidays) immediately
- ✅ State support is built in — enabling it requires only passing a state enum once TD25 is resolved
- ❌ State-level holidays not covered until TD25 is resolved
- ❌ Adds one NuGet dependency to `TimeTracker.Web`

---

## ADR-026: xUnit over NUnit for Playwright + new bUnit component layer

**Date:** 2026-06 — **Status:** Accepted — **Issue:** [#155](https://github.com/zkarachiwala/TimeTracker/issues/155)

**Context:** `TimeTracker.Playwright` was written in NUnit (the original Phase 9 choice). During the #146 nav rail work, a teardown hang was diagnosed: Playwright NUnit's `WorkerAwareTest.WorkerTeardown` calls `Browser.CloseAsync()` with no timeout. When a CDP operation leaves the connection in a stuck state, the whole test process hangs indefinitely. The fix — per-test `Page.CloseAsync().WaitAsync(10s)` in the base class — worked around the immediate symptom, but the root cause (synchronous NUnit teardown fighting async Playwright transport) remained.

Separately, the service layer tests in `TimeTracker.Tests` already use xUnit — the industry-standard for .NET (used by Microsoft for ASP.NET Core, EF Core, and their own libraries). Having NUnit only in the Playwright project created a two-framework inconsistency.

**Decision:** Migrate `TimeTracker.Playwright` from NUnit to xUnit (`Microsoft.Playwright.Xunit`). Add a new `TimeTracker.ComponentTests` project using xUnit + bUnit for Blazor component-layer tests.

**Changes:**
- `[SetUpFixture]` / `[OneTimeSetUp]` / `[OneTimeTearDown]` → xUnit `ICollectionFixture<AppFixture>` with `[CollectionDefinition("App")]`
- `[SetUp]` / `[TearDown]` → `override InitializeAsync()` / `override DisposeAsync()` via xUnit's `IAsyncLifetime`
- `[Test]` → `[Fact]`; `[TestFixture]` removed; `[Explicit]` → `[Fact(Skip = "...")]`
- `Assert.Ignore()` for conditional skips → `[SkippableFact]` + `Skip.If()` (`Xunit.SkippableFact` package)
- `NUnit.RunSettings` `<NUnit>` section → `xunit.runner.json` (`stopOnFail`, `parallelizeTestCollections: false`)
- New `TimeTracker.ComponentTests` project: xUnit + bUnit; `MudBlazorContext` base class wires MudBlazor services + `MudPopoverProvider`; initial tests for `EntryRow` (10 tests) and `ProjectCard` (11 tests)

**Consequences:**
- ✅ Consistent xUnit across all three test layers
- ✅ `IAsyncLifetime` lifecycle has no synchronous teardown — eliminates the NUnit/Playwright async mismatch
- ✅ `ICollectionFixture` is the idiomatic xUnit pattern for shared one-time setup (app start + auth)
- ✅ bUnit component tests cover UI state and rendering logic without a browser — fast, deterministic
- ❌ bUnit cannot test full user journeys or network behaviour — Playwright E2E remains necessary for those

**Note on ADR-010/ADR-016:** Both decisions reference NUnit-specific implementation details (`[SetUpFixture]`, `[OneTimeSetUp]`, `Assert.Ignore()`). Those patterns are now superseded by the xUnit equivalents described above. The architectural decisions in ADR-010/ADR-016 (CI auth strategy, smoke test only in CI) are unchanged.

---

## ADR-027: Showcase CSS unified via MSBuild

**Date:** 2026-06 — **Status:** Accepted — **Issue:** [#159](https://github.com/zkarachiwala/TimeTracker/issues/159)

**Context:** The showcase app (GitHub Pages) maintained a separate `wwwroot-showcase/css/showcase-app.css` copied manually from `TimeTracker.Web/wwwroot/css/app.css`. Between June 9 and June 21, `app.css` gained 51 lines of CSS (nav rail mini/closed state, mobile flash fix, calendar styles) that were never copied to `showcase-app.css`. The result: nav rail icon centering and calendar layout were broken in the showcase.

The structural problem: two files with no automated link. Every CSS change required a manual copy that could be — and was — forgotten.

**Decision:** Delete `showcase-app.css`. Have MSBuild copy `TimeTracker.Web/wwwroot/css/app.css` into the showcase publish output as `wwwroot/css/app.css` using a conditional `<Content>` ItemGroup gated on `-p:Showcase=true`. Update `wwwroot-showcase/index.html` to reference `css/app.css`. Add `ShowcaseFixture` + `ShowcaseTests` to `TimeTracker.Playwright` to catch regressions in showcase routing and rendering.

**Consequences:**
- ✅ Single CSS file to maintain — `app.css` changes automatically apply to the showcase with no extra steps
- ✅ MSBuild cross-project file reference is standard and supported; no custom build targets needed
- ✅ Showcase smoke tests (Part 2 of `docs/testing-strategy.md`) catch broken routing and rendering regressions
- ❌ Showcase always gets all CSS even if a feature is hidden behind `#if SHOWCASE`; acceptable trade-off (unused CSS has zero visible effect)

---

## ADR-028: Testcontainers for RLS and migration smoke tests

**Date:** 2026-06 — **Status:** Accepted — **Issue:** [#161](https://github.com/zkarachiwala/TimeTracker/issues/161)

**Context:** `RlsIntegrationTests` required three environment variables and silently passed (via early return) in CI and remote sessions — RLS policy correctness was never automatically verified. There was also no automated check that EF Core migrations applied cleanly; a broken migration would only fail at production deploy time.

Both problems share the same root cause: the tests needed a real SQL Server instance but had no portable way to get one. Testcontainers is also a widely-used industry pattern for database-integration testing, and learning it here is a direct transferable skill — an additional reason to adopt it even on a personal app where the coverage gap could have been tolerated.

**Decision:** Add `Testcontainers.MsSql` to `TimeTracker.Tests`. A `SqlServerFixture` (`ICollectionFixture<SqlServerFixture>`) starts one SQL Server container per test session, applies both EF migrations (setup for RLS tests), and exposes the admin connection string. Container-dependent tests are tagged `[Trait("Category", "Container")]` so the fast development loop remains Docker-free. CI (`ubuntu-latest`) has Docker — container tests run there without any infrastructure changes.

**Alternatives considered:**
- **Env var opt-in (status quo):** Silent green in CI; no real coverage guarantee.
- **Separate `TimeTracker.ContainerTests` project:** Cleaner isolation, but more project setup overhead and a third test command to maintain. Not worth it for five tests.
- **Accept Docker in the fast loop:** Simpler (no trait filter), but breaks fast feedback in remote Claude Code sessions where Docker is unavailable.

**Consequences:**
- ✅ RLS policy correctness is verified in CI on every PR — no silent skips
- ✅ Both EF migration chains (`TimeTrackerDataContext` + `IdentityDataContext`) are smoke-tested from scratch
- ✅ Fast dev loop (`--filter "Category!=Container"`) remains Docker-free for remote sessions
- ✅ `[Trait("Category", "Container")]` is idiomatic xUnit and scales to any future Docker-dependent tests
- ❌ First CI run pulls the SQL Server 2022 Docker image (~1.5 GB); cached on subsequent runs
- ❌ Container startup adds ~10–20 s to the full test run (not the filtered fast run)

---

## ADR-029: Dev container + Docker Compose despite single-user app scope

**Date:** 2026-06 — **Status:** Accepted — **Issue:** [#162](https://github.com/zkarachiwala/TimeTracker/issues/162)

**Context:** For a single-user timetracking app, a dev container and Docker Compose are objectively unnecessary. The app runs fine with a local SQL Server and `dotnet run`. The only person onboarding is the developer who built it. There is no "works on my machine" problem to solve.

However, this project has two equally weighted goals: building a practical app and developing transferable skills. Dev containers and Docker Compose are industry-standard — they appear on every non-trivial professional .NET project. Understanding container networking, service dependencies, health checks, named volumes, and environment variable injection are skills that cannot be learned without hands-on use.

**Decision:** Implement a VS Code dev container backed by Docker Compose (SQL Server + app services). This becomes the primary development environment, not a secondary option left unused. The implementation is documented as a reusable skill file (`~/.claude/skills/dotnet-devcontainer.md`) so the patterns transfer to future projects.

This results in three SQL Server instances across the project lifecycle:
- Local SQL Server — legacy local dev outside the container
- Dev container SQL Server — primary dev environment going forward
- Testcontainers SQL Server — container tests only (ADR-028)

**Alternatives considered:**
- **Keep local-only dev:** Simpler, zero overhead, adequate for a personal app. Rejected because it offers no learning on industry-standard tooling.
- **Use Codespaces as primary:** The `.devcontainer` spec works in Codespaces, but Google OAuth redirect URIs change per codespace instance and the free tier (120 core-hours/month) is likely insufficient for daily use. Local dev container avoids both constraints.

**Consequences:**
- ✅ Hands-on learning of Docker Compose, container networking, health checks, named volumes, and env var injection
- ✅ The devcontainer spec doubles as Codespaces support for free — no extra work
- ✅ Patterns extracted into a reusable skill file applicable to any future .NET project
- ❌ Three SQL Server instances in a single-developer project — acknowledged overhead, justified by distinct educational purpose of each

---

## ADR-030: HTTP-only inside the dev container

**Date:** 2026-06 — **Status:** Accepted — **Issue:** [#162](https://github.com/zkarachiwala/TimeTracker/issues/162)

**Context:** .NET dev certificates (`dotnet dev-certs https`) are machine-scoped and stored in the local certificate store. They do not exist inside a container, so HTTPS does not work out of the box. The alternatives are: run HTTP only, or generate and trust a certificate inside the container as part of `postCreateCommand`.

**Decision:** Run HTTP only inside the dev container (`ASPNETCORE_URLS=http://+:5019`). Do not generate a dev certificate inside the container.

The correct production mental model is: **containers expose HTTP, TLS terminates at the infrastructure edge** (load balancer, reverse proxy, CDN). This is how Azure App Service, Azure Container Apps, nginx, and virtually every production container deployment works. Teaching yourself HTTPS inside a container teaches a workaround for a dev environment quirk — not a transferable pattern.

Google OAuth is not affected: Google explicitly whitelists `http://localhost` (any port) as a valid redirect URI for development. The `http://localhost:5019/signin-google` redirect URI must be registered in Google Cloud Console alongside the production HTTPS URI.

**Alternatives considered:**
- **Generate and trust a dev cert inside the container:** Possible, but involves exporting a `.pfx`, trusting it in the container OS, and configuring Kestrel to use it. This teaches a dev-only workaround and produces a false impression that containers normally handle TLS themselves.

**Consequences:**
- ✅ Teaches the production-correct pattern: HTTP inside containers, TLS at the edge
- ✅ No certificate management in `postCreateCommand` — simpler, less to break
- ✅ Google OAuth works without modification — `http://localhost` is whitelisted
- ❌ App runs on HTTP inside the container — acceptable given this is a local dev environment on a trusted machine

---

## ADR-031: Pipeline migrations + least-privilege app identity (supersedes ADR-022)

**Date:** 2026-07 — **Status:** Accepted — **Issue:** [#322](https://github.com/zkarachiwala/TimeTracker/issues/322)

**Context:** ADR-022 chose to call `Database.MigrateAsync()` for both `TimeTrackerDataContext` and `IdentityDataContext` at app startup, running as the app's Managed Identity (`timetracker-zak`). That identity held only `db_datareader`/`db_datawriter`. When the RLS migration ([ADR-020](#adr-020-sql-server-row-level-security--audit-trail)) landed, it needed to create SQL functions and security policies — DDL the identity didn't have — so the app threw during boot and stayed down. The fix applied at the time granted the runtime identity the DDL it needed:

```sql
GRANT CREATE FUNCTION TO [timetracker-zak];
GRANT ALTER ANY SECURITY POLICY TO [timetracker-zak];
```

That resolved the outage but inverted least privilege: the web app can disable the RLS policies protecting its own data. A compromised app tier could run `ALTER SECURITY POLICY ... WITH (STATE = OFF)` and read everything — directly undercutting the defence-in-depth rationale that justified RLS in ADR-020. ADR-022 already flagged startup migration as a poor operational fit (races across instances, blocks boot, no rollback) but accepted it because Azure F1 is single-instance by definition. **This decision supersedes ADR-022 for a different reason — least privilege, not instance count.** The F1 single-instance reasoning in ADR-022 still holds; it just isn't the deciding factor anymore.

**Decision:** Migrations run in the CI/CD pipeline, not at app startup, under a new dedicated principal — not the app identity, not the backup principal.

- `.github/workflows/deploy.yml` gets a `migrate` job between `check` and `deploy`, authenticated as a new Azure AD service principal (`timetracker-github-migrations`, OIDC, following the same federated-credential pattern as the existing deploy and backup principals). It opens/closes the SQL firewall for the runner's IP exactly as `backup.yml` already does for its own principal.
- The job generates `dotnet ef migrations script --idempotent` for both contexts, uploads the script(s) as a build artifact **before** executing them, then runs that exact uploaded file against the database — not a fresh `dotnet ef database update`, so what's reviewable in the artifact is provably what ran.
- `timetracker-github-migrations` holds `db_datareader`, `db_datawriter`, `db_ddladmin`, `ALTER ANY SECURITY POLICY`, and membership in `rls_bypass`. The `rls_bypass` membership matters even though this rollout adds no data migration: per `docs/rls-security-model.md`, a `FILTER` predicate applies to `UPDATE` as well as `SELECT`, so a future backfill run without the bypass would silently touch zero rows and report success.
- `timetracker-zak` (the app identity) has `CREATE FUNCTION` and `ALTER ANY SECURITY POLICY` revoked, back to `db_datareader`/`db_datawriter` only.
- `Program.cs` no longer calls `MigrateAsync()` for either context. It calls `GetPendingMigrationsAsync()` on both instead, and refuses to boot (throws) if either has pending migrations — a forgotten pipeline step now fails loudly instead of silently running against the wrong schema. `IdentityDataContext` moves to the pipeline alongside `TimeTrackerDataContext` for consistency, even though the `id` schema carries no RLS policies: ADR-022's multi-instance race risk applies to it too, and leaving one context migrated-at-startup while the other isn't is an easy-to-forget inconsistency. The Identity role/admin seeding logic in `Program.cs` is unaffected — it doesn't need the DDL grants and stays exactly as-is.

**Rollout order matters.** The pipeline step is added and verified *before* the app identity's grants are revoked, and the grants are revoked *before* `MigrateAsync()` is removed from `Program.cs` — at every intermediate stage there is a safety net (either the app can still self-migrate, or nothing is pending so the revoke is harmless). Full sequencing in `docs/plans/migrations-principal-rollout.md`.

**Consequences:**
- ✅ The app's runtime identity can no longer disable the RLS policies protecting its own data — restores the least-privilege intent from ADR-020
- ✅ Migrations are reviewable before they run (uploaded artifact) and retained with the build, rather than implicit in a startup code path
- ✅ No more startup migration race across instances, and boot no longer blocks on schema changes
- ✅ Boot now fails fast and loudly on a stale schema, instead of an app silently migrating whatever it finds
- ❌ A third SQL principal to provision and reason about, alongside the app identity and the backup principal — more moving parts, though each is now narrower in scope than the thing it replaces
- ❌ CI now needs SQL Server firewall access for the migration step, same operational cost `backup.yml` already carries

---

## ADR-032: OIDC over publish-profile for GitHub Actions → Azure deploy auth

**Date:** 2026-06 (PR #45) — **Status:** Accepted

**Context:** The initial deploy workflow (`azure/webapps-deploy@v3`) authenticated with a publish profile — a credential exported from the App Service and stored as a GitHub secret. Every deploy attempt returned HTTP 401. Root cause: newly created Azure App Services have basic authentication disabled by default, and publish profiles authenticate over basic auth (a username/password pair embedded in the profile XML). Re-enabling basic auth on the App Service was available but would have meant deliberately turning a security control back off to accommodate the weaker credential type.

**Decision:** Authenticate the deploy workflow via OpenID Connect (OIDC) federated credentials instead. `azure/login@v2` runs before the deploy step, exchanging a short-lived GitHub Actions OIDC token for an Azure AD token — no stored password or client secret at all. The backing service principal (`timetracker-github-deploy`) is scoped to `Website Contributor` on the App Service resource only, not `Contributor` on the resource group.

**Options considered:**

| Option | Why rejected / accepted |
|--------|-------------------------|
| **OIDC federated credential** | Accepted — no stored secret to leak or rotate, Microsoft's documented recommendation for GitHub Actions → Azure, and the credential can be scoped to exactly one resource via RBAC |
| Re-enable basic auth on the App Service, keep the publish profile | Rejected — turns a security control back off to keep using a weaker, broader credential (the publish profile grants more than deploy access, and the secret itself is long-lived and must be manually rotated on exposure) |

**Consequences:**
- ✅ No long-lived credential stored in GitHub Secrets — nothing to leak, nothing to rotate on a schedule
- ✅ Access is scoped to `Website Contributor` on one App Service, not broader `Contributor` on the resource group
- ✅ Establishes the federated-credential pattern this repo later reused for the backup principal ([ADR-021](#adr-021-nightly-bacpac-export-to-private-github-repo)) and the migrations principal ([ADR-031](#adr-031-pipeline-migrations--least-privilege-app-identity-supersedes-adr-022))
- ❌ Slightly more setup ceremony than a publish profile — requires creating an app registration, service principal, and federated credential via `az` CLI (documented in `docs/azure-deployment.md` Step 7) instead of downloading one file from the portal

---

## ADR-033: Named `rls_bypass` role over blanket `db_owner` RLS exemption

**Date:** 2026-07 (PR #326) — **Status:** Accepted — **Supersedes:** the `db_owner` exemption clause recorded in [ADR-020](#adr-020-sql-server-row-level-security--audit-trail) and [ADR-021](#adr-021-nightly-bacpac-export-to-private-github-repo)

**Context:** The RLS filter predicates from ADR-020 ended with `OR IS_MEMBER('db_owner') = 1`. That exemption is implicit and blanket: it silently covers `sa`, the deploy principal, and anyone who is ever granted admin, with no explicit grant to point to. Nobody grants it, so nobody can revoke or audit it. It also meant local development never exercised RLS at all (local dev connects as `sa`), so an RLS defect could only ever surface in production. The exemption cannot simply be deleted, though: the nightly `.bacpac` export ([ADR-021](#adr-021-nightly-bacpac-export-to-private-github-repo)) uses SqlPackage, which issues its own `SELECT`s with no way to set `SESSION_CONTEXT` — some principal must legitimately bypass the filter, or every nightly backup silently exports empty tables.

**Decision:** Replace the `db_owner` clause with a dedicated `rls_bypass` database role that holds no permissions of its own — its only purpose is to satisfy the predicate. Exemption becomes something a principal is deliberately *granted*, not something it happens to inherit from a broader privilege.

| Principal | Before | After |
|-----------|--------|-------|
| App (prod + local) | exempt if `db_owner` | never exempt — RLS always enforced |
| Local `sa` | silently exempt | filtered by default, same as production |
| Backup service principal | `db_owner` | `db_ddladmin` + `db_datareader` + `rls_bypass` |
| Break-glass admin access | every admin, implicitly | must join `rls_bypass` deliberately |

Rolled out as two migrations rather than one: `AddRlsBypassRole` creates the role and exempts **both** `rls_bypass` and `db_owner`, so there is no window where the backup principal loses access mid-rollout; `RemoveDbOwnerRlsExemption` then drops the `db_owner` clause once the backup principal is confirmed to hold `rls_bypass`. Full sequencing in `docs/plans/rls-bypass-rollout.md`.

**Options considered:**

| Option | Why rejected / accepted |
|--------|-------------------------|
| **Named `rls_bypass` role** | Accepted — exemption is explicit, auditable (`sys.database_role_members`), and independent of any other privilege level |
| Keep the `db_owner` exemption | Rejected — implicit and unauditable; also meant local dev (`sa`) never exercised real RLS filtering, so defects were production-only by construction |
| Remove the exemption entirely, give SqlPackage no bypass | Rejected — not viable; SqlPackage cannot set `SESSION_CONTEXT`, so the nightly export needs *some* legitimate bypass or it silently produces empty tables |

**Consequences:**
- ✅ RLS exemption is now a specific, revocable, auditable grant instead of a side effect of holding `db_owner`
- ✅ Local development (`sa`) now enforces RLS by default — an RLS defect (e.g. the `GetProjectUsers` over-broad query this rollout caught) is reproducible locally instead of production-only
- ✅ Backup principal keeps working (via `rls_bypass` membership) with no window of broken exports during rollout
- ❌ One more named role to grant/audit membership of over time, though this is a strict improvement over auditing "everyone with `db_owner`"
- ❌ Anything relying on `IS_MEMBER('db_owner')` implicitly bypassing RLS (e.g. ad hoc SSMS queries as `sa`) now needs explicit `rls_bypass` membership — see `docs/rls-security-model.md`

---

## ADR-034: `SecurityStamp` session revocation over a Redis-backed revocation list

**Date:** 2026-06 (PR #120) — **Status:** Accepted — **Closes:** [#103](https://github.com/zkarachiwala/TimeTracker/issues/103)

**Context:** Once issued, the auth cookie ([ADR-005](#adr-005-cookie-based-auth-over-jwt)) remained valid until its 1-day expiry with no way to invalidate it server-side. A stolen cookie could not be revoked; there was also no "log out everywhere" capability. The conventional way to support server-side session revocation at scale is a shared, fast-lookup store (typically Redis) holding revoked token/session IDs, checked on every request.

**Decision:** Use ASP.NET Core Identity's built-in `SecurityStamp` mechanism instead of introducing Redis. `SecurityStamp` is already a column on the Identity user table. `UserManager.UpdateSecurityStampAsync()` rotates it on explicit logout; a new Admin-only `POST /api/auth/revoke-sessions` endpoint rotates it to force "log out everywhere" without ending the caller's own session. `SecurityStampValidator` is enabled with a 30-minute validation interval — on each request past that window, the cookie's embedded stamp is compared against the current database value, and a mismatch forces re-authentication.

**Options considered:**

| Option | Why rejected / accepted |
|--------|-------------------------|
| **`SecurityStamp` + `SecurityStampValidator`** | Accepted — this is ASP.NET Core Identity's standard, documented mechanism for single-instance session revocation; the stamp already lives in the Identity table this app already has, in the SQL database this app already has |
| Redis-backed revocation list | Rejected — would add a new piece of infrastructure (with its own cost and operational burden) purely to track revocations, when the existing SQL database already provides a durable, already-provisioned place to store the equivalent state |

**Consequences:**
- ✅ Session revocation works with zero new infrastructure — no Redis instance to provision, pay for, or operate
- ✅ Uses Identity's built-in, documented pattern rather than a custom-rolled token blacklist
- ✅ Admin-only `revoke-sessions` endpoint gives a real "log out everywhere" capability without ending the admin's own session
- ❌ Revocation is only checked every 30 minutes (the validation interval), not on every single request — a revoked cookie can still be used for up to that window. Acceptable trade-off for a personal app; a tighter interval increases DB round-trips per request
- ❌ This approach does not generalise past a single logical database — if the app ever needed multi-region or cross-database session state, a shared store (Redis or similar) would become necessary again


---

## ADR-035: `IDesignTimeDbContextFactory` for a least-privilege local app login

**Date:** 2026-08 — **Status:** Accepted — **Closes:** [#324](https://github.com/zkarachiwala/TimeTracker/issues/324)

**Context:** The app and `dotnet ef` shared one connection string and one set of credentials (`DbUser`/`DbPassword`) — locally, `sa`. `dotnet ef` needs DDL rights to create and apply migrations, so the app's own runtime credential had to be privileged enough to satisfy that, with no mechanism to narrow it without also breaking migrations. This is the same problem [ADR-031](#adr-031-pipeline-migrations--least-privilege-app-identity-supersedes-adr-022) already solved for production, where the app's Managed Identity held `CREATE FUNCTION`/`ALTER ANY SECURITY POLICY` purely so it could self-migrate on startup — a compromised app tier could disable its own RLS policies. Locally, `sa` running the app meant every RLS/least-privilege guarantee documented in `docs/rls-security-model.md` for production had no local equivalent to actually exercise.

`dotnet ef` prefers an `IDesignTimeDbContextFactory<T>` over reflecting into `Program.cs`'s host builder when one exists — the standard EF Core mechanism for giving tooling its own connection without the app ever holding those rights.

**Decision:** Add `TimeTrackerDataContextFactory` and `IdentityDataContextFactory` (`TimeTracker.Web/Data/`), each an `IDesignTimeDbContextFactory<T>` that builds its own configuration (`appsettings.json` → `appsettings.{env}.json` → user secrets → environment variables) and resolves connection strings via a new `MigrationsDbUser`/`MigrationsDbPassword` credential pair — separate from the app's own `DbUser`/`DbPassword`. `ConnectionStringBuilder.Build` was refactored to take `IConfiguration`/`bool isDevelopment` instead of `WebApplicationBuilder` so both `Program.cs` and the new factories share the same pooling/credential-injection logic. A new low-privilege `timetracker_app` login (`db_datareader`+`db_datawriter` only, mirroring production's `timetracker-zak`) is what the app now connects as, both in WSL2 (documented manual one-time SQL step) and the dev container (automated via `.devcontainer/create-app-login.sh` in `postCreateCommand`). `sa` remains the migrations-only credential in both environments and deliberately does **not** join `rls_bypass` — `docs/rls-security-model.md` already states local dev should enforce RLS exactly like production, and there are no data-touching migrations today for the backfill gap [ADR-031](#adr-031-pipeline-migrations--least-privilege-app-identity-supersedes-adr-022) flagged for the production migrations principal to actually apply.

**The environment-detection detail that made this non-trivial:** CI's `deploy.yml` `migrate` job already had to fight EF's design-time defaults — it sets `ASPNETCORE_ENVIRONMENT: Production` explicitly, because EF's tooling otherwise defaults design-time host-building to "Development" (which would flip `ConnectionStringBuilder`'s dev check true and expect local-only secrets that don't exist in CI). Replacing reflection-based host building with explicit factories means that implicit EF default no longer applies automatically — the factories replicate it themselves via `ConnectionStringBuilder.IsDevelopmentEnvironment`, defaulting to Development-like behaviour unless `ASPNETCORE_ENVIRONMENT` is explicitly `"Production"`. Getting this backwards would silently break local `dotnet ef` (can't authenticate) in a way that looks like a SQL config problem rather than a logic bug — covered by a unit test. A second, smaller CI-compatibility fix: the factories resolve config from `AppContext.BaseDirectory` (the build output directory, where `appsettings*.json` are already copied) rather than `Directory.GetCurrentDirectory()`, since CI invokes `dotnet-ef --project TimeTracker.Web/TimeTracker.Web.csproj` from the repo root, not from inside `TimeTracker.Web/`.

**Options considered:**

| Option | Why rejected / accepted |
|--------|-------------------------|
| **`IDesignTimeDbContextFactory<T>` + separate `MigrationsDbUser`/`MigrationsDbPassword`** | Accepted — the standard, documented EF Core mechanism for giving tooling its own connection; requires no changes to how the app itself resolves its connection at runtime |
| Keep one shared credential, narrow it as far as both the app and migrations can tolerate | Rejected — DDL rights (`db_ddladmin` or `db_owner`) are strictly broader than the app ever needs (`db_datareader`+`db_datawriter`); any shared credential is only as narrow as the more privileged consumer requires |
| Give `sa` `rls_bypass` locally, for symmetry with the production migrations principal | Rejected — no data-touching (backfill) migrations exist today, so the gap this would close doesn't currently apply; granting it pre-emptively would quietly reopen the bypass [ADR-033](#adr-033-named-rls_bypass-role-over-blanket-db_owner-rls-exemption) closed, for no present benefit |

**Consequences:**
- ✅ The local running app can finally hold the same minimal grant set as production (`db_datareader`+`db_datawriter` only) — local dev now exercises the same least-privilege guarantees `docs/rls-security-model.md` documents for production, instead of running everything as `sa`
- ✅ `dotnet ef` keeps the DDL rights it needs (`sa`) without the app ever holding them
- ✅ Both WSL2 (primary) and the dev container (secondary) get the same credential split, via a manual documented step and an automated bootstrap script respectively
- ❌ Two credential pairs to manage locally instead of one (`DbUser`/`DbPassword` and `MigrationsDbUser`/`MigrationsDbPassword`) — mirrors the production split already established by ADR-031, so not a new pattern, just a second place it now applies
- ❌ The dev container's login-creation script depends on `docker compose` being callable from inside the `app` container via the `docker-outside-of-docker` feature, and on the exact `mssql-tools18` path in the `db` image — both verified against the current image but a future base-image bump could shift either

---

## ADR-036: Bounded connection retry over keeping the database warm

**Date:** 2026-08 — **Status:** Accepted

**Context:** The production database is the Azure SQL free offer — serverless, General Purpose, auto-pausing when idle ([ADR-003](#adr-003-zero-cost-hosting-azure-f1--azure-sql-free), [TD4](technical-debt.md#infrastructure--compute)). The first connection after a pause returns error 40613, "Database is not currently available", while compute resumes; a resume takes roughly 60–90 seconds. EF Core's default `SqlServerExecutionStrategy` performs no retries at all, so that first connection simply fails.

This surfaced when the `migrate` job of `deploy.yml` failed on the merge of [#336](https://github.com/zkarachiwala/TimeTracker/pull/336). `dotnet ef database update` is the pipeline's first contact with the database — `migrations script` generates offline and never connects — so it takes the cold hit every time. `Publish & Deploy` and `Production Smoke Test` are gated on that job, so a paused database blocks the whole deployment. The running app had the same gap: the first user request after a pause hit an unretried 40613.

The obvious-looking fix — keep the database warm with a periodic ping — is not viable, and the arithmetic is worth recording so it is not proposed again. Preventing a pause requires pinging more often than the auto-pause delay, whose minimum is 15 minutes. Any such schedule keeps the database online continuously:

| | vCore seconds/month |
|---|---|
| Free allowance | 100,000 |
| Online 24/7 at the 0.5 vCore floor | 30 × 86,400 × 0.5 = **1,296,000** |

That is roughly 13× the allowance, exhausting it in about 2.3 days. Because the database was provisioned with `--free-limit-exhaustion-behavior AutoPause` ([`docs/azure-deployment.md`](azure-deployment.md)), exhaustion does not produce a bill — it makes the database **inaccessible until the first of the next calendar month**. A keep-alive ping would take the app offline for weeks. This is the same reasoning that already keeps the DB check out of `/health` ([ADR-019](#adr-019-serilog--health-endpoint--uptimerobot-over-application-insights), [`docs/architecture.md`](architecture.md)).

**Decision:** Do not attempt to keep the database warm. Tolerate the resume instead: enable EF Core connection resiliency via `SqlServerRetryPolicy` (`TimeTracker.Web/Infrastructure/`), applied to both `UseSqlServer` calls in `Program.cs`. This swaps in `SqlServerRetryingExecutionStrategy`, which already classifies 40613 as transient.

Retrying costs no additional vCore seconds — the database is resuming regardless, and the resume is paid for the moment anything connects. The retry budget is nonetheless bounded deliberately: 8 attempts with a 20-second backoff cap, roughly 105 seconds in total. That covers the upper end of a resume while sitting inside Azure App Service's 230-second request timeout, so a waking request completes rather than being cut off. It is bounded rather than open-ended because once the monthly allowance is gone the database cannot come back until the next month, and grinding away at it would achieve nothing.

`DatabaseWarmupMiddleware` is the fallback when a resume outlasts that budget. Its recognised error set did not include 40613 — the `SqlException` branch returned before the general `DbException` fallback could catch it — so the precise scenario the middleware was written for produced a raw 500 instead of the "waking up" page. 40613 and Azure's related transient codes are now recognised, including when EF Core wraps them in `RetryLimitExceededException`.

**Options considered:**

| Option | Why rejected / accepted |
|--------|-------------------------|
| **Bounded `EnableRetryOnFailure` + warm-up middleware fallback** | Accepted — costs no extra vCore seconds, fixes CI and the running app from one definition, and fails over to a friendly page when a resume runs long |
| Keep-alive ping (scheduled job, external monitor, or warm-up step in CI) | Rejected — the minimum 15-minute auto-pause delay means any effective ping keeps the database online permanently, blowing a 100,000 vCore-second allowance ~13× over and taking the app offline until the next calendar month |
| Disable auto-pause (`-1`) | Rejected — the same arithmetic, stated outright |
| Lower the auto-pause delay to reduce the idle tail | Not taken here; a separate, orthogonal lever. Shortening the delay cuts the per-wake cost (1,800 vCore seconds at 60 minutes, 450 at 15) but increases cold-start frequency for the user. Worth revisiting against measured consumption, and only tolerable because retry now exists |
| Unbounded retry | Rejected — cannot succeed once the monthly allowance is exhausted, and would hang requests past App Service's timeout |

**Consequences:**
- ✅ The deploy pipeline survives a paused database instead of failing the migrate job and blocking deployment
- ✅ The first user request after a pause now waits for the resume and succeeds, rather than erroring
- ✅ 40613 finally reaches `DatabaseWarmupMiddleware`, so a long resume shows the "waking up" page instead of a raw 500
- ✅ One shared definition covers the app and EF Core's design-time tooling
- ❌ A request arriving during a resume can now block for up to ~105 seconds before failing. That is the cost of the free tier's auto-pause; the alternative is failing immediately
- ❌ Retry cannot help if the monthly vCore allowance is exhausted — the database is then unavailable until the next calendar month regardless. Consumption still needs watching
- ❌ The retry budget is a fixed constant, not derived from measured resume times. If Azure's resume latency changes materially, the number needs revisiting

---

## ADR-037: Persistent Component State for WASM auth instead of a client-side API call

**Date:** 2026-08 — **Status:** Accepted

**Context:** The app is a Blazor Web App with global `InteractiveWebAssembly` rendering ([ADR-001](#adr-001-global-wasm-rendering-over-ssr--wasm-islands)) using ASP.NET Core Identity cookie auth ([ADR-005](#adr-005-cookie-based-auth-over-jwt)). Every page is server-rendered once (SSR prerender) and then hydrated by the WASM client. Determining the WASM client's `AuthenticationState` was hand-rolled: `CookieAuthenticationStateProvider` (`TimeTracker.Client`) called `GET /api/auth/user` over `HttpClient` on every page load, re-deriving from scratch an answer the server had already computed moments earlier during SSR.

This was flaky in practice — the symptom reported was needing to close the browser or flush cache to log back in, recurring across sessions. Investigation found two compounding causes:

1. `CookieAuthenticationStateProvider` originally cached `Anonymous()` on *any* exception from that call, including a transient one, permanently locking the page into "logged out" for that load (fixed separately in the offline-resilience work, see [offline-resilience-plan.md](plans/offline-resilience-plan.md)).
2. Structurally, the call itself is a live network round trip on every page load, gated by the `auth-status` rate-limit policy (`RateLimitingServiceExtensions`, 10 requests/minute) whose partition key falls back to the request host for anonymous callers — meaning it isn't even scoped per browser session — and it races against the SSR pass that already has the correct answer.

Fixing the caching bug alone left the underlying round trip in place — still a source of transient failures, still redundant with SSR. Microsoft's own guidance for this exact scenario (Blazor Web App, global WASM, Identity cookies) is not "call an API from the client" — it's `AddAuthenticationStateSerialization()`/`AddAuthenticationStateDeserialization()` with `PersistentComponentState`, documented at <https://learn.microsoft.com/en-us/aspnet/core/blazor/security/index?view=aspnetcore-10.0>:

> "Authenticating on the server rather than the client allows the app to access authentication state during prerendering and before the .NET WebAssembly runtime is initialized. The custom `AuthenticationStateProvider` implementations use the Persistent Component State service (`PersistentComponentState`) to serialize the authentication state into HTML comments and then read it back from WebAssembly to create a new `AuthenticationState` instance."

**Decision:** Adopt the documented pattern. `TimeTracker.Web/Program.cs` calls `.AddAuthenticationStateSerialization()` after `AddInteractiveWebAssemblyComponents()`, serializing the `AuthenticationState` the server already computed into the prerendered HTML. `TimeTracker.Client/Program.cs` calls `.AddAuthenticationStateDeserialization()`, which registers a framework-supplied `AuthenticationStateProvider` that reads that embedded state back out of `PersistentComponentState` on hydration — no network call. `CookieAuthenticationStateProvider` is deleted; it has no remaining purpose.

**Options considered:**

| Option | Why rejected / accepted |
|--------|-------------------------|
| **`AddAuthenticationStateSerialization`/`Deserialization` + `PersistentComponentState`** | Accepted — Microsoft's documented pattern for this exact render mode + auth combination; zero extra network round trips; removes the rate-limit and race-condition exposure entirely rather than patching around it |
| Keep `CookieAuthenticationStateProvider`, just harden its error handling | Rejected — this is what the offline-resilience work's Stage A initially did; it stops a failed check from permanently sticking, but the check itself remains a live, rate-limited, redundant network call. Treats the symptom, not the structural cause |
| Standalone Blazor WASM auth library (`Microsoft.AspNetCore.Components.WebAssembly.Authentication`'s full OIDC/MSAL flow, `RemoteAuthenticatorView`) | Rejected — that's Microsoft's guidance for *standalone* WASM apps calling a separate API with token-based auth. This app is hosted, cookie-based, and already has server-side Identity; adopting the full OIDC client flow would mean re-architecting authentication, not fixing a bug. (The `AddAuthenticationStateDeserialization` extension method used here does live in that same NuGet package, but it's the narrow persistent-state piece, not the OIDC flow) |

**Consequences:**
- ✅ WASM hydration no longer depends on a live network call to determine auth state — removes an entire class of "backend is briefly unreachable → app looks logged out" failure, independent of the offline-resilience work's other stages
- ✅ Removes redundant work: the server's SSR-computed `AuthenticationState` is reused instead of re-derived
- ✅ No longer subject to the `auth-status` rate-limit policy at all for this check
- ✅ Less code to maintain — `CookieAuthenticationStateProvider` and its tests are deleted; the framework owns this now
- ❌ `GET /api/auth/user` and `CookieCredentialHandler` remain in place for other purposes (the `/api/auth/providers` call on the login page still needs a live request, since that page has no authenticated user to serialize) — this ADR only removes the round trip for *authenticated-state detection*, not every auth-adjacent client call
- ❌ Adds a new package dependency (`Microsoft.AspNetCore.Components.WebAssembly.Authentication`) to `TimeTracker.Client` solely for this one extension method

---

## ADR-038: Caller-supplied IANA time zone for local-date queries

**Date:** 2026-10 — **Status:** Accepted

**Context:** Time entries are stored in UTC and the API serialises them with a `Z` suffix. The server (Azure App Service) also runs in UTC. Anything that asks "which day/year does this entry belong to?" was answering in UTC: the WASM client took `.Date`/`.Year` straight off UTC timestamps ([#430](https://github.com/zkarachiwala/TimeTracker/issues/430)), and the server's `GET /api/timeentries/today` and `/year/{year}/all` used `DateTime.Today` and `Start.Year` ([#431](https://github.com/zkarachiwala/TimeTracker/issues/431)). For a user in AEDT (UTC+11), every entry started before 11:00 showed up under the previous day, and 1 January mornings counted towards the previous year.

**Decision:**
- **Client display logic** converts to browser-local time before taking date parts (`LocalDates.ToLocal()`, `TimeEntryFilters`).
- **Server period queries** take the caller's IANA time zone id as a required `tz` query parameter (`/today?tz=Australia/Sydney`, `/year/2026/all?tz=Australia/Sydney`). `LocalDateRange` resolves the zone with `TimeZoneInfo`, converts the local day/year into a half-open UTC range, and the query filters `Start >= FromUtc && Start < ToUtc`. A missing or unknown `tz` returns 400. The client sends `TimeZoneInfo.Local.Id`, which Blazor WASM populates from the browser.

**Options considered:**

| Option | Why rejected / accepted |
|--------|-------------------------|
| **IANA zone id as a query parameter** | Accepted — DST-correct (uses the zone's rules, not a fixed offset); routes are unchanged, so Playwright wait predicates on `/api/timeentries/today` and the testing docs stay valid; the API keeps its readable "today"/"year" semantics for external consumers (future Zoho integration) |
| Client computes a UTC `from`/`to` range (`/range?from=&to=`) | Rejected — equally correct and more general, but replaces two readable endpoints with a generic one and would have required changing every Playwright predicate keyed on `/today`. Remains a good option if arbitrary date ranges are ever needed |
| UTC offset parameter (e.g. `?offset=660`) | Rejected — an offset is a point-in-time fact, not a zone; it gives wrong boundaries on DST-transition days and for year ranges that span both offsets |
| Store a time zone per user in the database | Rejected for now — more moving parts (settings UI, migration) and wrong when the user travels; the browser already knows the current zone |
| Keep UTC semantics | Rejected — this is the bug |

**Consequences:**
- ✅ "Today" and "year" match what the user sees on their clock, including across DST changes
- ✅ Range filters on `Start` are sargable — SQL Server can use an index, unlike `Start.Date == …` / `Start.Year == …`
- ✅ Zone handling is explicit and unit-testable (`LocalDateRange` takes a `TimeZoneInfo`; client helpers take an optional zone)
- ❌ `tz` is now required on those two endpoints — any external caller must supply it
- ❌ SSR prerender runs on the server, where `TimeZoneInfo.Local` is UTC; the prerendered pass can show the UTC day until WASM hydrates and reloads. Acceptable because the interactive render replaces it immediately
- ❌ The paginated `ITimeEntryQueryService` endpoints (`/year|month|day/.../{skip}/{limit}`) still use UTC date parts. They are not called by the UI; tracked as a follow-up in #431

---

## ADR-039: GitHub App installation token over fine-grained PAT for the backup push

**Date:** 2026-10 — **Status:** Accepted — **Closes:** [#441](https://github.com/zkarachiwala/TimeTracker/issues/441)

**Context:** The nightly backup ([ADR-021](#adr-021-nightly-bacpac-export-to-private-github-repo)) pushed to the private `TimeTracker-backups` repo with a fine-grained PAT stored as `BACKUP_REPO_TOKEN`. The PAT was created with a 90-day expiry on 2026-07-15; from 2026-10-14 every run failed at `git clone` with "Invalid username or token", and no backup was taken for a week. GitHub's own guidance is that "for long-lived integrations, you should use a GitHub App".

**Options considered:**

| Option | Why rejected / accepted |
|--------|-------------------------|
| **GitHub App + `actions/create-github-app-token`** | Accepted — a fresh installation token per run, valid 1 hour and revoked when the job ends, scoped to one repo with `contents: write`. The long-lived credential (the app's private key) does not expire, and the token is not tied to a personal account |
| Rotate the PAT (same or longer expiry) | Rejected — recreates the same failure on a timer; relies on a calendar reminder |
| Non-expiring fine-grained PAT | Rejected — allowed by GitHub, but a permanent bearer token tied to a personal account; a leak is valid until someone notices |
| Deploy key (SSH) on the backup repo | Viable — no expiry, single-repo scope. Rejected because the key is itself a permanent bearer credential used directly by `git`; the app keeps the per-run credential short-lived |

**Consequences:**
- ✅ No expiry-driven outages; no rotation reminder
- ✅ The credential used by `git` lives at most 1 hour and is revoked at job end
- ✅ Backup commits are attributed to the app's bot identity, not `github-actions[bot]`
- ❌ One more thing to provision (app registration + installation) when rebuilding the setup — documented in `docs/azure-deployment.md` Step G
- ❌ The private key is still a long-lived secret; if it leaks, regenerate it on the app's settings page (old keys can be deleted there)
