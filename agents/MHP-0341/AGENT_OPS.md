# MHP-0341 — Implement native buyer/seller premium reports and coverage UI

**Type:** MOBILE | **Epic:** EP-59 — Web and React Native premium market experience | **Sprint:** S19 | **Priority:** P1  
**Current evidence-backed status:** Not Started | **Estimate (planning only):** 50 minutes  
**Prerequisites:** MHP-0340, MHP-0339, MHP-0336 | **Gate:** NONE

## One-sentence assignment
Price breakdown with legend, citations, saved report and unavailable states

## In scope
- Deliver only the behavior for **Implement native buyer/seller premium reports and coverage UI** and the quoted acceptance criteria below.
- Target the *planned* paths: `src/mobile/screens/MarketReportScreen.tsx`. Confirm paths/names in repository before editing.
- Input: `MarketReportScreen {reportId}`.
- Output: `MarketReportDto`.
- Write or update the smallest focused automated tests; include privacy/authorization edge where applicable.

## Out of scope
- Rebuilding unrelated modules, changing approved brand colors, claiming government title certainty, assuming access to official bulk APIs, inserting mock observations in production, introducing mandatory seller-document uploads.

## Small-context read order (four documents)
1. This `AGENT_OPS.md` (scope, prerequisites, steps).
2. `PSEUDOCODE.md` (logic; explicitly **not** pretested implementation).
3. `TEST_PLAN.md` (fixtures and observable results).
4. `HANDOFF.json` (machine-readable evidence and owner contract). Read existing `CONTEXT.md`, `CONTRACTS.md`, `README.md` only as needed, plus `../../stories/MHP-0341.md`.

## STOP before coding
1. Confirm `git status --short`, `git branch --show-current`, `git rev-parse HEAD`. Never overwrite uncommitted changes.
2. Resolve hard predecessors `MHP-0340, MHP-0339, MHP-0336`: each must have a reviewed **Done** record, real test evidence and accepted output. A CSV that says Not Started is NOT approval.
3. Check gate `NONE`; if pending, hold protected work. You may prepare local synthetic tests or documentation without invoking unapproved external systems.
4. Compare planned target paths against actual repository. Paths are still proposed and must be verified.
5. If real GraphQL schema differs from docs, record an ADR/contract discrepancy and stop incompatible edits.
6. Check account-level access and avoid treating demo fixtures as production data.

## Implementation plan — one scope only
1. **Inspect:** locate existing module/component and nearest tests. Record resolved path, actual method/operation name, schema and current behavior.
2. **Contract:** write the smallest input/output type and errors for `Implement native buyer/seller premium reports and coverage UI`; preserve backward compatibility.
3. **Logic:** apply the specific algorithm in `PSEUDOCODE.md`; replace placeholder names with repository classes and real domain constraints.
4. **Persistence/transport:** if mutation, enforce authorization, idempotency, transaction boundaries and audit; if read, enforce filtering, pagination, data coverage and role-safe projection.
5. **UI parity:** if any UI affected, bind actual input values to typed operation; show loading, empty, invalid, denied, network error, source-unavailable and success; respect V5.3 tokens and screen layout.
6. **Tests:** execute the scenario matrix in `TEST_PLAN.md`, negative first when changing authorization/data.
7. **Evidence:** record actual diff paths, tested commit SHA, commands, output, access review, visual screenshot (UI only), and rollback procedure. Then request reviewer approval; don't self-mark Done.

## Story-specific acceptance criteria (must all be checked)
AC1 Given the documented input contract, when implement native buyer/seller premium reports and coverage ui, then same fixture yields matching numbers web versus native. | AC2 Given malformed, sparse or ineligible input, then no source rights returns unavailable in both clients. | AC3 Given an unauthorized actor, then sensitive seller scenario is not sent to telemetry. | AC4 Synthetic deterministic tests prove outputs and edge cases with evidence; source and rights states are preserved.

## Domain risk / blockers
Store purchase policy review; codebase was not inspected

**External prerequisites:** Store purchase policy review  
**Rollback plan:** Revert targeted module src/mobile/screens/MarketReportScreen.tsx, database migration by safe forward migration if already deployed; turn off premium feature switch.
