# MHP-0339 — implementable pseudocode bridge

**Story:** Build property versus market comparison card  
**Domain:** UI_DESIGN  
**Observable required result:** PropertyMarketCard {listingId,subjectInfo,reportState,sourceMeta}  
**Input contract:** PropertyMarketCard {listingId,subjectInfo,reportState,sourceMeta}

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
- **Positive:** Compare seller asking rate and matched sales with explanation and buyer contact continuation.
- **Negative:**  Given malformed, sparse or ineligible input, then insufficient sales shows precise coverage reason instead of fake median. | AC3 Given an unauthorized actor, then restricted stats not embedded in HTML before paywall. | AC4 Synthetic deterministic tests prove outputs and edge cases with evidence; source and rights states are preserved.
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `src/web/features/premium/PropertyMarketCard.tsx` (verify path in repo)
