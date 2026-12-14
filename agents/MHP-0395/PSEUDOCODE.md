# MHP-0395 — implementable pseudocode bridge

**Story:** Implement dual-consent introduction workflow  
**Domain:** LEADS  
**Observable required result:** Output: Contact is shared only after both consent and access policy checks; state/provenance contract {"state": "AVAILABLE | PARTIAL | SUPPRESSED | UNAVAILABLE | FORBIDDEN", "metricValue": "nullable decimal", "sampleSize": "nullable int", "matchedEntityConfidence": "decimal or null", "asOf": "ISO date or null", "rightsVersion": "nullable string", "sourceRefs": ["approved source IDs only"], "disclaimer": "Not certified title/guaranteed price"}  
**Input contract:** Input: buyer inquiry + seller acceptance reveals chat/contact via secure channel; {"actorId": "SYNTHETIC-USER", "geoId": "SYNTHETIC-PUNE", "propertyClass": "RESALE_FLAT", "configuration": "2BHK", "areaBasis": "CARPET_SQFT", "period": "LAST_12_COMPLETE_MONTHS", "sourceMode": "SYNTHETIC"}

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
- **Positive:** buyer inquiry + seller acceptance reveals chat/contact via secure channel.
- **Negative:**  Given rejected or incomplete evidence, then Cancel or expire prevents future contact visibility. | AC3 Given unauthorized, unconsented or expired rights, then return FORBIDDEN or DATA_UNAVAILABLE with no raw personal/paid data. | AC4 V5-T0395-P/N/A/R prove positive, negative, authorization and rollback behavior; independent reviewer records eviden
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `src/api/Features/SellerIntent/ImplementDualConsentIntroductionWorkflow.cs` (verify path in repo)
- `tests/MarketIntelligence/MHP_0395Tests.cs` (verify path in repo)
