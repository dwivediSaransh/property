# MHP-0410 — Define staff-acquired deed retention; no seller-upload requirement

**Type:** RESEARCH | **Epic:** EP-71 — Deed rights, private data handling and audit gates | **Sprint:** S31 | **Priority:** P0  
**Current evidence-backed status:** Not Started | **Estimate (planning only):** 60 minutes  
**Prerequisites:** MHP-0409, MHP-0315 | **Gate:** Rights approved for live records; synthetic work allowed

## One-sentence assignment
Authorized purchased/official deed handling: access rights, purpose, encryption, redaction, TTL and audit. Seller uploads not part of required workflow.

## In scope
- Deliver only the behavior for **Define staff-acquired deed retention; no seller-upload requirement** and the quoted acceptance criteria below.
- Target the *planned* paths: `src/api/Features/DataRights/DefinePurchasedDeedHandlingAndSellerUploadConsent.cs; tests/MarketIntelligence/MHP_0410Tests.cs`. Confirm paths/names in repository before editing.
- Input: `Listing declarations and/or staff-obtained licensed/official evidence; no user-uploaded legal papers required.`.
- Output: `Explicit NotAssessed/Unconfirmed status, source/coverage/reviewer/checkedAt when available; PII-safe public output.`.
- Write or update the smallest focused automated tests; include privacy/authorization edge where applicable.

## Out of scope
- Rebuilding unrelated modules, changing approved brand colors, claiming government title certainty, assuming access to official bulk APIs, inserting mock observations in production, introducing mandatory seller-document uploads.

## Small-context read order (four documents)
1. This `AGENT_OPS.md` (scope, prerequisites, steps).
2. `PSEUDOCODE.md` (logic; explicitly **not** pretested implementation).
3. `TEST_PLAN.md` (fixtures and observable results).
4. `HANDOFF.json` (machine-readable evidence and owner contract). Read existing `CONTEXT.md`, `CONTRACTS.md`, `README.md` only as needed, plus `../../stories/MHP-0410.md`.

## STOP before coding
1. Confirm `git status --short`, `git branch --show-current`, `git rev-parse HEAD`. Never overwrite uncommitted changes.
2. Resolve hard predecessors `MHP-0409, MHP-0315`: each must have a reviewed **Done** record, real test evidence and accepted output. A CSV that says Not Started is NOT approval.
3. Check gate `Rights approved for live records; synthetic work allowed`; if pending, hold protected work. You may prepare local synthetic tests or documentation without invoking unapproved external systems.
4. Compare planned target paths against actual repository. Paths are still proposed and must be verified.
5. If real GraphQL schema differs from docs, record an ADR/contract discrepancy and stop incompatible edits.
6. Check source use, permission expiry, rate limits, provenance, location confidence and relevant human approvals.

## Implementation plan — one scope only
1. **Inspect:** locate existing module/component and nearest tests. Record resolved path, actual method/operation name, schema and current behavior.
2. **Contract:** write the smallest input/output type and errors for `Define staff-acquired deed retention; no seller-upload requirement`; preserve backward compatibility.
3. **Logic:** apply the specific algorithm in `PSEUDOCODE.md`; replace placeholder names with repository classes and real domain constraints.
4. **Persistence/transport:** if mutation, enforce authorization, idempotency, transaction boundaries and audit; if read, enforce filtering, pagination, data coverage and role-safe projection.
5. **UI parity:** if any UI affected, bind actual input values to typed operation; show loading, empty, invalid, denied, network error, source-unavailable and success; respect V5.3 tokens and screen layout.
6. **Tests:** execute the scenario matrix in `TEST_PLAN.md`, negative first when changing authorization/data.
7. **Evidence:** record actual diff paths, tested commit SHA, commands, output, access review, visual screenshot (UI only), and rollback procedure. Then request reviewer approval; don't self-mark Done.

## Story-specific acceptance criteria (must all be checked)
Given staff obtains deed through permitted channel, when stored, then purpose/retention and chain-of-custody enforced. Given unauthorized sharing or premium resale, then reject. No public or seller upload prerequisite.

## Domain risk / blockers
Official-source permissions, match quality and staffed operation are unapproved; repository uninspected. Maharashtra IGR eSearch/Index-II transaction terms, e-ASR commercial reuse, digitally signed record rights, Google Maps platform terms, source license and privacy approvals are EXTERNAL and not presumed granted.

**External prerequisites:** Maharashtra IGR eSearch/Index-II transaction terms, e-ASR commercial reuse, digitally signed record rights, Google Maps platform terms, source license and privacy approvals are EXTERNAL and not presumed granted.  
**Rollback plan:** Revert story code and schema migration; keep audit trail and downgrade consumer claim to NotAssessed.
