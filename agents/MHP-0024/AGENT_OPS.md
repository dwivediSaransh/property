# MHP-0024 — Create measurement unit conversion helper

**Type:** BACKEND | **Epic:** EP-04 — Maharashtra property taxonomy and geo reference | **Sprint:** S02 | **Priority:** P0  
**Current evidence-backed status:** Not Started | **Estimate (planning only):** 50 minutes  
**Prerequisites:** MHP-0022, MHP-0023 | **Gate:** G00

## One-sentence assignment
Area helper converts square feet, square metres, acres and hectares with rounding rules

## In scope
- Deliver only the behavior for **Create measurement unit conversion helper** and the quoted acceptance criteria below.
- Target the *planned* paths: `services/api/Modules/Property/AreaConverter.cs`. Confirm paths/names in repository before editing.
- Input: `Existing bounded input for Create measurement unit conversion helper (inspect repo and approved contract).`.
- Output: `Area helper converts square feet, square metres, acres and hectares with rounding rules`.
- Write or update the smallest focused automated tests; include privacy/authorization edge where applicable.

## Out of scope
- Rebuilding unrelated modules, changing approved brand colors, claiming government title certainty, assuming access to official bulk APIs, inserting mock observations in production, introducing mandatory seller-document uploads.

## Small-context read order (four documents)
1. This `AGENT_OPS.md` (scope, prerequisites, steps).
2. `PSEUDOCODE.md` (logic; explicitly **not** pretested implementation).
3. `TEST_PLAN.md` (fixtures and observable results).
4. `HANDOFF.json` (machine-readable evidence and owner contract). Read existing `CONTEXT.md`, `CONTRACTS.md`, `README.md` only as needed, plus `../../stories/MHP-0024.md`.

## STOP before coding
1. Confirm `git status --short`, `git branch --show-current`, `git rev-parse HEAD`. Never overwrite uncommitted changes.
2. Resolve hard predecessors `MHP-0022, MHP-0023`: each must have a reviewed **Done** record, real test evidence and accepted output. A CSV that says Not Started is NOT approval.
3. Check gate `G00`; if pending, hold protected work. You may prepare local synthetic tests or documentation without invoking unapproved external systems.
4. Compare planned target paths against actual repository. Paths are still proposed and must be verified.
5. If real GraphQL schema differs from docs, record an ADR/contract discrepancy and stop incompatible edits.
6. Check account-level access and avoid treating demo fixtures as production data.

## Implementation plan — one scope only
1. **Inspect:** locate existing module/component and nearest tests. Record resolved path, actual method/operation name, schema and current behavior.
2. **Contract:** write the smallest input/output type and errors for `Create measurement unit conversion helper`; preserve backward compatibility.
3. **Logic:** apply the specific algorithm in `PSEUDOCODE.md`; replace placeholder names with repository classes and real domain constraints.
4. **Persistence/transport:** if mutation, enforce authorization, idempotency, transaction boundaries and audit; if read, enforce filtering, pagination, data coverage and role-safe projection.
5. **UI parity:** if any UI affected, bind actual input values to typed operation; show loading, empty, invalid, denied, network error, source-unavailable and success; respect V5.3 tokens and screen layout.
6. **Tests:** execute the scenario matrix in `TEST_PLAN.md`, negative first when changing authorization/data.
7. **Evidence:** record actual diff paths, tested commit SHA, commands, output, access review, visual screenshot (UI only), and rollback procedure. Then request reviewer approval; don't self-mark Done.

## Story-specific acceptance criteria (must all be checked)
AC1 Given a correctly authorized actor and valid prerequisites, when create measurement unit conversion helper is executed, then area helper converts square feet, square metres, acres and hectares with rounding rules | AC2 Given invalid or contradictory input, when the operation is attempted, then reject zero or negative area | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in services/api/Modules/Property/AreaConverter.cs is covered by a focused passing positive, negative and access-control/review test with attached evidence; AC5 (marketplace regression): Normalize sq ft, sq m, acre, guntha, hectare to a canonical square metre; separate land area, built-up and carpet area.

## Domain risk / blockers
No implementation evidence; validate against real repository before editing | Updated regression tests not executed

**External prerequisites:** None documented; verify for this story.  
**Rollback plan:** Revert planned change at services/api/Modules/Property/AreaConverter.cs; preserve evidence.
