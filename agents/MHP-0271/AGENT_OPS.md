# MHP-0271 — Create source-scope and coverage DTO for each check

**Type:** API_CONTRACT | **Epic:** EP-48 — Evidence-to-buyer answers end-to-end with legal guardrails | **Sprint:** S09 | **Priority:** P0  
**Current evidence-backed status:** Not Started | **Estimate (planning only):** 55 minutes  
**Prerequisites:** MHP-0128, MHP-0225, MHP-0114 | **Gate:** G08

## One-sentence assignment
Every title, litigation and RERA answer exposes what was actually searched and when. Implement only the declared file/contract plus its closest tests.

## In scope
- Deliver only the behavior for **Create source-scope and coverage DTO for each check** and the quoted acceptance criteria below.
- Target the *planned* paths: `services/api/Domain/Verification/EvidenceCoverage.cs`. Confirm paths/names in repository before editing.
- Input: `Coverage(source,period,searchCriteria,recordIds,completeness)`.
- Output: `CoverageStatus`.
- Write or update the smallest focused automated tests; include privacy/authorization edge where applicable.

## Out of scope
- Rebuilding unrelated modules, changing approved brand colors, claiming government title certainty, assuming access to official bulk APIs, inserting mock observations in production, introducing mandatory seller-document uploads.

## Small-context read order (four documents)
1. This `AGENT_OPS.md` (scope, prerequisites, steps).
2. `PSEUDOCODE.md` (logic; explicitly **not** pretested implementation).
3. `TEST_PLAN.md` (fixtures and observable results).
4. `HANDOFF.json` (machine-readable evidence and owner contract). Read existing `CONTEXT.md`, `CONTRACTS.md`, `README.md` only as needed, plus `../../stories/MHP-0271.md`.

## STOP before coding
1. Confirm `git status --short`, `git branch --show-current`, `git rev-parse HEAD`. Never overwrite uncommitted changes.
2. Resolve hard predecessors `MHP-0128, MHP-0225, MHP-0114`: each must have a reviewed **Done** record, real test evidence and accepted output. A CSV that says Not Started is NOT approval.
3. Check gate `G08`; if pending, hold protected work. You may prepare local synthetic tests or documentation without invoking unapproved external systems.
4. Compare planned target paths against actual repository. Paths are still proposed and must be verified.
5. If real GraphQL schema differs from docs, record an ADR/contract discrepancy and stop incompatible edits.
6. Check source use, permission expiry, rate limits, provenance, location confidence and relevant human approvals.

## Implementation plan — one scope only
1. **Inspect:** locate existing module/component and nearest tests. Record resolved path, actual method/operation name, schema and current behavior.
2. **Contract:** write the smallest input/output type and errors for `Create source-scope and coverage DTO for each check`; preserve backward compatibility.
3. **Logic:** apply the specific algorithm in `PSEUDOCODE.md`; replace placeholder names with repository classes and real domain constraints.
4. **Persistence/transport:** if mutation, enforce authorization, idempotency, transaction boundaries and audit; if read, enforce filtering, pagination, data coverage and role-safe projection.
5. **UI parity:** if any UI affected, bind actual input values to typed operation; show loading, empty, invalid, denied, network error, source-unavailable and success; respect V5.3 tokens and screen layout.
6. **Tests:** execute the scenario matrix in `TEST_PLAN.md`, negative first when changing authorization/data.
7. **Evidence:** record actual diff paths, tested commit SHA, commands, output, access review, visual screenshot (UI only), and rollback procedure. Then request reviewer approval; don't self-mark Done.

## Story-specific acceptance criteria (must all be checked)
AC1: Every title, litigation and RERA answer exposes what was actually searched and when. AC2: Missing jurisdiction or stale evidence yields Unknown or NeedsReview. AC3: Buyer cannot access reviewer-only raw identities. AC4: typed contract `Coverage(source,period,searchCriteria,recordIds,completeness)->CoverageStatus` is checked against agreed GraphQL/REST/model and synthetic fixtures. AC5: MHP-0271-POS..MHP-0271-E2E cover nominal, invalid, authorization, retry/rollback, and integrated path; evidence recorded before Done. AC6: source rights/privacy/accuracy limits display Unavailable or Pending, never fabricated certainty.

## Domain risk / blockers
Actual repository paths, provider licences and credentials unverified; human gate approval pending. No code executed.

**External prerequisites:** Source licence/DSA, access/credentials and legal review where applicable; never silently assume access  
**Rollback plan:** If regression, revert services/api/Domain/Verification/EvidenceCoverage.cs or disable scoped feature flag; preserve safe data, do not delete evidence.
