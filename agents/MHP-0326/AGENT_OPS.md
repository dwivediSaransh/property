# MHP-0326 — Implement privacy-safe spatial aggregation cells

**Type:** GEO | **Epic:** EP-57 — Hyperlocal transaction heat maps and liquidity | **Sprint:** S17 | **Priority:** P0  
**Current evidence-backed status:** Not Started | **Estimate (planning only):** 50 minutes  
**Prerequisites:** MHP-0325, MHP-0320 | **Gate:** NONE

## One-sentence assignment
Use fixed cell polygons and minimum group size; label boundaries and no-data tiles

## In scope
- Deliver only the behavior for **Implement privacy-safe spatial aggregation cells** and the quoted acceptance criteria below.
- Target the *planned* paths: `src/api/Features/Market/Geo/MarketCellBuilder.cs`. Confirm paths/names in repository before editing.
- Input: `BuildCells(events,region,zoom)`.
- Output: `{cellId,polygon,quality,n}`.
- Write or update the smallest focused automated tests; include privacy/authorization edge where applicable.

## Out of scope
- Rebuilding unrelated modules, changing approved brand colors, claiming government title certainty, assuming access to official bulk APIs, inserting mock observations in production, introducing mandatory seller-document uploads.

## Small-context read order (four documents)
1. This `AGENT_OPS.md` (scope, prerequisites, steps).
2. `PSEUDOCODE.md` (logic; explicitly **not** pretested implementation).
3. `TEST_PLAN.md` (fixtures and observable results).
4. `HANDOFF.json` (machine-readable evidence and owner contract). Read existing `CONTEXT.md`, `CONTRACTS.md`, `README.md` only as needed, plus `../../stories/MHP-0326.md`.

## STOP before coding
1. Confirm `git status --short`, `git branch --show-current`, `git rev-parse HEAD`. Never overwrite uncommitted changes.
2. Resolve hard predecessors `MHP-0325, MHP-0320`: each must have a reviewed **Done** record, real test evidence and accepted output. A CSV that says Not Started is NOT approval.
3. Check gate `NONE`; if pending, hold protected work. You may prepare local synthetic tests or documentation without invoking unapproved external systems.
4. Compare planned target paths against actual repository. Paths are still proposed and must be verified.
5. If real GraphQL schema differs from docs, record an ADR/contract discrepancy and stop incompatible edits.
6. Check account-level access and avoid treating demo fixtures as production data.

## Implementation plan — one scope only
1. **Inspect:** locate existing module/component and nearest tests. Record resolved path, actual method/operation name, schema and current behavior.
2. **Contract:** write the smallest input/output type and errors for `Implement privacy-safe spatial aggregation cells`; preserve backward compatibility.
3. **Logic:** apply the specific algorithm in `PSEUDOCODE.md`; replace placeholder names with repository classes and real domain constraints.
4. **Persistence/transport:** if mutation, enforce authorization, idempotency, transaction boundaries and audit; if read, enforce filtering, pagination, data coverage and role-safe projection.
5. **UI parity:** if any UI affected, bind actual input values to typed operation; show loading, empty, invalid, denied, network error, source-unavailable and success; respect V5.3 tokens and screen layout.
6. **Tests:** execute the scenario matrix in `TEST_PLAN.md`, negative first when changing authorization/data.
7. **Evidence:** record actual diff paths, tested commit SHA, commands, output, access review, visual screenshot (UI only), and rollback procedure. Then request reviewer approval; don't self-mark Done.

## Story-specific acceptance criteria (must all be checked)
AC1 Given the documented input contract, when implement privacy-safe spatial aggregation cells, then events contribute to one chosen aggregation cell for period. | AC2 Given malformed, sparse or ineligible input, then sparse cells do not expose exact transaction points. | AC3 Given an unauthorized actor, then only aggregate geometry publicly returned. | AC4 Synthetic deterministic tests prove outputs and edge cases with evidence; source and rights states are preserved.

## Domain risk / blockers
Map tile license; codebase was not inspected

**External prerequisites:** Map tile license  
**Rollback plan:** Revert targeted module src/api/Features/Market/Geo/MarketCellBuilder.cs, database migration by safe forward migration if already deployed; turn off premium feature switch.
