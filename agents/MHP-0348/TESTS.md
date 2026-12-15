# MHP-0348 — Implement cancellation, dispute, privacy and report access audit

- **Epic:** EP-60 — Premium entitlement, billing and consumer trust
- **Sprint:** S20 | **Release:** R1-Premium | **Priority:** P1
- **Status:** Not Started; **time budget:** 50 minutes (25 implementation + 25 tests/review)
- **Hard predecessors:** MHP-0346, MHP-0336, MHP-0305
- **Target path (proposed, not inspected in live repository):** `src/web/features/premium/PremiumAccount.tsx`
- **Data rights / external blocker:** GST/privacy/terms approval
- **Source of truth:** `backlog/stories.csv` and `contracts/README.md`

## Required tests (not yet executed)

**PMI-042-POS — successful contract**
Given synthetic authorized input with a valid coverage status, when this story's feature runs, then user sees status and self-service cancellation path.

**PMI-042-NEG — invalid/sparse input**
Given contradictory, low-volume or malformed data, when the feature runs, then terminated plan cannot be mislabeled active.

**PMI-042-AUTH — permission/PII boundary**
Given an unauthorized actor or cross-account access, when the feature runs, then nonowner cannot retrieve receipt or paid report.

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
