# MHP-0401 — implementable pseudocode bridge

**Story:** Add map privacy-aware tile entitlement API  
**Domain:** PAYMENT  
**Observable required result:** Output: Unauthorized account cannot fetch paid cells or GIS raw points; state/provenance contract {"state": "AVAILABLE | PARTIAL | SUPPRESSED | UNAVAILABLE | FORBIDDEN", "metricValue": "nullable decimal", "sampleSize": "nullable int", "matchedEntityConfidence": "decimal or null", "asOf": "ISO date or null", "rightsVersion": "nullable string", "sourceRefs": ["approved source IDs only"], "disclaimer": "Not certified title/guaranteed price"}  
**Input contract:** Input: premium cell snapshots with asOf, rights and access checks; {"actorId": "SYNTHETIC-USER", "geoId": "SYNTHETIC-PUNE", "propertyClass": "RESALE_FLAT", "configuration": "2BHK", "areaBasis": "CARPET_SQFT", "period": "LAST_12_COMPLETE_MONTHS", "sourceMode": "SYNTHETIC"}

> Pseudocode is a reviewed **implementation plan**, not compilable or tested code. Verify repository signatures, migrations and real API names before adapting. All contract names are proposed until reconciled.

```text
// Webhook and entitlements must be server-authoritative.
function handleProviderEvent(rawBody, signature, provider):
    verifyProviderSignatureOverRawBody(rawBody, signature)  // reject forged/expired
    event = parseAndValidateProviderEvent(rawBody)
    assertUnique(provider, event.eventId) // idempotent replay -> unchanged
    order = loadOrderWithLock(event.orderId)
    assertAllowedTransition(order.status, event.status)
    transaction:
        recordPaymentEvent(event, minimalPii=true)
        if event.captured: grantEntitlementOnce(order.accountId, order.productId)
        if event.refunded: revokeOrRecalculateEntitlement(order)
    return successWithoutLeakingPaymentDetails()
// Negative: spoofed signature, duplicated event, wrong account, out-of-order refund.
```

## Translate to the actual stack
- **ASP.NET Core / Hot Chocolate:** resolver delegates to application service; `[Authorize]`/policy plus record-level access; `CancellationToken`; typed error/result; EF Core transaction for stateful mutations.
- **SQL Server / EF Core:** tenant/property identifier filters, parameterized predicates, explicit area units, unique constraints, data provenance, audited changes and migration rollback.
- **Next.js / React Native:** typed operation, controlled input and normalization, semantics and accessible errors, loading/empty/unavailable states, same result semantics on both clients.
- **Official records:** no unapproved scraping; no automated legal-certification claims; record source scope, as-of date and match confidence; seller uploads optional.

## Required story-specific assertions
- **Positive:** premium cell snapshots with asOf, rights and access checks.
- **Negative:**  Given rejected or incomplete evidence, then Google public dataset cannot contain gated sensitive aggregates. | AC3 Given unauthorized, unconsented or expired rights, then return FORBIDDEN or DATA_UNAVAILABLE with no raw personal/paid data. | AC4 V5-T0401-P/N/A/R prove positive, negative, authorization and rollback behavior; independent reviewer re
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `src/api/Features/MarketIntelligence/AddMapPrivacyAwareTileEntitlementApi.cs` (verify path in repo)
- `tests/MarketIntelligence/MHP_0401Tests.cs` (verify path in repo)
