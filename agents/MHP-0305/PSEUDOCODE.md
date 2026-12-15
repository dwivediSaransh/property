# MHP-0305 — implementable pseudocode bridge

**Story:** Create seller dispute, takedown and buyer support workflows  
**Domain:** DEVOPS  
**Observable required result:** SupportRecord  
**Input contract:** Case(listingId,reason,reporter)

> Pseudocode is a reviewed **implementation plan**, not compilable or tested code. Verify repository signatures, migrations and real API names before adapting. All contract names are proposed until reconciled.

```text
function safelyRelease(change, environment):
    validateApprovedConfigurationNoSecretsInRepo(change)
    runLintBuildUnitContractAndSchemaCompatibilityTests()
    deployBehindFeatureFlagOrStagedEnvironment()
    observeHealthMetricsErrorRatesAndAuditEvents()
    if rollbackThresholdExceeded: disableFeatureFlag(); revertDeploymentSafely()
    recordArtifactShaAndHumanApproval()
// No production rollout, external credentials or approval assumed from planning.
```

## Translate to the actual stack
- **ASP.NET Core / Hot Chocolate:** resolver delegates to application service; `[Authorize]`/policy plus record-level access; `CancellationToken`; typed error/result; EF Core transaction for stateful mutations.
- **SQL Server / EF Core:** tenant/property identifier filters, parameterized predicates, explicit area units, unique constraints, data provenance, audited changes and migration rollback.
- **Next.js / React Native:** typed operation, controlled input and normalization, semantics and accessible errors, loading/empty/unavailable states, same result semantics on both clients.
- **Official records:** no unapproved scraping; no automated legal-certification claims; record source scope, as-of date and match confidence; seller uploads optional.

## Required story-specific assertions
- **Positive:** Report-fraud/takedown, verification correction and owner escalation have ownership and SLA. Implement only the declared file/contract plus its closest tests..
- **Negative:** : Disputed title or fraudulent listing can be hidden immediately. AC3: Support roles least privilege, PII redacted and appeal trace recorded. AC4: typed contract `Case(listingId,reason,reporter)->SupportRecord` is checked against agreed GraphQL/REST/model and synthetic fixtures. AC5: MHP-0305-POS..MHP-0305-E2E cover nominal, invalid, authorization,
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `ops/support/LAUNCH_SUPPORT_SOP.md` (verify path in repo)
