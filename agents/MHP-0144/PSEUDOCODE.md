# MHP-0144 — implementable pseudocode bridge

**Story:** Add entitlement policy check  
**Domain:** PAYMENT  
**Observable required result:** Limits are enforced server-side and fail closed when policy invalid  
**Input contract:** Existing bounded input for Add entitlement policy check (inspect repo and approved contract).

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
- **Positive:** Limits are enforced server-side and fail closed when policy invalid.
- **Negative:**  Given invalid or contradictory input, when the operation is attempted, then reject bypass by client-supplied plan | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `services/api/Modules/Billing/EnforceEntitlement.cs` (verify path in repo)
