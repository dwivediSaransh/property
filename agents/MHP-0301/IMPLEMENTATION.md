# Implementation instructions — MHP-0301

## 0. Stop/go snapshot (max 5 minutes)
Story: **Enforce launch feature-flag and market data kill switches**. Entry gate `G10`; hard prerequisites `MHP-0185;MHP-0155;MHP-0187`. Do not begin implementation until each predecessor is marked Done **with evidence**, gate is Approved and legal/source permissions are recorded. Inspect current branch, `git rev-parse HEAD`, real target path and nearest test project. No repository was inspected while creating this plan.

## 1. Single-file code contract (target max 25-30 minutes)
- **Planned location:** `services/api/Infrastructure/Flags/FeatureGate.cs`. Adjacent unit test file should follow the actual repository naming convention; do not invent a project namespace.
- **Input:** `IsEnabled(feature,region,environment)`.
- **Output:** `Decision`.
- **Required effect:** Each market metric, owner contact and document view can be disabled independently by region. Implement only the declared file/contract plus its closest tests.
- **Specific procedure:** Read versioned flags with short TTL; fail closed for sensitive features.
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
AC1: Each market metric, owner contact and document view can be disabled independently by region. AC2: Unlicensed feed or outage cannot bypass disabled flag due to cache. AC3: Only deploy operator may change flag with audit log. AC4: typed contract `IsEnabled(feature,region,environment)->Decision` is checked against agreed GraphQL/REST/model and synthetic fixtures. AC5: MHP-0301-POS..MHP-0301-E2E cover nominal, invalid, authorization, retry/rollback, and integrated path; evidence recorded before Done. AC6: source rights/privacy/accuracy limits display Unavailable or Pending, never fabricated certainty.

## 3. Fixture/test cases (max 20 minutes)
- `MHP-0301-POS` — happy: check `Enforce launch feature-flag and market data kill switches` and record observed status + evidence.
- `MHP-0301-NEG` — invalid data: check `Enforce launch feature-flag and market data kill switches` and record observed status + evidence.
- `MHP-0301-AUTH` — cross-user RBAC: check `Enforce launch feature-flag and market data kill switches` and record observed status + evidence.
- `MHP-0301-REPLAY` — replay/idempotency: check `Enforce launch feature-flag and market data kill switches` and record observed status + evidence.
- `MHP-0301-E2E` — integrated parity/latency: check `Enforce launch feature-flag and market data kill switches` and record observed status + evidence.

For each: synthetic arrange values, action, expected return/status, DB side effects and evidence link. Run exactly the repository's test commands; report Not Run if unavailable. Include an expired licence or source-unavailable case for market/RoR/court modules. Include equivalent UI state parity when screens consume a GraphQL contract.

## 4. Review and rollback (5 minutes)
- Review role: Backend Engineer; owner/legal approval cannot be automated.
- **Rollback:** If regression, revert services/api/Infrastructure/Flags/FeatureGate.cs or disable scoped feature flag; preserve safe data, do not delete evidence..
- Hand off changed paths (NOT planned paths), tested SHA, command stdout, explicit failed tests, screenshot for UX, unresolved blocker IDs, reviewer decision, and next story.
- Status stays Not Started or Blocked if no implementation evidence.

## 5. Scope limits / blocked branch
Do not connect unapproved IGR/RERA/Mahabhumi/eCourts bulk APIs; do not scrape or bypass controls. Do not promise clean title or absence of litigation. If no source coverage, show Unavailable rather than zero. If a 55-minute box is exceeded, checkpoint and split follow-up issue.
