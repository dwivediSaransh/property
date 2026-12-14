# MHP-0340 — implementable pseudocode bridge

**Story:** Implement native market explorer screen  
**Domain:** MOBILE  
**Observable required result:** MarketSnapshot  
**Input contract:** useMarketInsights(filters)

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
- **Positive:** React Native accessible filters and price/volume map layers using same GraphQL contracts.
- **Negative:**  Given malformed, sparse or ineligible input, then offline/stale app never presents obsolete figures as live. | AC3 Given an unauthorized actor, then entitlement enforced in resolver and native UI hides restricted fields. | AC4 Synthetic deterministic tests prove outputs and edge cases with evidence; source and rights states are preserved.
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `src/mobile/screens/MarketExplorerScreen.tsx` (verify path in repo)
