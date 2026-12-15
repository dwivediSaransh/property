# MHP-0417 — implementable pseudocode bridge

**Story:** Render native land parcel map and confidence panel  
**Domain:** MOBILE  
**Observable required result:** Output: Tap parcel pin shows recorded official field evidence and source; state/provenance contract {"state": "AVAILABLE | PARTIAL | SUPPRESSED | UNAVAILABLE | FORBIDDEN", "metricValue": "nullable decimal", "sampleSize": "nullable int", "matchedEntityConfidence": "decimal or null", "asOf": "ISO date or null", "rightsVersion": "nullable string", "sourceRefs": ["approved source IDs only"], "disclaimer": "Not certified title/guaranteed price"}  
**Input contract:** Input: survey Gat CTS and boundary warning plus list fallback; {"actorId": "SYNTHETIC-USER", "geoId": "SYNTHETIC-PUNE", "propertyClass": "RESALE_FLAT", "configuration": "2BHK", "areaBasis": "CARPET_SQFT", "period": "LAST_12_COMPLETE_MONTHS", "sourceMode": "SYNTHETIC"}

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
- **Positive:** survey Gat CTS and boundary warning plus list fallback.
- **Negative:**  Given rejected or incomplete evidence, then Maps SDK platform failure never blocks text report. | AC3 Given unauthorized, unconsented or expired rights, then return FORBIDDEN or DATA_UNAVAILABLE with no raw personal/paid data. | AC4 V5-T0417-P/N/A/R prove positive, negative, authorization and rollback behavior; independent reviewer records evidenc
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `apps/mobile/src/features/market/RenderNativeLandParcelMapAndConfidencePanel.tsx` (verify path in repo)
- `tests/MarketIntelligence/MHP_0417Tests.cs` (verify path in repo)
