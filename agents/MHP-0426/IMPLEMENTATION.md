# MHP-0426 implementation recipe

## Planned first edit (DO NOT assume path exists)
`tests/E2E/MarketIntelligence/WriteLaunchCertificateRollbackAndPostReleaseMonitoringTests.cs`; tests `tests/MarketIntelligence/MHP_0426Tests.cs`.

## Implementation microtask MHT-0851 (30 min)
1. Inspect repository tree, current feature module, interfaces, migrations and tests; choose an existing matching folder. Do not create an unrelated architecture.
2. Verify all hard predecessors: **MHP-0425; MHP-0425; MHP-0354; MHP-0306**. Obtain one accepted DTO schema and synthetic fixture.
3. Implement only this slice: **signoff responsibilities incident backout data deletion and complaint flows**. Respect feature flag `MARKET_SOCIETY_V5_ENABLED`.
4. Use explicit permission checks and typed states `AVAILABLE/PARTIAL/SUPPRESSED/UNAVAILABLE/FORBIDDEN`; keep source and rights-version metadata.
5. Refuse data import if rights are missing. Never extract names or coordinates of owners from government portals for unsolicited marketing.

## Pseudocode
```text
handler(input, actor):
    validate input enum, area unit, hierarchy and location reference
    assert authorized for request scope, otherwise FORBIDDEN
    assert source rights active for requested data use, otherwise UNAVAILABLE
    lookup canonical IDs without assuming matching name or nearby pin is exact
    execute one bounded operation: signoff responsibilities incident backout data deletion and complaint flows
    if unsupported or confidence too low: return PARTIAL or UNAVAILABLE
    enforce sample minimum, privacy suppression and premium server-side entitlement
    attach asOf, sourceVersion, rightsVersion and confidence labels
    return typed response, never inferred 'verified title' or 'no litigation'
```

## Test/review microtask MHT-0852 (30 min)
Add tests/MarketIntelligence/MHP_0426Tests.cs. Run tests by targeted project command using actual repo tooling. Record PASS/FAIL logs and reviewer name.

## Rollback
Turn off V5 feature flag, revert only changed modules; for schema changes, write safe forward migration rather than destructive down migration.
