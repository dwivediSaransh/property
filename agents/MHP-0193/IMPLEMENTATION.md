# Implementation instructions — MHP-0193

## 0. Stop/go snapshot (max 5 minutes)
Story: **Define deed acquisition modes**. Entry gate `G04`; hard prerequisites `MHP-0192`. Do not begin implementation until each predecessor is marked Done **with evidence**, gate is Approved and legal/source permissions are recorded. Inspect current branch, `git rev-parse HEAD`, real target path and nearest test project. No repository was inspected while creating this plan.

## 1. Single-file code contract (target max 25-30 minutes)
- **Planned location:** `services/market/AcquisitionMode.cs`. Adjacent unit test file should follow the actual repository naming convention; do not invent a project namespace.
- **Input:** `Existing bounded input for Define deed acquisition modes (inspect repo and approved contract).`.
- **Output:** `Support ManualReviewer, LicensedProvider, PublicAggregate and NotAvailable modes`.
- **Required effect:** Support ManualReviewer, LicensedProvider, PublicAggregate and NotAvailable modes
- **Specific procedure:** Support ManualReviewer, LicensedProvider, PublicAggregate and NotAvailable modes.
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
AC1: Support ManualReviewer, LicensedProvider, PublicAggregate and NotAvailable modes. AC2: Do not treat official search-page UI as unrestricted API; no captcha bypass. AC3: unauthorized actor cannot access protected data or mutate a different tenant property. AC4: source/permission/coverage metadata is included when dependent on external data. AC5: focused positive, negative, authorization and offline/empty regressions reviewed.

## 3. Fixture/test cases (max 20 minutes)
- `MHP-0193-POS` — happy: check `Define deed acquisition modes` and record observed status + evidence.
- `MHP-0193-NEG` — invalid data: check `Define deed acquisition modes` and record observed status + evidence.
- `MHP-0193-AUTH` — cross-user RBAC: check `Define deed acquisition modes` and record observed status + evidence.
- `MHP-0193-EMPTY` — replay/idempotency: check `Define deed acquisition modes` and record observed status + evidence.
- `MHP-0193-PARITY` — integrated parity/latency: check `Define deed acquisition modes` and record observed status + evidence.

For each: synthetic arrange values, action, expected return/status, DB side effects and evidence link. Run exactly the repository's test commands; report Not Run if unavailable. Include an expired licence or source-unavailable case for market/RoR/court modules. Include equivalent UI state parity when screens consume a GraphQL contract.

## 4. Review and rollback (5 minutes)
- Review role: Backend Engineer / Domain SME; owner/legal approval cannot be automated.
- **Rollback:** Revert planned change at services/market/AcquisitionMode.cs; preserve evidence..
- Hand off changed paths (NOT planned paths), tested SHA, command stdout, explicit failed tests, screenshot for UX, unresolved blocker IDs, reviewer decision, and next story.
- Status stays Not Started or Blocked if no implementation evidence.

## 5. Scope limits / blocked branch
Do not connect unapproved IGR/RERA/Mahabhumi/eCourts bulk APIs; do not scrape or bypass controls. Do not promise clean title or absence of litigation. If no source coverage, show Unavailable rather than zero. If a 55-minute box is exceeded, checkpoint and split follow-up issue.
