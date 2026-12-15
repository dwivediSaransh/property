# MHP-0559 — Wire EVIDENCEDETAIL mobile + web screen to typed API and backend

**Type:** RESEARCH | **Epic:** EP-88 — Verification, research and field staff workflow API integration | **Sprint:** S49 | **Priority:** P0  
**Current evidence-backed status:** Not Started | **Estimate (planning only):** 45 minutes  
**Prerequisites:** MHP-0532, MHP-0506, MHP-0558 | **Gate:** DESIGN PALETTE APPROVED; API SCHEMA AND REPO PATH REVIEW PENDING

## One-sentence assignment
Bind all 6 elements in EVIDENCEDETAIL wireframe on desktop and mobile to API publicEvidenceDetails (ResearchQuery.PublicEvidence), including auth, error, pagination, accessibility and provenance states. UI CTA navigateToSources.

## In scope
- Deliver only the behavior for **Wire EVIDENCEDETAIL mobile + web screen to typed API and backend** and the quoted acceptance criteria below.
- Target the *planned* paths: `apps/mobile/src/features/...; apps/web/src/features/...; services/api/Features/...; tests/integration/...`. Confirm paths/names in repository before editing.
- Input: `See contracts/screens/SCREEN.json and UI_API_Field_Bindings.csv`.
- Output: `No fake empty values; GraphQL response and typed UI state per screen contract`.
- Write or update the smallest focused automated tests; include privacy/authorization edge where applicable.

## Out of scope
- Rebuilding unrelated modules, changing approved brand colors, claiming government title certainty, assuming access to official bulk APIs, inserting mock observations in production, introducing mandatory seller-document uploads.

## Small-context read order (four documents)
1. This `AGENT_OPS.md` (scope, prerequisites, steps).
2. `PSEUDOCODE.md` (logic; explicitly **not** pretested implementation).
3. `TEST_PLAN.md` (fixtures and observable results).
4. `HANDOFF.json` (machine-readable evidence and owner contract). Read existing `CONTEXT.md`, `CONTRACTS.md`, `README.md` only as needed, plus `../../stories/MHP-0559.md`.

## STOP before coding
1. Confirm `git status --short`, `git branch --show-current`, `git rev-parse HEAD`. Never overwrite uncommitted changes.
2. Resolve hard predecessors `MHP-0532, MHP-0506, MHP-0558`: each must have a reviewed **Done** record, real test evidence and accepted output. A CSV that says Not Started is NOT approval.
3. Check gate `DESIGN PALETTE APPROVED; API SCHEMA AND REPO PATH REVIEW PENDING`; if pending, hold protected work. You may prepare local synthetic tests or documentation without invoking unapproved external systems.
4. Compare planned target paths against actual repository. Planned paths include placeholders; do not create a literal ellipsis-named module.
5. If real GraphQL schema differs from docs, record an ADR/contract discrepancy and stop incompatible edits.
6. Check source use, permission expiry, rate limits, provenance, location confidence and relevant human approvals.

## Implementation plan — one scope only
1. **Inspect:** locate existing module/component and nearest tests. Record resolved path, actual method/operation name, schema and current behavior.
2. **Contract:** write the smallest input/output type and errors for `Wire EVIDENCEDETAIL mobile + web screen to typed API and backend`; preserve backward compatibility.
3. **Logic:** apply the specific algorithm in `PSEUDOCODE.md`; replace placeholder names with repository classes and real domain constraints.
4. **Persistence/transport:** if mutation, enforce authorization, idempotency, transaction boundaries and audit; if read, enforce filtering, pagination, data coverage and role-safe projection.
5. **UI parity:** if any UI affected, bind actual input values to typed operation; show loading, empty, invalid, denied, network error, source-unavailable and success; respect V5.3 tokens and screen layout.
6. **Tests:** execute the scenario matrix in `TEST_PLAN.md`, negative first when changing authorization/data.
7. **Evidence:** record actual diff paths, tested commit SHA, commands, output, access review, visual screenshot (UI only), and rollback procedure. Then request reviewer approval; don't self-mark Done.

## Story-specific acceptance criteria (must all be checked)
Success: correctly typed state->API->server->response->render; Invalid: field error; Denied: no sensitive data; Offline: retry; Source: coverage-aware.

## Domain risk / blockers
Application repo not connected; API names proposed; source permissions, app signing and device tests pending

**External prerequisites:** Code repo, API deploy targets, authorized Maharashtra data rights, Google Maps keys, mobile signing if needed  
**Rollback plan:** Revert scoped client, server and database migrations; disable feature flag; retain audit
