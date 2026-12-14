# MHP-0548 — implementable pseudocode bridge

**Story:** Wire SELLREVIEW mobile + web screen to typed API and backend  
**Domain:** MOBILE  
**Observable required result:** No fake empty values; GraphQL response and typed UI state per screen contract  
**Input contract:** See contracts/screens/SCREEN.json and UI_API_Field_Bindings.csv

> Pseudocode is a reviewed **implementation plan**, not compilable or tested code. Verify repository signatures, migrations and real API names before adapting. All contract names are proposed until reconciled.

```text
// PSEUDOCODE — UI/API vertical slice (contracts PROPOSED, inspect repo first)
// SELLREVIEW-C01 Listing preview: listing.preview / listing.preview
// SELLREVIEW-C02 Consents: listing.consents / listing.consents
// SELLREVIEW-C03 Edit step: wizard.editStep / wizard.editStep
// SELLREVIEW-C04 Submit: listing.submit / listing.submit
const operation = "submitListingForReview"; // mutation
const variables = validateAndNormalize('listingId,version,acknowledgements', formState);
if (!variables.ok) { showFieldErrors(variables.errors); return; }
const outcome = await typedApiRequest(operation, variables.value, currentSession);
if (outcome.kind === 'FORBIDDEN' || outcome.kind === 'ENTITLEMENT_REQUIRED') showAccessState(outcome);
else if (outcome.kind === 'UNAVAILABLE' || outcome.kind === 'SUPPRESSED') showCoverageAndSource(outcome);
else if (outcome.kind === 'NETWORK_ERROR') showRetryWithoutDuplicateMutation(outcome);
else renderFromTypedResponse(outcome.data); // submitListingForReview
// Server resolver ListingMutation.SubmitForReview calls ListingService, authorizes and validates.
// Verify web and React Native screens both use same input/output contract.
```

## Translate to the actual stack
- **ASP.NET Core / Hot Chocolate:** resolver delegates to application service; `[Authorize]`/policy plus record-level access; `CancellationToken`; typed error/result; EF Core transaction for stateful mutations.
- **SQL Server / EF Core:** tenant/property identifier filters, parameterized predicates, explicit area units, unique constraints, data provenance, audited changes and migration rollback.
- **Next.js / React Native:** typed operation, controlled input and normalization, semantics and accessible errors, loading/empty/unavailable states, same result semantics on both clients.
- **Official records:** no unapproved scraping; no automated legal-certification claims; record source scope, as-of date and match confidence; seller uploads optional.

## Required story-specific assertions
- **Positive:** Bind all 7 elements in SELLREVIEW wireframe on desktop and mobile to API submitListingForReview (ListingMutation.SubmitForReview), including auth, error, pagination, accessibility and provenance states. UI CTA submitListingForReview..
- **Negative:** Reject malformed/contradictory input, data gaps and unsupported states without side effects.
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `apps/mobile/src/features/...` (verify path in repo)
- `apps/web/src/features/...` (verify path in repo)
- `services/api/Features/...` (verify path in repo)
- `tests/integration/...` (verify path in repo)
