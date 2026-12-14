# MHP-0381 implementation recipe

## Planned first edit (DO NOT assume path exists)
`src/api/Features/MarketIntelligence/CreateTieredComparablesExactTowerSocietyNearby.cs`; tests `tests/MarketIntelligence/MHP_0381Tests.cs`.

## Implementation microtask MHT-0761 (30 min)
1. Inspect repository tree, current feature module, interfaces, migrations and tests; choose an existing matching folder. Do not create an unrelated architecture.
2. Verify all hard predecessors: **MHP-0380; MHP-0380; MHP-0322**. Obtain one accepted DTO schema and synthetic fixture.
3. Implement only this slice: **exact_tower -> exact_society -> adjacent_society with expansion reason**. Respect feature flag `MARKET_SOCIETY_V5_ENABLED`.
4. Use explicit permission checks and typed states `AVAILABLE/PARTIAL/SUPPRESSED/UNAVAILABLE/FORBIDDEN`; keep source and rights-version metadata.
5. Refuse data import if rights are missing. Never extract names or coordinates of owners from government portals for unsolicited marketing.

## Pseudocode
```text
handler(input, actor):
    validate input enum, area unit, hierarchy and location reference
    assert authorized for request scope, otherwise FORBIDDEN
    assert source rights active for requested data use, otherwise UNAVAILABLE
    lookup canonical IDs without assuming matching name or nearby pin is exact
    execute one bounded operation: exact_tower -> exact_society -> adjacent_society with expansion reason
    if unsupported or confidence too low: return PARTIAL or UNAVAILABLE
    enforce sample minimum, privacy suppression and premium server-side entitlement
    attach asOf, sourceVersion, rightsVersion and confidence labels
    return typed response, never inferred 'verified title' or 'no litigation'
```

## Test/review microtask MHT-0762 (30 min)
Add tests/MarketIntelligence/MHP_0381Tests.cs. Run tests by targeted project command using actual repo tooling. Record PASS/FAIL logs and reviewer name.

## Rollback
Turn off V5 feature flag, revert only changed modules; for schema changes, write safe forward migration rather than destructive down migration.
