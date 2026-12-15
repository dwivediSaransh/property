# MHP-0582 — implementable pseudocode bridge

**Story:** E2E buyer free search/map/detail/inquiry  
**Domain:** LEADS  
**Observable required result:** No fake empty values; GraphQL response and typed UI state per screen contract  
**Input contract:** See contracts/screens/SCREEN.json and UI_API_Field_Bindings.csv

> Pseudocode is a reviewed **implementation plan**, not compilable or tested code. Verify repository signatures, migrations and real API names before adapting. All contract names are proposed until reconciled.

```text
function requestOwnerIntroduction(actor, listingId, message):
    assertActorMayContact(actor)
    listing = loadVisibleListing(listingId)
    require(listing.sellerOptedIn and listing.contactPolicyAllows, "NO_CONSENT")
    requireRateLimit(actor) ; requireNoDuplicateRequest(actor, listingId, message.idempotencyKey)
    savePendingInquiryWithMinimalContactData(actor, listingId, message)
    notifyAuthorizedSellerWithoutDisclosingOwnerPIIToBuyer()
    return INQUIRY_RECEIVED(status="PENDING_OWNER_RESPONSE")
// Never infer that nearby property owners want to sell; suppress identities until consent.
```

## Translate to the actual stack
- **ASP.NET Core / Hot Chocolate:** resolver delegates to application service; `[Authorize]`/policy plus record-level access; `CancellationToken`; typed error/result; EF Core transaction for stateful mutations.
- **SQL Server / EF Core:** tenant/property identifier filters, parameterized predicates, explicit area units, unique constraints, data provenance, audited changes and migration rollback.
- **Next.js / React Native:** typed operation, controlled input and normalization, semantics and accessible errors, loading/empty/unavailable states, same result semantics on both clients.
- **Official records:** no unapproved scraping; no automated legal-certification claims; record source scope, as-of date and match confidence; seller uploads optional.

## Required story-specific assertions
- **Positive:** Search -> detail -> consent -> buyer inquiry persisted and seller receives lead..
- **Negative:** Reject malformed/contradictory input, data gaps and unsupported states without side effects.
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `apps/mobile/src/features/...` (verify path in repo)
- `apps/web/src/features/...` (verify path in repo)
- `services/api/Features/...` (verify path in repo)
- `tests/integration/...` (verify path in repo)
