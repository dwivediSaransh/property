# MHP-0507 — implementable pseudocode bridge

**Story:** Build offline screen explorer and consistent screen-to-screen previews  
**Domain:** MOBILE  
**Observable required result:** Screen/component spec, implemented UI and evidence artifacts  
**Input contract:** Token JSON, screen inventory, existing UI primitives

> Pseudocode is a reviewed **implementation plan**, not compilable or tested code. Verify repository signatures, migrations and real API names before adapting. All contract names are proposed until reconciled.

```text
// React Native implementation through typed service layer.
function useFeatureViewModel(routeParams, session):
    state = validateRouteAndInput(routeParams)
    if not state.valid: return INVALID_FIELD_STATE
    query = typedQueryOrMutation(state, auth=session, abortOnUnmount=true)
    return mapApiResultToUI(query, states=["LOADING","EMPTY","READY","OFFLINE",
                                        "FORBIDDEN","UNAVAILABLE","ERROR"])
renderScreen():
    useApprovedEvergreenIvoryInkSageTokens()
    preserveKeyboardSafeAreaAccessibilityAndBackNavigation()
    wireEventToTypedOperationOnlyOnceWithIdempotencyForMutations()
// Test Android/iOS, 390px width, keyboard, permission denial and offline reconnect.
```

## Translate to the actual stack
- **ASP.NET Core / Hot Chocolate:** resolver delegates to application service; `[Authorize]`/policy plus record-level access; `CancellationToken`; typed error/result; EF Core transaction for stateful mutations.
- **SQL Server / EF Core:** tenant/property identifier filters, parameterized predicates, explicit area units, unique constraints, data provenance, audited changes and migration rollback.
- **Next.js / React Native:** typed operation, controlled input and normalization, semantics and accessible errors, loading/empty/unavailable states, same result semantics on both clients.
- **Official records:** no unapproved scraping; no automated legal-certification claims; record source scope, as-of date and match confidence; seller uploads optional.

## Required story-specific assertions
- **Positive:** One bounded work item for GALLERY; implement from V5.3 approved palette and editable screen sources, no guessed backend contracts..
- **Negative:** : desktop 1440 and mobile 390 states; AC3: no unsafe verified/title language; AC4: test IDs T-MHP-0507-01 token/layout; T-MHP-0507-02 mobile+desktop; T-MHP-0507-03 keyboard; T-MHP-0507-04 negative/empty data; AC5: no production claim without evidence.
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `design/tokens/*` (verify path in repo)
- `design/screens/*` (verify path in repo)
- `design/wireframes/*` (verify path in repo)
- `design/screen-specs/*` (verify path in repo)
