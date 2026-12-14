# MHP-0277 — implementable pseudocode bridge

**Story:** Create transaction intake entitlement preflight  
**Domain:** PAYMENT  
**Observable required result:** Decision  
**Input contract:** CanIngest(sourceId,licenceId,purpose,expiry)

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
- **Positive:** Accept only approved and effective source/purpose and geography. Implement only the declared file/contract plus its closest tests..
- **Negative:** : No licence or expired permissions block ingestion without side effects. AC3: Only data steward approves rights; agents cannot self-approve. AC4: typed contract `CanIngest(sourceId,licenceId,purpose,expiry)->Decision` is checked against agreed GraphQL/REST/model and synthetic fixtures. AC5: MHP-0277-POS..MHP-0277-E2E cover nominal, invalid, author
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `services/market/SourceEntitlementGuard.cs` (verify path in repo)
