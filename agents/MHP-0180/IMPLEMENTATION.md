# Implementation instructions — MHP-0180

## 0. Stop/go snapshot (max 5 minutes)
Story: **Create go/no-go test report template**. Entry gate `G02`; hard prerequisites `MHP-0179`. Do not begin implementation until each predecessor is marked Done **with evidence**, gate is Approved and legal/source permissions are recorded. Inspect current branch, `git rev-parse HEAD`, real target path and nearest test project. No repository was inspected while creating this plan.

## 1. Single-file code contract (target max 25-30 minutes)
- **Planned location:** `docs/qa/RELEASE_TEST_REPORT.md`. Adjacent unit test file should follow the actual repository naming convention; do not invent a project namespace.
- **Input:** `Existing bounded input for Create go/no-go test report template (inspect repo and approved contract).`.
- **Output:** `Report records scenario, outcome, evidence, defects and owner`.
- **Required effect:** Report records scenario, outcome, evidence, defects and owner
- **Specific procedure:** Report records scenario, outcome, evidence, defects and owner.
- **Domain invariants:** property/parcel/listing/seller/evidence separate; no cross-account read or state changes; source/data rights verified; unknown remains unknown.

### Pseudocode to adapt to actual source
```text
function Execute(request, actor, context):
    require authorize(actor, request.scope)  // fail with typed FORBIDDEN; no side effects
    require validated(request)                // explicit INVALID_INPUT, never silent coercion
    require dependenciesSatisfied(context)   // gate, source licence or reviewer where needed
    current = loadRelevantState(request)     // typed projection; no private data to guest
    result = applyScopedRule(current, request)
    if result.hasConflict or result.unavailable: return typedSafeFailure(result.code)
    persistAtomicallyIfMutation(result)       // idempotent and audited where relevant
    return sanitizeForRole(result, actor)      // no raw attachments/party PII to guest
```

Replace generic function names with the actual domain types or UI components in the existing project. Do not paste generic pseudocode as functioning implementation.

## 2. Concrete acceptance criteria
AC1 Given a correctly authorized actor and valid prerequisites, when create go/no-go test report template is executed, then report records scenario, outcome, evidence, defects and owner | AC2 Given invalid or contradictory input, when the operation is attempted, then reject release test approval with missing critical tests | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in docs/qa/RELEASE_TEST_REPORT.md is covered by a focused passing positive, negative and access-control/review test with attached evidence; AC5 (marketplace regression): Go/no-go requires screenshots, accessibility, legal claims review, source-rights checklist, geospatial/privacy regression.

## 3. Fixture/test cases (max 20 minutes)
- `T-MHP-0180-POS` — happy: check `Create go/no-go test report template` and record observed status + evidence.
- `T-MHP-0180-NEG` — invalid data: check `Create go/no-go test report template` and record observed status + evidence.
- `T-MHP-0180-AUTH` — cross-user RBAC: check `Create go/no-go test report template` and record observed status + evidence.
- `REG-MHP-0180-EDGE` — replay/idempotency: check `Create go/no-go test report template` and record observed status + evidence.
- `REG-MHP-0180-MOBILE` — integrated parity/latency: check `Create go/no-go test report template` and record observed status + evidence.

For each: synthetic arrange values, action, expected return/status, DB side effects and evidence link. Run exactly the repository's test commands; report Not Run if unavailable. Include an expired licence or source-unavailable case for market/RoR/court modules. Include equivalent UI state parity when screens consume a GraphQL contract.

## 4. Review and rollback (5 minutes)
- Review role: Product or Tech Lead; owner/legal approval cannot be automated.
- **Rollback:** Revert planned change at docs/qa/RELEASE_TEST_REPORT.md; preserve evidence..
- Hand off changed paths (NOT planned paths), tested SHA, command stdout, explicit failed tests, screenshot for UX, unresolved blocker IDs, reviewer decision, and next story.
- Status stays Not Started or Blocked if no implementation evidence.

## 5. Scope limits / blocked branch
Do not connect unapproved IGR/RERA/Mahabhumi/eCourts bulk APIs; do not scrape or bypass controls. Do not promise clean title or absence of litigation. If no source coverage, show Unavailable rather than zero. If a 55-minute box is exceeded, checkpoint and split follow-up issue.
