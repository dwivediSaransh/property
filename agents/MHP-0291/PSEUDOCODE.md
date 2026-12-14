# MHP-0291 — implementable pseudocode bridge

**Story:** Implement masked chat and bounded notification delivery  
**Domain:** LEADS  
**Observable required result:** MessageId  
**Input contract:** PostMessage(threadId,actorId,body)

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
- **Positive:** Only buyer and listing's authorized seller exchange sanitized messages. Implement only the declared file/contract plus its closest tests..
- **Negative:** : Withdrawn access and XSS payload cannot leak or persist unsafe content. AC3: Enforce membership on every page and send, redact logs. AC4: typed contract `PostMessage(threadId,actorId,body)->MessageId` is checked against agreed GraphQL/REST/model and synthetic fixtures. AC5: MHP-0291-POS..MHP-0291-E2E cover nominal, invalid, authorization, retry/r
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `services/api/Application/Messaging/SafeConversation.cs` (verify path in repo)
