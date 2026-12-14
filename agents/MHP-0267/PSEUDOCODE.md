# MHP-0267 — implementable pseudocode bridge

**Story:** Create commercial, flat, land, warehouse adaptive steps  
**Domain:** UI_DESIGN  
**Observable required result:** Fields[]  
**Input contract:** StepConfig(propertyType,subtype)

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
- **Positive:** Show plot FSI/NA, flat OC/CC/RERA, warehouse zoning and access fields by class. Implement only the declared file/contract plus its closest tests..
- **Negative:** : Hidden optional fields are not silently submitted. AC3: Seller edits limited to listing they own or have mandate for. AC4: typed contract `StepConfig(propertyType,subtype)->Fields[]` is checked against agreed GraphQL/REST/model and synthetic fixtures. AC5: MHP-0267-POS..MHP-0267-E2E cover nominal, invalid, authorization, retry/rollback, and integ
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `apps/web/src/features/seller/PropertyTypeSteps.tsx` (verify path in repo)
