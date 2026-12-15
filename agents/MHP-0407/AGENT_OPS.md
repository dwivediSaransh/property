# MHP-0407 — Create land parcel and survey number search detail page

**Type:** GEO | **Epic:** EP-70 — Price Explorer web UX for buyers and resident sellers | **Sprint:** S30 | **Priority:** P0  
**Current evidence-backed status:** Not Started | **Estimate (planning only):** 60 minutes  
**Prerequisites:** MHP-0406, MHP-0390 | **Gate:** Rights approved for live records; synthetic work allowed

## One-sentence assignment
parcel reference, land use, status, map pin plus zone confidence

## In scope
- Deliver only the behavior for **Create land parcel and survey number search detail page** and the quoted acceptance criteria below.
- Target the *planned* paths: `apps/web/src/features/market/CreateLandParcelAndSurveyNumberSearchDetailPage.tsx; tests/MarketIntelligence/MHP_0407Tests.cs`. Confirm paths/names in repository before editing.
- Input: `Input: parcel reference, land use, status, map pin plus zone confidence; {"actorId": "SYNTHETIC-USER", "geoId": "SYNTHETIC-PUNE", "propertyClass": "RESALE_FLAT", "configuration": "2BHK", "areaBasis": "CARPET_SQFT", "period": "LAST_12_COMPLETE_MONTHS", "sourceMode": "SYNTHETIC"}`.
- Output: `Output: User can query Gat/CTS with district/village scoping and view price evidence; state/provenance contract {"state": "AVAILABLE | PARTIAL | SUPPRESSED | UNAVAILABLE | FORBIDDEN", "metricValue": "nullable decimal", "sampleSize": "nullable int", "matchedEntityConfidence": "decimal or null", "asOf": "ISO date or null", "rightsVersion": "nullable string", "sourceRefs": ["approved source IDs only"], "disclaimer": "Not certified title/guaranteed price"}`.
- Write or update the smallest focused automated tests; include privacy/authorization edge where applicable.

## Out of scope
- Rebuilding unrelated modules, changing approved brand colors, claiming government title certainty, assuming access to official bulk APIs, inserting mock observations in production, introducing mandatory seller-document uploads.

## Small-context read order (four documents)
1. This `AGENT_OPS.md` (scope, prerequisites, steps).
2. `PSEUDOCODE.md` (logic; explicitly **not** pretested implementation).
3. `TEST_PLAN.md` (fixtures and observable results).
4. `HANDOFF.json` (machine-readable evidence and owner contract). Read existing `CONTEXT.md`, `CONTRACTS.md`, `README.md` only as needed, plus `../../stories/MHP-0407.md`.

## STOP before coding
1. Confirm `git status --short`, `git branch --show-current`, `git rev-parse HEAD`. Never overwrite uncommitted changes.
2. Resolve hard predecessors `MHP-0406, MHP-0390`: each must have a reviewed **Done** record, real test evidence and accepted output. A CSV that says Not Started is NOT approval.
3. Check gate `Rights approved for live records; synthetic work allowed`; if pending, hold protected work. You may prepare local synthetic tests or documentation without invoking unapproved external systems.
4. Compare planned target paths against actual repository. Paths are still proposed and must be verified.
5. If real GraphQL schema differs from docs, record an ADR/contract discrepancy and stop incompatible edits.
6. Check source use, permission expiry, rate limits, provenance, location confidence and relevant human approvals.

## Implementation plan — one scope only
1. **Inspect:** locate existing module/component and nearest tests. Record resolved path, actual method/operation name, schema and current behavior.
2. **Contract:** write the smallest input/output type and errors for `Create land parcel and survey number search detail page`; preserve backward compatibility.
3. **Logic:** apply the specific algorithm in `PSEUDOCODE.md`; replace placeholder names with repository classes and real domain constraints.
4. **Persistence/transport:** if mutation, enforce authorization, idempotency, transaction boundaries and audit; if read, enforce filtering, pagination, data coverage and role-safe projection.
5. **UI parity:** if any UI affected, bind actual input values to typed operation; show loading, empty, invalid, denied, network error, source-unavailable and success; respect V5.3 tokens and screen layout.
6. **Tests:** execute the scenario matrix in `TEST_PLAN.md`, negative first when changing authorization/data.
7. **Evidence:** record actual diff paths, tested commit SHA, commands, output, access review, visual screenshot (UI only), and rollback procedure. Then request reviewer approval; don't self-mark Done.

## Story-specific acceptance criteria (must all be checked)
AC1 Given approved synthetic fixtures and completed predecessors, when create land parcel and survey number search detail page, then User can query Gat/CTS with district/village scoping and view price evidence. | AC2 Given rejected or incomplete evidence, then Exact legal parcel boundary not fabricated from Google map. | AC3 Given unauthorized, unconsented or expired rights, then return FORBIDDEN or DATA_UNAVAILABLE with no raw personal/paid data. | AC4 V5-T0407-P/N/A/R prove positive, negative, authorization and rollback behavior; independent reviewer records evidence.

## Domain risk / blockers
Maharashtra IGR eSearch/Index-II transaction terms, e-ASR commercial reuse, digitally signed record rights, Google Maps platform terms, source license and privacy approvals are EXTERNAL and not presumed granted.

**External prerequisites:** Maharashtra IGR eSearch/Index-II transaction terms, e-ASR commercial reuse, digitally signed record rights, Google Maps platform terms, source license and privacy approvals are EXTERNAL and not presumed granted.  
**Rollback plan:** Disable affected capability and revert targeted code; if migrated apply safe forward migration
