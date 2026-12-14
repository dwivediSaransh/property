# MHP-0250 — implementable pseudocode bridge

**Story:** Add search read-after-publish fallback and lag status  
**Domain:** LISTING  
**Observable required result:** ResultsWithIndexedAt  
**Input contract:** Search(query,listingVersion)

> Pseudocode is a reviewed **implementation plan**, not compilable or tested code. Verify repository signatures, migrations and real API names before adapting. All contract names are proposed until reconciled.

```text
function saveOrPublishListing(actor, input, action):
    authorizeOwnerOrMandatedAgent(actor, input.listingId)
    validatePropertyTypeFieldsAndLocation(input)
    validateAskingPriceAndUnits(input)
    // Property-document uploads are OPTIONAL; never a publication prerequisite.
    if action == "SAVE_DRAFT": return upsertVersionedDraft(input)
    moderation = checkListingContentFraudAndContactConsent(input)
    if moderation.blocked: return BLOCKED(moderation.reasonCodes)
    saveListing(status="PENDING_REVIEW", trustState="NOT_INDEPENDENTLY_ASSESSED")
    onApprovedPublication: enqueueSearchIndexUpdateWithOutboxAndRetry()
    return publicationStateWithReasons()
// Negative: unsupported land use, another seller editing listing, false VERIFIED claim.
```

## Translate to the actual stack
- **ASP.NET Core / Hot Chocolate:** resolver delegates to application service; `[Authorize]`/policy plus record-level access; `CancellationToken`; typed error/result; EF Core transaction for stateful mutations.
- **SQL Server / EF Core:** tenant/property identifier filters, parameterized predicates, explicit area units, unique constraints, data provenance, audited changes and migration rollback.
- **Next.js / React Native:** typed operation, controlled input and normalization, semantics and accessible errors, loading/empty/unavailable states, same result semantics on both clients.
- **Official records:** no unapproved scraping; no automated legal-certification claims; record source scope, as-of date and match confidence; seller uploads optional.

## Required story-specific assertions
- **Positive:** Show explicit indexing delay and eventual consistency without duplicate result cards. Implement only the declared file/contract plus its closest tests..
- **Negative:** : Unindexed draft and duplicate IDs never appear in public results. AC3: Guests only see PublishedAndApproved listings. AC4: typed contract `Search(query,listingVersion)->ResultsWithIndexedAt` is checked against agreed GraphQL/REST/model and synthetic fixtures. AC5: MHP-0250-POS..MHP-0250-E2E cover nominal, invalid, authorization, retry/rollback, a
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `services/api/Application/Search/SearchFreshnessService.cs` (verify path in repo)
