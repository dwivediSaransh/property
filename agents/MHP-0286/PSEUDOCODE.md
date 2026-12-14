# MHP-0286 — implementable pseudocode bridge

**Story:** Build trust and market status UI parity on native  
**Domain:** MOBILE  
**Observable required result:** VisibleStates  
**Input contract:** Render(FiveAnswerSummary,MetricSet)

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
- **Positive:** Same scope, dates and not-available statuses as web. Implement only the declared file/contract plus its closest tests..
- **Negative:** : Offline old verification cannot display current green check. AC3: Public display excludes private document URLs. AC4: typed contract `Render(FiveAnswerSummary,MetricSet)->VisibleStates` is checked against agreed GraphQL/REST/model and synthetic fixtures. AC5: MHP-0286-POS..MHP-0286-E2E cover nominal, invalid, authorization, retry/rollback, and in
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `apps/mobile/src/features/listing/ListingEvidencePanel.tsx` (verify path in repo)
