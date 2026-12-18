# Architecture Decision Records

Last reviewed: 2026-11-16.

An ADR becomes Accepted only when owner direction and supporting evidence are sufficient. `Needs Evidence` blocks the dependent implementation milestone.

| ADR | Status | Decision |
| --- | --- | --- |
| [0001](0001-aspire-local-orchestration.md) | Accepted | Aspire for local orchestration |
| [0002](0002-modular-monolith-boundaries.md) | Superseded | Former modular-monolith direction; superseded by ADR-0015 |
| [0003](0003-postgresql-persistence.md) | Accepted for Version 1 | PostgreSQL 18 and EF/Npgsql 10 baseline |
| [0004](0004-auditable-ledger-corrections.md) | Accepted | Immutable economic history and correction entries |
| [0005](0005-dual-cost-basis-views.md) | Accepted | FIFO and average cost as first-class report views |
| [0006](0006-currency-precision-fx-attribution.md) | Accepted | USD base, THB report, exact two-part attribution |
| [0007](0007-market-data-provider-abstraction.md) | Accepted | Provider-neutral application contracts |
| [0008](0008-mvp-market-data-provider.md) | Proposed | Twelve Data candidate, BOT FX reference, Alpaca fallback |
| [0009](0009-dime-slip-extraction.md) | Needs Evidence | Layered embedded-text/OCR/template pipeline |
| [0010](0010-runtime-data-outside-repository.md) | Accepted | All private runtime data outside repository |
| [0011](0011-public-repository-safety.md) | Accepted | Defence-in-depth repository controls |
| [0012](0012-defer-authentication-future-oidc.md) | Deferred | Loopback-only V1; OAuth/OIDC gate for future access |
| [0013](0013-defer-local-ai.md) | Deferred | No local AI dependency in MVP |
| [0014](0014-explicit-handlers-before-mediator-library.md) | Accepted for Version 1 | Vertical slices and explicit command/query handlers before a mediator dependency |
| [0015](0015-coarse-grained-microservices.md) | Accepted for Version 1 | Coarse-grained services, service-owned databases, HTTP/JSON and NATS JetStream |
| [0016](0016-service-owned-hybrid-database-workflow.md) | Accepted for Portfolio Core pilot | Controlled DB-first scaffolding with service-owned persistence and reviewed EF migrations |
| [0017](0017-isolated-manual-simulation-accounts.md) | Accepted | Manual simulation aggregates and tables remain isolated from confirmed accounting |
| [0018](0018-apache-echarts-for-financial-visualization.md) | Accepted for simulation slice | Direct Apache ECharts integration with backend-authoritative calculations and accessible fallbacks |
| [0019](0019-google-oidc-bff-session.md) | Proposed | Google OIDC through a revocable cookie-based Gateway BFF session and internal IdentityAccess service |
| [0020](0020-gateway-internal-service-tokens.md) | Proposed | Short-lived audience-bound internal service tokens instead of browser identity headers/cookies |
| [0021](0021-resource-key-access-and-localization.md) | Proposed | Shared resource keys for roles, menus, pages, actions, endpoint policies, and localized UI text |
| [0022](0022-identityaccessdemo-error-message-catalog.md) | Accepted for scoped demo | IdentityAccessDemo-owned PostgreSQL error messages and local publication |
| [0023](0023-shared-error-catalog-service.md) | Proposed | Catalog service owns shared error text; services read published snapshots and Angular uses one alert service |
