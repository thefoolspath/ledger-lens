# ADR-0022: IdentityAccessDemo Database Error Messages

## Status

Accepted for the scoped IdentityAccessDemo demonstration on 2026-11-16. Runtime verification and dependency closeout are recorded in plan 0007.08; this does not authorize a rollout to other services.

## Context

Plan 0004 uses source-controlled error codes and RESX messages and explicitly excludes an error-message table. The owner wants to reduce shared RESX edit conflicts and update error wording without redeploying. IdentityAccessDemo already has a service-owned PostgreSQL database and a loopback-only Angular/Gateway/API path. Its error catalog is separate from the proposed access-control/UI-resource catalog in ADR-0021.

## Decision

IdentityAccessDemo owns a PostgreSQL catalog keyed by stable text error code and culture. Demo-owned codes include `.Error.`. English and Thai rows store complete title and detail templates with numbered .NET placeholders such as `{0}` and `{1}`; runtime values stay outside the catalog. The API resolves messages through one scoped service after classifying an error and before returning Problem Details. Angular resolves error codes through the Gateway and shows errors through a SweetAlert2-backed service. `UsersCreateEndpoint` invokes the typed handler and delegates HTTP response mapping to a static API-only helper.

Initial rows are inserted once by an EF migration. A local-only publication command updates an existing row with an expected-version check and appends an audit revision in the same transaction. It validates format syntax and matching placeholder sets across languages. No unauthenticated administration HTTP endpoint is added. No cache is used in the demo, so published edits are visible without invalidation work. An absent or unavailable catalog retains the original status and code and emits a fixed safe missing-message notice; internal logs record the failure type without replacement values.

The catalog API accepts only demo-prefixed codes and bounded ordered values. Runtime values must be explicitly approved for client disclosure. The loopback-only, synthetic-data boundary remains; future authentication and account-discovery errors need a separate user-enumeration review.

## Alternatives considered

- Keep RESX: retains deployment-bound wording and edit conflicts for this demo.
- Add a central catalog service or NoSQL store: introduces another runtime or cross-service dependency for a small scoped catalog.
- Store only a sentence prefix and append values in code: prevents translators from moving values within a sentence.

## Consequences and evidence gate

This is a deliberate IdentityAccessDemo exception to plan 0004, not a replacement of the shared error policy. It adds a PostgreSQL read on error responses and a second read when Angular resolves the same code. Verify migration, lookup, publication/version conflict, fallback, Thai/English text, Gateway behavior, Angular alert behavior, package admission, and privacy before considering the demo stage complete. Preserve the existing Problem Details and success contracts apart from the approved demo code rename.
