# Shared Error Catalog Rollout

Status: Owner-approved direction; implementation in progress. Last reviewed: 2026-11-16.

## Goal

Every backend API uses one resolver contract for client-visible errors, and every Angular page uses one error/alert service. Stable text codes remain owned by their features. English and Thai title/detail templates with numbered `{0}`, `{1}` values are edited and published from one catalog, without editing RESX or redeploying the consuming service.

## Ownership and runtime flow

- A dedicated ErrorCatalog service owns a PostgreSQL database, migrations, versioned publication, and audit. Other services and Angular never connect to that database.
- Backend services use a shared resolver contract and hold a read-only published snapshot. Snapshot refresh occurs independently of error requests. If the catalog cannot be reached, the last valid snapshot remains usable; if a code is absent, the original HTTP status/code remain and the safe missing-message notice is shown. Startup must not depend on a successful translation lookup.
- The catalog publishes complete English/Thai templates. Service-specific namespaces identify the owning feature. The central publisher validates contiguous numbered slots and matching slot sets across cultures. Runtime values are supplied and disclosure-reviewed by the caller; they are never stored as catalog data.
- Angular has one application-level error service and one SweetAlert2 alert service. Pages pass a code and approved ordered values; the shared service resolves through a Gateway route to ErrorCatalog and displays plain text. Failed lookup uses the safe fixed notice and retains the code. API failures preserve Problem Details status, code, trace, and correlation data.
- Use a snapshot version to refresh only when publication changes. Do not make every backend error response synchronously depend on ErrorCatalog. This keeps the failure path available during a catalog outage.

## Migration

1. Introduce ErrorCatalog with a separate logical database, published snapshot/resolve operations, and local-only preview/publish tooling. Keep all endpoints loopback-only.
2. Extract the IdentityAccessDemo resolver/formatter contract into a shared library, then migrate demo reads to ErrorCatalog while retaining its existing database and revisions until an explicit data migration verifies any local edits. Do not delete or overwrite the demo database.
3. Move common and feature-specific RESX messages into reviewed ErrorCatalog rows. Migrate API hosts in slices, with contract tests for status/code, culture, fallback, and outage behavior before removing their RESX paths.
4. Move Angular alert and lookup services to application scope, migrate the root page and IdentityAccessDemo page, then remove feature-local duplicates. Keep successful-action feedback inline.

The existing IdentityAccessDemo implementation is a verified first slice, not evidence that the shared rollout is complete. ADR-0022 continues to describe its present service-owned database until migration is verified.

Progress on 2026-11-16: the application-level Angular error and SweetAlert2 services are used by the two current pages; the root page temporarily retains its inline message while also showing the shared alert. The ServiceDefaults Problem Details factory checks a periodically refreshed catalog snapshot before its existing RESX fallback. IdentityAccessDemo uses the shared snapshot for default text but retains locally published overrides until their revisions can be reconciled. ErrorCatalog has a separate PostgreSQL database, 34 seeded translations, versioned local publication, and Aspire/Gateway wiring. A distributed test passed for catalog publication and observed Portfolio Core snapshot refresh through Web/Gateway (1/1); catalog validator tests passed 4/4, Angular tests 17/17, Gateway tests 17/17, architecture tests 20/20, Angular production build passed, and ErrorCatalog EF model drift check passed. RESX/local-catalog retirement and browser accessibility remain open.

## Verification gates

- Ephemeral PostgreSQL migration and publication, preview without writes, stale-version rejection, and restart-safe published snapshot.
- Backend tests for every host's code/status/culture, snapshot refresh and catalog outage. Existing business behavior remains unchanged.
- Angular tests for both current pages, plain-text SweetAlert2 rendering, keyboard/focus behavior, and catalog fallback.
- Gateway/AppHost distributed flow, build, model drift, docs, privacy, and dependency checks. No real identity data or non-loopback exposure.
