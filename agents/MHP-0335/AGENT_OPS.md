# MHP-0335 — Explain methodology, excluded deals and uncertainty

**Type:** UI_DESIGN | **Epic:** EP-58 — Property-level buyer and seller pricing guidance | **Sprint:** S18 | **Priority:** P1  
**Current evidence-backed status:** Not Started | **Estimate (planning only):** 50 minutes  
**Prerequisites:** MHP-0331, MHP-0333, MHP-0334 | **Gate:** NONE

## One-sentence assignment
Publish source, sample count, geographic boundary, period, confidence and limitations

## In scope
- Deliver only the behavior for **Explain methodology, excluded deals and uncertainty** and the quoted acceptance criteria below.
- Target the *planned* paths: `src/web/features/premium/MetricExplainability.tsx`. Confirm paths/names in repository before editing.
- Input: `MethodDisclosure {sourceClass,n,period,areaBasis,excludedTypes,coverage,asOf}`.
- Output: `MethodDisclosure {sourceClass,n,period,areaBasis,excludedTypes,coverage,asOf}`.
- Write or update the smallest focused automated tests; include privacy/authorization edge where applicable.

## Out of scope
- Rebuilding unrelated modules, changing approved brand colors, claiming government title certainty, assuming access to official bulk APIs, inserting mock observations in production, introducing mandatory seller-document uploads.

## Small-context read order (four documents)
1. This `AGENT_OPS.md` (scope, prerequisites, steps).
2. `PSEUDOCODE.md` (logic; explicitly **not** pretested implementation).
3. `TEST_PLAN.md` (fixtures and observable results).
4. `HANDOFF.json` (machine-readable evidence and owner contract). Read existing `CONTEXT.md`, `CONTRACTS.md`, `README.md` only as needed, plus `../../stories/MHP-0335.md`.

## STOP before coding
1. Confirm `git status --short`, `git branch --show-current`, `git rev-parse HEAD`. Never overwrite uncommitted changes.
2. Resolve hard predecessors `MHP-0331, MHP-0333, MHP-0334`: each must have a reviewed **Done** record, real test evidence and accepted output. A CSV that says Not Started is NOT approval.
3. Check gate `NONE`; if pending, hold protected work. You may prepare local synthetic tests or documentation without invoking unapproved external systems.
4. Compare planned target paths against actual repository. Paths are still proposed and must be verified.
5. If real GraphQL schema differs from docs, record an ADR/contract discrepancy and stop incompatible edits.
6. Check source use, permission expiry, rate limits, provenance, location confidence and relevant human approvals.

## Implementation plan — one scope only
1. **Inspect:** locate existing module/component and nearest tests. Record resolved path, actual method/operation name, schema and current behavior.
2. **Contract:** write the smallest input/output type and errors for `Explain methodology, excluded deals and uncertainty`; preserve backward compatibility.
3. **Logic:** apply the specific algorithm in `PSEUDOCODE.md`; replace placeholder names with repository classes and real domain constraints.
4. **Persistence/transport:** if mutation, enforce authorization, idempotency, transaction boundaries and audit; if read, enforce filtering, pagination, data coverage and role-safe projection.
5. **UI parity:** if any UI affected, bind actual input values to typed operation; show loading, empty, invalid, denied, network error, source-unavailable and success; respect V5.3 tokens and screen layout.
6. **Tests:** execute the scenario matrix in `TEST_PLAN.md`, negative first when changing authorization/data.
7. **Evidence:** record actual diff paths, tested commit SHA, commands, output, access review, visual screenshot (UI only), and rollback procedure. Then request reviewer approval; don't self-mark Done.

## Story-specific acceptance criteria (must all be checked)
AC1 Given the documented input contract, when explain methodology, excluded deals and uncertainty, then buyer can inspect what was compared and why. | AC2 Given malformed, sparse or ineligible input, then low n, old period and mixed area never show confidently precise number. | AC3 Given an unauthorized actor, then no source-linked private names leaked via explanation. | AC4 Synthetic deterministic tests prove outputs and edge cases with evidence; source and rights states are preserved.

## Domain risk / blockers
Compliance copy signoff; codebase was not inspected

**External prerequisites:** Compliance copy signoff  
**Rollback plan:** Revert targeted module src/web/features/premium/MetricExplainability.tsx, database migration by safe forward migration if already deployed; turn off premium feature switch.
