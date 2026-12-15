# MHP-0295 — Implement property taxonomy SEO landing pages and canonicals

**Type:** DOC_GOVERNANCE | **Epic:** EP-52 — Competitive SEO, acquisition, accessibility and privacy UX | **Sprint:** S09 | **Priority:** P1  
**Current evidence-backed status:** Not Started | **Estimate (planning only):** 55 minutes  
**Prerequisites:** MHP-0148, MHP-0165, MHP-0215 | **Gate:** G09

## One-sentence assignment
Index permitted listing categories and readable locality routes with canonical URLs. Implement only the declared file/contract plus its closest tests.

## In scope
- Deliver only the behavior for **Implement property taxonomy SEO landing pages and canonicals** and the quoted acceptance criteria below.
- Target the *planned* paths: `apps/web/app/buy/[city]/[category]/page.tsx`. Confirm paths/names in repository before editing.
- Input: `SeoPage(city,category)`.
- Output: `Metadata+Results`.
- Write or update the smallest focused automated tests; include privacy/authorization edge where applicable.

## Out of scope
- Rebuilding unrelated modules, changing approved brand colors, claiming government title certainty, assuming access to official bulk APIs, inserting mock observations in production, introducing mandatory seller-document uploads.

## Small-context read order (four documents)
1. This `AGENT_OPS.md` (scope, prerequisites, steps).
2. `PSEUDOCODE.md` (logic; explicitly **not** pretested implementation).
3. `TEST_PLAN.md` (fixtures and observable results).
4. `HANDOFF.json` (machine-readable evidence and owner contract). Read existing `CONTEXT.md`, `CONTRACTS.md`, `README.md` only as needed, plus `../../stories/MHP-0295.md`.

## STOP before coding
1. Confirm `git status --short`, `git branch --show-current`, `git rev-parse HEAD`. Never overwrite uncommitted changes.
2. Resolve hard predecessors `MHP-0148, MHP-0165, MHP-0215`: each must have a reviewed **Done** record, real test evidence and accepted output. A CSV that says Not Started is NOT approval.
3. Check gate `G09`; if pending, hold protected work. You may prepare local synthetic tests or documentation without invoking unapproved external systems.
4. Compare planned target paths against actual repository. Paths are still proposed and must be verified.
5. If real GraphQL schema differs from docs, record an ADR/contract discrepancy and stop incompatible edits.
6. Check source use, permission expiry, rate limits, provenance, location confidence and relevant human approvals.

## Implementation plan — one scope only
1. **Inspect:** locate existing module/component and nearest tests. Record resolved path, actual method/operation name, schema and current behavior.
2. **Contract:** write the smallest input/output type and errors for `Implement property taxonomy SEO landing pages and canonicals`; preserve backward compatibility.
3. **Logic:** apply the specific algorithm in `PSEUDOCODE.md`; replace placeholder names with repository classes and real domain constraints.
4. **Persistence/transport:** if mutation, enforce authorization, idempotency, transaction boundaries and audit; if read, enforce filtering, pagination, data coverage and role-safe projection.
5. **UI parity:** if any UI affected, bind actual input values to typed operation; show loading, empty, invalid, denied, network error, source-unavailable and success; respect V5.3 tokens and screen layout.
6. **Tests:** execute the scenario matrix in `TEST_PLAN.md`, negative first when changing authorization/data.
7. **Evidence:** record actual diff paths, tested commit SHA, commands, output, access review, visual screenshot (UI only), and rollback procedure. Then request reviewer approval; don't self-mark Done.

## Story-specific acceptance criteria (must all be checked)
AC1: Index permitted listing categories and readable locality routes with canonical URLs. AC2: Search spam filters and private listings are not indexable. AC3: Never expose owner contact, private parcel docs or buyer saved searches. AC4: typed contract `SeoPage(city,category)->Metadata+Results` is checked against agreed GraphQL/REST/model and synthetic fixtures. AC5: MHP-0295-POS..MHP-0295-E2E cover nominal, invalid, authorization, retry/rollback, and integrated path; evidence recorded before Done. AC6: source rights/privacy/accuracy limits display Unavailable or Pending, never fabricated certainty.

## Domain risk / blockers
Actual repository paths, provider licences and credentials unverified; human gate approval pending. No code executed.

**External prerequisites:** Source licence/DSA, access/credentials and legal review where applicable; never silently assume access  
**Rollback plan:** If regression, revert apps/web/app/buy/[city]/[category]/page.tsx or disable scoped feature flag; preserve safe data, do not delete evidence.
