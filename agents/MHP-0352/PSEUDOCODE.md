# MHP-0352 — implementable pseudocode bridge

**Story:** Plan limited Pune/PCMC eligible-locality pilot  
**Domain:** DEVOPS  
**Observable required result:** PilotConfig {coveredGeoIds,period,classes,minimumN,sourceRights}  
**Input contract:** PilotConfig {coveredGeoIds,period,classes,minimumN,sourceRights}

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
- **Positive:** Pilot registration classes and geography allowlist with no-data and manual QA protocol.
- **Negative:**  Given malformed, sparse or ineligible input, then unknown village never claims zero sales or triggers unfair billing. | AC3 Given an unauthorized actor, then only release owner can activate pilot allowlist. | AC4 Synthetic deterministic tests prove outputs and edge cases with evidence; source and rights states are preserved.
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `docs/release/PREMIUM_PILOT_PROTOCOL.md` (verify path in repo)
