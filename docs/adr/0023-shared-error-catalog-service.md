# ADR-0023: Shared Error Catalog Service

## Status

Proposed on 2026-11-16. The owner approved the direction; the implementation evidence gate remains open.

## Context

ADR-0022 implemented database-backed error text only in IdentityAccessDemo. The owner clarified that backend resolution must be reusable by every service and Angular presentation by every page. A shared database connection from every service would couple their schemas and operational permissions. LedgerLens already has one PostgreSQL server with separate logical databases and a Gateway.

## Decision

Create a dedicated ErrorCatalog service and logical PostgreSQL database. It alone owns error templates, revision history, publication, and migrations. Other services use a shared .NET resolver contract; Angular uses one application-level error/alert service through Gateway. Every client reads only a published snapshot or a catalog API, never the catalog database directly. Backend services retain the last valid published snapshot during catalog outages; an absent code uses the safe fixed fallback while preserving the original HTTP status and code. Central publication validates English/Thai numbered placeholders and versions. All resources stay loopback-only.

Stable feature error codes remain in source and owned by their features. The catalog owns wording, not HTTP classification or business error kinds. Runtime replacement values are explicitly supplied and approved for client disclosure. Database contents never become permission or authorization decisions.

## Migration and evidence gate

Keep the IdentityAccessDemo database and ADR-0022 behavior until a verified copy/reconciliation of existing published messages and revisions is available. Migrate common errors and each service in tested slices, then retire RESX paths only after every API and Angular page uses the shared resolver. Verify migration/model drift, snapshot refresh and outage, publish/restart behavior, Gateway routing, cultures, placeholders, privacy, and full distributed flow before marking this ADR Accepted.
