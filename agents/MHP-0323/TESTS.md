# MHP-0323 — Add ASR versioned zone and property-class schedule

- **Epic:** EP-56 — Registered-sale comparable and ASR metrics
- **Sprint:** S16 | **Release:** R1-Premium | **Priority:** P0
- **Status:** Not Started; **time budget:** 50 minutes (25 implementation + 25 tests/review)
- **Hard predecessors:** MHP-0308, MHP-0313, MHP-0207
- **Target path (proposed, not inspected in live repository):** `src/api/Features/Market/Asr/AsrScheduleRepository.cs`
- **Data rights / external blocker:** ASR rights and reviewer confirmation
- **Source of truth:** `backlog/stories.csv` and `contracts/README.md`

## Required tests (not yet executed)

**PMI-017-POS — successful contract**
Given synthetic authorized input with a valid coverage status, when this story's feature runs, then current annual ASR can be shown with relevant zone.

**PMI-017-NEG — invalid/sparse input**
Given contradictory, low-volume or malformed data, when the feature runs, then prior-year or ambiguous zone never shown as a current exact rate.

**PMI-017-AUTH — permission/PII boundary**
Given an unauthorized actor or cross-account access, when the feature runs, then raw licensed evidence secured and rights preflight applied.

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
