# MHP-0306 — Assemble human-approved GA versus limited pilot launch certificate

**Type:** DOC_GOVERNANCE | **Epic:** EP-53 — Security, operations, support and market launch controls | **Sprint:** S13 | **Priority:** P0  
**Current evidence-backed status:** Not Started | **Estimate (planning only):** 55 minutes  
**Prerequisites:** MHP-0305, MHP-0252, MHP-0258, MHP-0264, MHP-0270, MHP-0276, MHP-0282, MHP-0288, MHP-0294, MHP-0300, MHP-0210, MHP-0240 | **Gate:** G10

## One-sentence assignment
Pilot permitted only within approved scope; GA requires all agreed exit criteria and UAT artifacts. Implement only the declared file/contract plus its closest tests.

## In scope
- Deliver only the behavior for **Assemble human-approved GA versus limited pilot launch certificate** and the quoted acceptance criteria below.
- Target the *planned* paths: `release/GO_NO_GO.md`. Confirm paths/names in repository before editing.
- Input: `GateEvidence(sourceRights,tests,security,legal,performance)`.
- Output: `Decision`.
- Write or update the smallest focused automated tests; include privacy/authorization edge where applicable.

## Out of scope
- Rebuilding unrelated modules, changing approved brand colors, claiming government title certainty, assuming access to official bulk APIs, inserting mock observations in production, introducing mandatory seller-document uploads.

## Small-context read order (four documents)
1. This `AGENT_OPS.md` (scope, prerequisites, steps).
2. `PSEUDOCODE.md` (logic; explicitly **not** pretested implementation).
3. `TEST_PLAN.md` (fixtures and observable results).
4. `HANDOFF.json` (machine-readable evidence and owner contract). Read existing `CONTEXT.md`, `CONTRACTS.md`, `README.md` only as needed, plus `../../stories/MHP-0306.md`.

## STOP before coding
1. Confirm `git status --short`, `git branch --show-current`, `git rev-parse HEAD`. Never overwrite uncommitted changes.
2. Resolve hard predecessors `MHP-0305, MHP-0252, MHP-0258, MHP-0264, MHP-0270, MHP-0276, MHP-0282, MHP-0288, MHP-0294, MHP-0300, MHP-0210, MHP-0240`: each must have a reviewed **Done** record, real test evidence and accepted output. A CSV that says Not Started is NOT approval.
3. Check gate `G10`; if pending, hold protected work. You may prepare local synthetic tests or documentation without invoking unapproved external systems.
4. Compare planned target paths against actual repository. Paths are still proposed and must be verified.
5. If real GraphQL schema differs from docs, record an ADR/contract discrepancy and stop incompatible edits.
6. Check account-level access and avoid treating demo fixtures as production data.

## Implementation plan — one scope only
1. **Inspect:** locate existing module/component and nearest tests. Record resolved path, actual method/operation name, schema and current behavior.
2. **Contract:** write the smallest input/output type and errors for `Assemble human-approved GA versus limited pilot launch certificate`; preserve backward compatibility.
3. **Logic:** apply the specific algorithm in `PSEUDOCODE.md`; replace placeholder names with repository classes and real domain constraints.
4. **Persistence/transport:** if mutation, enforce authorization, idempotency, transaction boundaries and audit; if read, enforce filtering, pagination, data coverage and role-safe projection.
5. **UI parity:** if any UI affected, bind actual input values to typed operation; show loading, empty, invalid, denied, network error, source-unavailable and success; respect V5.3 tokens and screen layout.
6. **Tests:** execute the scenario matrix in `TEST_PLAN.md`, negative first when changing authorization/data.
7. **Evidence:** record actual diff paths, tested commit SHA, commands, output, access review, visual screenshot (UI only), and rollback procedure. Then request reviewer approval; don't self-mark Done.

## Story-specific acceptance criteria (must all be checked)
AC1: Pilot permitted only within approved scope; GA requires all agreed exit criteria and UAT artifacts. AC2: Unapproved source/false trust claim/security blocker yields NoGo. AC3: No agent may mark regulator/legal approvals Done. AC4: typed contract `GateEvidence(sourceRights,tests,security,legal,performance)->Decision` is checked against agreed GraphQL/REST/model and synthetic fixtures. AC5: MHP-0306-POS..MHP-0306-E2E cover nominal, invalid, authorization, retry/rollback, and integrated path; evidence recorded before Done. AC6: source rights/privacy/accuracy limits display Unavailable or Pending, never fabricated certainty.

## Domain risk / blockers
Actual repository paths, provider licences and credentials unverified; human gate approval pending. No code executed.

**External prerequisites:** Source licence/DSA, access/credentials and legal review where applicable; never silently assume access  
**Rollback plan:** If regression, revert release/GO_NO_GO.md or disable scoped feature flag; preserve safe data, do not delete evidence.
