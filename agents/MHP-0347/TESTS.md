# MHP-0347 — Design compliant Android/iOS digital purchase pathways

- **Epic:** EP-60 — Premium entitlement, billing and consumer trust
- **Sprint:** S20 | **Release:** R1-Premium | **Priority:** P1
- **Status:** Not Started; **time budget:** 50 minutes (25 implementation + 25 tests/review)
- **Hard predecessors:** MHP-0346, MHP-0341
- **Target path (proposed, not inspected in live repository):** `docs/premium/MOBILE_STORE_BILLING_DECISION.md`
- **Data rights / external blocker:** Apple/Google policy and app review
- **Source of truth:** `backlog/stories.csv` and `contracts/README.md`

## Required tests (not yet executed)

**PMI-041-POS — successful contract**
Given synthetic authorized input with a valid coverage status, when this story's feature runs, then legitimate store receipt grants same server entitlement.

**PMI-041-NEG — invalid/sparse input**
Given contradictory, low-volume or malformed data, when the feature runs, then client-declared purchase success without store verification denied.

**PMI-041-AUTH — permission/PII boundary**
Given an unauthorized actor or cross-account access, when the feature runs, then mobile never routes to disallowed off-store checkout CTA.

## Follow-on regression matrix
- Distinguish sold consideration / ASR / asking price in every DTO and screen.
- Test distinct geography and land/house/flat types; no mixed carpet/land areas.
- Missing month, incomplete SRO, zero vs unavailable, late-arriving correction.
- Retry/idempotency and entitlement fail closed; no cached bypass after revocation.

## Test commands (adapt to actual repository)
```text
# Backend: dotnet test <solution-or-target-test-project> --filter FullyQualifiedName~Market
# Web: npm run test -- <matching-feature-path>
# Native: npm test -- <matching-feature-path>
# These are suggestions; do not report PASS without running real repo commands.
```

## Evidence template to fill after execution
- Actual files changed:
- Commit SHA / PR URL:
- Test command / runtime:
- Observed PASS / FAIL, exact test count:
- Reviewed by / date:
- Source rights / legal approval (if applicable):
- Known gaps / unresolved blockers:
- Rollback and verification:
