# Implementation instructions — MHP-0050

## 0. Stop/go snapshot (max 5 minutes)
Story: **Render schema-driven listing form**. Entry gate `G04`; hard prerequisites `MHP-0049`. Do not begin implementation until each predecessor is marked Done **with evidence**, gate is Approved and legal/source permissions are recorded. Inspect current branch, `git rev-parse HEAD`, real target path and nearest test project. No repository was inspected while creating this plan.

## 1. Single-file code contract (target max 25-30 minutes)
- **Planned location:** `apps/web/src/features/listing/DynamicListingForm.tsx`. Adjacent unit test file should follow the actual repository naming convention; do not invent a project namespace.
- **Input:** `Existing bounded input for Render schema-driven listing form (inspect repo and approved contract).`.
- **Output:** `Web renderer switches fields by category and form version`.
- **Required effect:** Web renderer switches fields by category and form version
- **Specific procedure:** Web renderer switches fields by category and form version.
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
AC1 Given a correctly authorized actor and valid prerequisites, when render schema-driven listing form is executed, then web renderer switches fields by category and form version | AC2 Given invalid or contradictory input, when the operation is attempted, then reject submission of hidden or obsolete field values | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in apps/web/src/features/listing/DynamicListingForm.tsx is covered by a focused passing positive, negative and access-control/review test with attached evidence; AC5 (marketplace regression): Validate conditional form fields on the server as well as UI; reject stale schema versions and preserve drafts. AC6-V3: Integration contract must be exercised against typed consumer or fake external source; assert unavailable and access-denied states on web/native as applicable. AC7-V3: no unapproved government feed or unsupported verified/title/litigation claim; record actual proof before Done.

## 3. Fixture/test cases (max 20 minutes)
- `T-MHP-0050-POS` — happy: check `Render schema-driven listing form` and record observed status + evidence.
- `T-MHP-0050-NEG` — invalid data: check `Render schema-driven listing form` and record observed status + evidence.
- `T-MHP-0050-AUTH` — cross-user RBAC: check `Render schema-driven listing form` and record observed status + evidence.
- `REG-MHP-0050-EDGE` — replay/idempotency: check `Render schema-driven listing form` and record observed status + evidence.
- `REG-MHP-0050-MOBILE` — integrated parity/latency: check `Render schema-driven listing form` and record observed status + evidence.

For each: synthetic arrange values, action, expected return/status, DB side effects and evidence link. Run exactly the repository's test commands; report Not Run if unavailable. Include an expired licence or source-unavailable case for market/RoR/court modules. Include equivalent UI state parity when screens consume a GraphQL contract.

## 4. Review and rollback (5 minutes)
- Review role: Frontend Engineer; owner/legal approval cannot be automated.
- **Rollback:** Revert planned change at apps/web/src/features/listing/DynamicListingForm.tsx; preserve evidence..
- Hand off changed paths (NOT planned paths), tested SHA, command stdout, explicit failed tests, screenshot for UX, unresolved blocker IDs, reviewer decision, and next story.
- Status stays Not Started or Blocked if no implementation evidence.

## 5. Scope limits / blocked branch
Do not connect unapproved IGR/RERA/Mahabhumi/eCourts bulk APIs; do not scrape or bypass controls. Do not promise clean title or absence of litigation. If no source coverage, show Unavailable rather than zero. If a 55-minute box is exceeded, checkpoint and split follow-up issue.
