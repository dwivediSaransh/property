# MHP-0362 — implementable pseudocode bridge

**Story:** Implement Places New autocomplete adapter  
**Domain:** UI_DESIGN  
**Observable required result:** Output: Locality query resolves candidate with session token and typed geo backend; state/provenance contract {"state": "AVAILABLE | PARTIAL | SUPPRESSED | UNAVAILABLE | FORBIDDEN", "metricValue": "nullable decimal", "sampleSize": "nullable int", "matchedEntityConfidence": "decimal or null", "asOf": "ISO date or null", "rightsVersion": "nullable string", "sourceRefs": ["approved source IDs only"], "disclaimer": "Not certified title/guaranteed price"}  
**Input contract:** Input: debounced location suggestions with session tokens and field masks; {"actorId": "SYNTHETIC-USER", "geoId": "SYNTHETIC-PUNE", "propertyClass": "RESALE_FLAT", "configuration": "2BHK", "areaBasis": "CARPET_SQFT", "period": "LAST_12_COMPLETE_MONTHS", "sourceMode": "SYNTHETIC"}

> Pseudocode is a reviewed **implementation plan**, not compilable or tested code. Verify repository signatures, migrations and real API names before adapting. All contract names are proposed until reconciled.

```text
// Next.js/React Native token-driven component or screen.
function renderFeature(viewModel):
    useSemanticTokens(primary="evergreen",canvas="warm-ivory",text="deep-ink",panel="soft-sage")
    showPageLandmarksOrMobileNavigationAndOneClearPrimaryAction()
    renderControlledFieldsWithLabelHelpRequiredValidationError()
    renderLoadingEmptyOfflineForbiddenUnavailableAndSuccessStates()
    ensureFocusVisibleKeyboardFlow44pxTargetsAndResponsiveMapListAlternative()
    onSubmit: validateThenCallTypedDomainService(viewModel) // do not fake data
// Verify design against supplied screen SVG and placement matrix, not guessed aesthetics.
```

## Translate to the actual stack
- **ASP.NET Core / Hot Chocolate:** resolver delegates to application service; `[Authorize]`/policy plus record-level access; `CancellationToken`; typed error/result; EF Core transaction for stateful mutations.
- **SQL Server / EF Core:** tenant/property identifier filters, parameterized predicates, explicit area units, unique constraints, data provenance, audited changes and migration rollback.
- **Next.js / React Native:** typed operation, controlled input and normalization, semantics and accessible errors, loading/empty/unavailable states, same result semantics on both clients.
- **Official records:** no unapproved scraping; no automated legal-certification claims; record source scope, as-of date and match confidence; seller uploads optional.

## Required story-specific assertions
- **Positive:** debounced location suggestions with session tokens and field masks.
- **Negative:**  Given rejected or incomplete evidence, then Autocomplete cannot become private ownership records cache. | AC3 Given unauthorized, unconsented or expired rights, then return FORBIDDEN or DATA_UNAVAILABLE with no raw personal/paid data. | AC4 V5-T0362-P/N/A/R prove positive, negative, authorization and rollback behavior; independent reviewer records
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `apps/web/src/features/market/ImplementPlacesNewAutocompleteAdapter.tsx` (verify path in repo)
- `tests/MarketIntelligence/MHP_0362Tests.cs` (verify path in repo)
