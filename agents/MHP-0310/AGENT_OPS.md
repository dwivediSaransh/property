# MHP-0310 — Freeze price metric contracts

**Type:** API_CONTRACT | **Epic:** EP-54 — Premium market intelligence and legal scope | **Sprint:** S14 | **Priority:** P0  
**Current evidence-backed status:** Not Started | **Estimate (planning only):** 50 minutes  
**Prerequisites:** MHP-0309, MHP-0201 | **Gate:** NONE

## One-sentence assignment
Document normalized rates, mean, median, P25/P75, transaction count and provenance semantics

## In scope
- Deliver only the behavior for **Freeze price metric contracts** and the quoted acceptance criteria below.
- Target the *planned* paths: `contracts/market/metric_catalog.yaml`. Confirm paths/names in repository before editing.
- Input: `Metric {metricId,formula,unit,areaBasis,window,filters,minN,sourceType}`.
- Output: `Metric {metricId,formula,unit,areaBasis,window,filters,minN,sourceType}`.
- Write or update the smallest focused automated tests; include privacy/authorization edge where applicable.

## Out of scope
- Rebuilding unrelated modules, changing approved brand colors, claiming government title certainty, assuming access to official bulk APIs, inserting mock observations in production, introducing mandatory seller-document uploads.

## Small-context read order (four documents)
1. This `AGENT_OPS.md` (scope, prerequisites, steps).
2. `PSEUDOCODE.md` (logic; explicitly **not** pretested implementation).
3. `TEST_PLAN.md` (fixtures and observable results).
4. `HANDOFF.json` (machine-readable evidence and owner contract). Read existing `CONTEXT.md`, `CONTRACTS.md`, `README.md` only as needed, plus `../../stories/MHP-0310.md`.

## STOP before coding
1. Confirm `git status --short`, `git branch --show-current`, `git rev-parse HEAD`. Never overwrite uncommitted changes.
2. Resolve hard predecessors `MHP-0309, MHP-0201`: each must have a reviewed **Done** record, real test evidence and accepted output. A CSV that says Not Started is NOT approval.
3. Check gate `NONE`; if pending, hold protected work. You may prepare local synthetic tests or documentation without invoking unapproved external systems.
4. Compare planned target paths against actual repository. Paths are still proposed and must be verified.
5. If real GraphQL schema differs from docs, record an ADR/contract discrepancy and stop incompatible edits.
6. Check account-level access and avoid treating demo fixtures as production data.

## Implementation plan — one scope only
1. **Inspect:** locate existing module/component and nearest tests. Record resolved path, actual method/operation name, schema and current behavior.
2. **Contract:** write the smallest input/output type and errors for `Freeze price metric contracts`; preserve backward compatibility.
3. **Logic:** apply the specific algorithm in `PSEUDOCODE.md`; replace placeholder names with repository classes and real domain constraints.
4. **Persistence/transport:** if mutation, enforce authorization, idempotency, transaction boundaries and audit; if read, enforce filtering, pagination, data coverage and role-safe projection.
5. **UI parity:** if any UI affected, bind actual input values to typed operation; show loading, empty, invalid, denied, network error, source-unavailable and success; respect V5.3 tokens and screen layout.
6. **Tests:** execute the scenario matrix in `TEST_PLAN.md`, negative first when changing authorization/data.
7. **Evidence:** record actual diff paths, tested commit SHA, commands, output, access review, visual screenshot (UI only), and rollback procedure. Then request reviewer approval; don't self-mark Done.

## Story-specific acceptance criteria (must all be checked)
AC1 Given the documented input contract, when freeze price metric contracts, then median of eligible per-unit registered considerations uses matching area basis. | AC2 Given malformed, sparse or ineligible input, then missing carpet area never uses super-built-up denominator silently. | AC3 Given an unauthorized actor, then only reviewer-approved catalog versions can be published. | AC4 Synthetic deterministic tests prove outputs and edge cases with evidence; source and rights states are preserved.

## Domain risk / blockers
Domain statistician review; codebase was not inspected

**External prerequisites:** Domain statistician review  
**Rollback plan:** Revert targeted module contracts/market/metric_catalog.yaml, database migration by safe forward migration if already deployed; turn off premium feature switch.
