# IdentityAccessDemo Error Message Catalog Specification

Status: Proposed specification; no source implementation is authorized by this document alone. Last reviewed: 2026-11-16.

## Problem Statement

The owner wants `UsersCreateEndpoint` to contain route mapping only. Its current request execution and HTTP result logic make the endpoint harder to read and reuse as a pattern. Error text is currently split between shared and service-specific RESX resources, which creates edit conflicts when several developers change translations. The owner wants IdentityAccessDemo error text to be editable without a deployment while stable text error codes remain visible to callers. The same catalog should serve backend and Angular errors, including messages with runtime values.

## Solution

Start with the loopback-only IdentityAccessDemo. Keep the operation's typed Application results, HTTP status semantics, shared success envelope, and Problem Details response family. Make `UsersCreateEndpoint` register its route and metadata and delegate request execution to a separate HTTP class. Put English and Thai error message templates in IdentityAccessDemo-owned PostgreSQL. A central backend resolver retrieves a template by error code and culture, validates numbered replacement slots, formats it with explicitly supplied runtime values, and returns safe display text. Angular calls an IdentityAccessDemo catalog API through the Gateway using a feature-level error service; it never reads PostgreSQL directly. A local-only administration command can review and publish message edits without deploying the application.

The catalog stores complete templates such as `ไม่พบ User: {0}`, not a prefix followed by text assembled in each caller. `{0}`, `{1}`, and later slots refer to ordered values supplied at runtime; those values are not stored in the message catalog. Error codes are strings declared once per feature. Demo-owned error codes include a case-sensitive `.Error.` segment, for example `identity_demo.users.Error.email_already_exists`.

## User Stories

1. As a developer, I want `UsersCreateEndpoint` to register only the route and metadata, so that I can identify the HTTP entry point quickly.
2. As a developer, I want request execution and HTTP result mapping in a separate class, so that the endpoint file has no business or response branching.
3. As a developer, I want each IdentityAccessDemo feature to declare its text error codes once, so that different call sites do not drift or repeatedly edit one global list.
4. As an API caller, I want the same HTTP status and Problem Details structure after this change, so that expected errors remain machine-readable.
5. As an API caller, I want a distinct stable code for each admitted failure, so that I do not have to parse translated text.
6. As an English-speaking user, I want published English error text, so that I understand what happened.
7. As a Thai-speaking user, I want published Thai error text, so that I understand what happened.
8. As a user, I want a runtime value to appear in the right place in my language's sentence, so that a message can identify the affected item clearly.
9. As a developer, I want to pass runtime values separately from catalog templates, so that variable data does not become a database translation record.
10. As a developer, I want one backend resolver for code, culture, and ordered values, so that endpoints do not repeat database queries or formatting logic.
11. As an Angular developer, I want one feature-level error service for API and page-originated errors, so that page components do not implement catalog access or formatting separately.
12. As a browser user, I want Angular to obtain messages through the Gateway, so that it does not require direct database access.
13. As an administrator using the local tool, I want to edit and publish a translation without redeploying, so that wording corrections can take effect independently of code releases.
14. As an administrator, I want a version and audit record for each publication, so that I can review who changed a message and recover its prior wording.
15. As an administrator, I want publication to reject invalid or mismatched numbered slots, so that a translation edit cannot break error rendering at runtime.
16. As a user, I want the original error code and HTTP status preserved when a catalog lookup fails, so that a missing message does not disguise the underlying outcome.
17. As a user, I want a clear safe notice that the message was not found in the DB when lookup fails, so that the interface never shows raw database or formatting exceptions.
18. As an operator, I want lookup failures logged with safe diagnostic context, so that I can distinguish an absent code from an unavailable database without exposing personal data.
19. As a maintainer, I want an initial English/Thai catalog in an ephemeral demo database, so that a fresh local environment is usable without manual data entry.
20. As a maintainer, I want existing create, retry, conflict, and get-one behavior verified through the Gateway after migration, so that message work does not change user persistence semantics.
21. As an IdentityAccessDemo user, I want errors shown in a consistent, readable alert, so that I can notice and understand a failed action.
22. As an Angular developer, I want the page to call a shared alert service instead of SweetAlert2 directly, so that error presentation remains consistent and testable.

## Implementation Decisions

