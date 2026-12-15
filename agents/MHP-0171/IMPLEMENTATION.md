# Implementation instructions — MHP-0171

## 0. Stop/go snapshot (max 5 minutes)
Story: **Define GraphQL query/mutation naming spec**. Entry gate `G02`; hard prerequisites `MHP-0015;MHP-0025;MHP-0030`. Do not begin implementation until each predecessor is marked Done **with evidence**, gate is Approved and legal/source permissions are recorded. Inspect current branch, `git rev-parse HEAD`, real target path and nearest test project. No repository was inspected while creating this plan.

## 1. Single-file code contract (target max 25-30 minutes)
- **Planned location:** `docs/architecture/GRAPHQL_CONVENTIONS.md`. Adjacent unit test file should follow the actual repository naming convention; do not invent a project namespace.
- **Input:** `Existing bounded input for Define GraphQL query/mutation naming spec (inspect repo and approved contract).`.
- **Output:** `Schema conventions define ownership, cursor pagination, errors and deprecations`.
- **Required effect:** Schema conventions define ownership, cursor pagination, errors and deprecations
- **Specific procedure:** Schema conventions define ownership, cursor pagination, errors and deprecations.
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
AC1 Given a correctly authorized actor and valid prerequisites, when define graphql query/mutation naming spec is executed, then schema conventions define ownership, cursor pagination, errors and deprecations | AC2 Given invalid or contradictory input, when the operation is attempted, then reject ambiguous input/output naming | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in docs/architecture/GRAPHQL_CONVENTIONS.md is covered by a focused passing positive, negative and access-control/review test with attached evidence; AC5 (marketplace regression): Define client-shared typed GraphQL contracts for search, verification snapshot, market aggregate and contact workflow.

## 3. Fixture/test cases (max 20 minutes)
- `T-MHP-0171-POS` — happy: check `Define GraphQL query/mutation naming spec` and record observed status + evidence.
- `T-MHP-0171-NEG` — invalid data: check `Define GraphQL query/mutation naming spec` and record observed status + evidence.
- `T-MHP-0171-AUTH` — cross-user RBAC: check `Define GraphQL query/mutation naming spec` and record observed status + evidence.
- `REG-MHP-0171-EDGE` — replay/idempotency: check `Define GraphQL query/mutation naming spec` and record observed status + evidence.
- `REG-MHP-0171-MOBILE` — integrated parity/latency: check `Define GraphQL query/mutation naming spec` and record observed status + evidence.

For each: synthetic arrange values, action, expected return/status, DB side effects and evidence link. Run exactly the repository's test commands; report Not Run if unavailable. Include an expired licence or source-unavailable case for market/RoR/court modules. Include equivalent UI state parity when screens consume a GraphQL contract.

## 4. Review and rollback (5 minutes)
- Review role: Product or Tech Lead; owner/legal approval cannot be automated.
- **Rollback:** Revert planned change at docs/architecture/GRAPHQL_CONVENTIONS.md; preserve evidence..
- Hand off changed paths (NOT planned paths), tested SHA, command stdout, explicit failed tests, screenshot for UX, unresolved blocker IDs, reviewer decision, and next story.
- Status stays Not Started or Blocked if no implementation evidence.

## 5. Scope limits / blocked branch
Do not connect unapproved IGR/RERA/Mahabhumi/eCourts bulk APIs; do not scrape or bypass controls. Do not promise clean title or absence of litigation. If no source coverage, show Unavailable rather than zero. If a 55-minute box is exceeded, checkpoint and split follow-up issue.
