# MHP-0212 — implementable pseudocode bridge

**Story:** Implement three-locality search chips  
**Domain:** UI_DESIGN  
**Observable required result:** Select up to three district/locality/landmark chips with alias disambiguation  
**Input contract:** Existing bounded input for Implement three-locality search chips (inspect repo and approved contract).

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
- **Positive:** Select up to three district/locality/landmark chips with alias disambiguation.
- **Negative:** : Reject fourth selection, wrong district alias and duplicates without losing filters. AC3: unauthorized actor cannot access protected data or mutate a different tenant property. AC4: source/permission/coverage metadata is included when dependent on external data. AC5: focused positive, negative, authorization and offline/empty regressions reviewed
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `apps/web/src/features/search/LocationMultiSelect.tsx` (verify path in repo)