- Scope is IdentityAccessDemo error messages only, including common failure responses emitted by that demo and local errors on its Angular page. Other services and ordinary non-error UI text keep their present behavior.
- The first catalog uses IdentityAccessDemo's existing service-owned PostgreSQL and EF Core boundary. No NoSQL runtime or cross-service catalog is introduced. The catalog is not merged with the proposed IdentityAccess authorization and UI-resource catalog.
- The database stores immutable code identity, culture, complete title/detail templates, published version/state, and audit history. Seed the initial English and Thai messages once; subsequent migrations or application starts must not overwrite administrator-published text.
- Demo-owned error codes use case-sensitive dotted text with `.Error.`; the code is an identifier, not display copy. Changing existing demo codes is a public contract change: check for consumers and update direct API, Gateway, and Angular contract coverage before replacing them. Do not create silent aliases.
- Keep typed expected failures in Application independent of HTTP, database localization, and text formatting. The API boundary maps failure kind to HTTP status and code, then resolves display text. Unexpected exceptions remain centralized and return generic safe `500` Problem Details.
- The central backend resolver accepts code, culture, ordered values, and cancellation. Every IdentityAccessDemo error path, including malformed request and unexpected failure, uses this resolver for client-visible text; the demo no longer uses RESX for those messages.
- Use .NET-style numbered slots starting at `{0}`. Validate template syntax and the exact required slot set when publishing; formatting accepts only values explicitly allowed by the error-producing operation. No exception message, secret, credential, or arbitrary object string is accepted as a replacement value.
- Preserve `application/problem+json`, status, `code`, trace/correlation identifiers, and field-keyed validation errors. Dynamic replacement values exposed to Angular must be separately allowlisted as safe client-visible data. Do not expose a new value merely because a template references it.
- The Angular feature service obtains translated text from the catalog API by code and ordered values, including errors originating in the page. Catalog requests with values such as email use a request body rather than a URL query string. The backend resolves server errors before returning Problem Details; the agreed Angular code lookup may therefore produce a second catalog read for a server error. Measure this in the demo before considering caching or a broader rollout.
- `IdentityAccessDemoPage` presents errors with a feature-level Angular alert service backed by the core SweetAlert2 package. The page supplies only the error code and explicitly allowed values; the error service resolves the display text, then the alert service presents it as plain text rather than HTML. Successful-action feedback remains inline. Do not add a separate Angular wrapper dependency. SweetAlert2 is a candidate until exact-version license, audit, bundle, accessibility/focus, and dependency-admission checks pass.
- If code, culture, database access, or template formatting fails, keep the original failure's status and code and return a fixed safe notice that the message was not found in the DB. Log the internal reason without raw runtime values. Success responses must not depend on message lookup.
- English and Thai are the supported initial cultures. An unsupported requested culture uses English. A missing Thai row may use the published English row; if no usable row exists, use the fixed missing-message notice and retain the code.
- Message editing and publishing happen through a local-only internal command with reviewed changes, version checks, and an audit record. The unauthenticated demo does not expose an administration HTTP endpoint or screen.
- Keep the Gateway and all supporting endpoints loopback-only and continue using synthetic `@example.test` identity data. A message that echoes an email is suitable only when that value is approved for disclosure; future sign-in and account-discovery flows require a separate user-enumeration review.
- Before source implementation, reconcile the governing unified API contract plan and IdentityAccess/UI localization architecture, which currently prescribe RESX and prohibit database-backed API errors. Record the database-backed exception to that policy in a reviewed ADR covering ownership, publication authority, fallback, availability, audit, and safe formatting.

## Testing Decisions

- Test observable behavior rather than private resolver methods or the exact class layout. The main seam is IdentityAccessDemo HTTP through the Gateway against ephemeral PostgreSQL; reuse the existing API test-host and distributed test patterns.
- Cover `UsersCreate` success, malformed/invalid request, duplicate email, request-ID conflict, invalid handler result, and unexpected failure. Verify unchanged status, `Location`, envelope, Problem Details shape, correlation, and non-disclosure.
- Cover English, Thai, unsupported culture, missing translation, absent code, unavailable catalog, invalid published template, numbered slots with one and multiple values, and literal braces. Verify the code remains present and fallback never includes exception text.
- Test publication with a new version, stale-version rejection, audit history, initial seed behavior, and preservation of published edits after restart or migration rerun.
- Use Angular HTTP/component tests to verify code lookup for API and page errors, ordered values, language selection, safe fallback, and text rendering without HTML interpretation. Reuse the existing IdentityAccessDemo API and shared Problem Details test patterns.
- Verify the shared alert-service boundary for create/get-one failures, fallback, focus behavior, and safe text presentation; a browser pass must confirm the alert is usable with keyboard and screen-reader semantics.
- Run the focused .NET and Angular tests, migration/model-drift check, production builds, docs check, privacy checks, and `git diff --check`. Use synthetic data only in tracked tests and ephemeral database runs.

## Out of Scope

- Moving error messages of Portfolio Core, Market Data, Gateway, or other services to this catalog.
- Replacing non-error Angular UI text or the proposed permission/resource catalog.
- Introducing MongoDB, another NoSQL store, a new shared catalog service, or direct browser-to-database access.
- Implementing sign-in, authorization, an Admin web page, non-loopback exposure, import/export, or other IdentityAccessDemo operations.
- Changing the financial services' error contract or database ownership.

## Further Notes

This is a specification of the owner's decisions, not a claim that the behavior is implemented. The current demo reads error text from RESX and the Angular page reads the returned Problem Details text. Its existing test host and distributed PostgreSQL/Gateway flow provide the preferred acceptance seams. The owner's explicit request is for this Markdown file; no issue-tracker item or triage label is created in this task.
