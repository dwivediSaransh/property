# MHP-0185 — Draft go/no-go evidence bundle

**Type:** RESEARCH | **Epic:** EP-36 — Pune and PCMC controlled pilot operations | **Sprint:** S11 | **Priority:** P1  
**Current evidence-backed status:** Not Started | **Estimate (planning only):** 50 minutes  
**Prerequisites:** MHP-0184, MHP-0210, MHP-0222, MHP-0232, MHP-0240 | **Gate:** G09

## One-sentence assignment
Bundle cites passed gates, tests, privacy review and operations staffing

## In scope
- Deliver only the behavior for **Draft go/no-go evidence bundle** and the quoted acceptance criteria below.
- Target the *planned* paths: `docs/pilot/PILOT_GO_NO_GO.md`. Confirm paths/names in repository before editing.
- Input: `Existing bounded input for Draft go/no-go evidence bundle (inspect repo and approved contract).`.
- Output: `Bundle cites passed gates, tests, privacy review and operations staffing`.
- Write or update the smallest focused automated tests; include privacy/authorization edge where applicable.

## Out of scope
- Rebuilding unrelated modules, changing approved brand colors, claiming government title certainty, assuming access to official bulk APIs, inserting mock observations in production, introducing mandatory seller-document uploads.

## Small-context read order (four documents)
1. This `AGENT_OPS.md` (scope, prerequisites, steps).
2. `PSEUDOCODE.md` (logic; explicitly **not** pretested implementation).
3. `TEST_PLAN.md` (fixtures and observable results).
4. `HANDOFF.json` (machine-readable evidence and owner contract). Read existing `CONTEXT.md`, `CONTRACTS.md`, `README.md` only as needed, plus `../../stories/MHP-0185.md`.

## STOP before coding
1. Confirm `git status --short`, `git branch --show-current`, `git rev-parse HEAD`. Never overwrite uncommitted changes.
2. Resolve hard predecessors `MHP-0184, MHP-0210, MHP-0222, MHP-0232, MHP-0240`: each must have a reviewed **Done** record, real test evidence and accepted output. A CSV that says Not Started is NOT approval.
3. Check gate `G09`; if pending, hold protected work. You may prepare local synthetic tests or documentation without invoking unapproved external systems.
4. Compare planned target paths against actual repository. Paths are still proposed and must be verified.
5. If real GraphQL schema differs from docs, record an ADR/contract discrepancy and stop incompatible edits.
6. Check account-level access and avoid treating demo fixtures as production data.

## Implementation plan — one scope only
1. **Inspect:** locate existing module/component and nearest tests. Record resolved path, actual method/operation name, schema and current behavior.
2. **Contract:** write the smallest input/output type and errors for `Draft go/no-go evidence bundle`; preserve backward compatibility.
3. **Logic:** apply the specific algorithm in `PSEUDOCODE.md`; replace placeholder names with repository classes and real domain constraints.
4. **Persistence/transport:** if mutation, enforce authorization, idempotency, transaction boundaries and audit; if read, enforce filtering, pagination, data coverage and role-safe projection.
5. **UI parity:** if any UI affected, bind actual input values to typed operation; show loading, empty, invalid, denied, network error, source-unavailable and success; respect V5.3 tokens and screen layout.
6. **Tests:** execute the scenario matrix in `TEST_PLAN.md`, negative first when changing authorization/data.
7. **Evidence:** record actual diff paths, tested commit SHA, commands, output, access review, visual screenshot (UI only), and rollback procedure. Then request reviewer approval; don't self-mark Done.

## Story-specific acceptance criteria (must all be checked)
AC1 Given a correctly authorized actor and valid prerequisites, when draft go/no-go evidence bundle is executed, then bundle cites passed gates, tests, privacy review and operations staffing | AC2 Given invalid or contradictory input, when the operation is attempted, then reject Go if G10 approval or critical signoff missing | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in docs/pilot/PILOT_GO_NO_GO.md is covered by a focused passing positive, negative and access-control/review test with attached evidence; V2: Market stats and web/native UAT source/right gaps documented and accepted by human. AC6-V3: Integration contract must be exercised against typed consumer or fake external source; assert unavailable and access-denied states on web/native as applicable. AC7-V3: no unapproved government feed or unsupported verified/title/litigation claim; record actual proof before Done.

## Domain risk / blockers
Pilot seller consent, legal reviewer staff and training must be verified externally; V3 executable cross-layer and retry regression not yet run

**External prerequisites:** None documented; verify for this story.  
**Rollback plan:** Revert planned change at docs/pilot/PILOT_GO_NO_GO.md; preserve evidence.
