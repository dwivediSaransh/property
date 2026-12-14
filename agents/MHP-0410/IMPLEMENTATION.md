# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0410

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Authorized purchased/official deed handling: access rights, purpose, encryption, redaction, TTL and audit. Seller uploads not part of required workflow.

**Latest acceptance:** Given staff obtains deed through permitted channel, when stored, then purpose/retention and chain-of-custody enforced. Given unauthorized sharing or premium resale, then reject. No public or seller upload prerequisite.

**Latest hard dependencies:** MHP-0409;MHP-0315

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# MHP-0410 implementation recipe

## Planned first edit (DO NOT assume path exists)
`src/api/Features/DataRights/DefinePurchasedDeedHandlingAndSellerUploadConsent.cs`; tests `tests/MarketIntelligence/MHP_0410Tests.cs`.

## Implementation microtask MHT-0819 (30 min)
1. Inspect repository tree, current feature module, interfaces, migrations and tests; choose an existing matching folder. Do not create an unrelated architecture.
2. Verify all hard predecessors: **MHP-0409; MHP-0409; MHP-0315**. Obtain one accepted DTO schema and synthetic fixture.
3. Implement only this slice: **owner-uploaded docs private encrypted and purpose-scoped retention**. Respect feature flag `MARKET_SOCIETY_V5_ENABLED`.
4. Use explicit permission checks and typed states `AVAILABLE/PARTIAL/SUPPRESSED/UNAVAILABLE/FORBIDDEN`; keep source and rights-version metadata.
5. Refuse data import if rights are missing. Never extract names or coordinates of owners from government portals for unsolicited marketing.

## Pseudocode
```text
handler(input, actor):
    validate input enum, area unit, hierarchy and location reference
    assert authorized for request scope, otherwise FORBIDDEN
    assert source rights active for requested data use, otherwise UNAVAILABLE
    lookup canonical IDs without assuming matching name or nearby pin is exact
    execute one bounded operation: owner-uploaded docs private encrypted and purpose-scoped retention
    if unsupported or confidence too low: return PARTIAL or UNAVAILABLE
    enforce sample minimum, privacy suppression and premium server-side entitlement
    attach asOf, sourceVersion, rightsVersion and confidence labels
    return typed response, never inferred 'verified title' or 'no litigation'
```

## Test/review microtask MHT-0820 (30 min)
Add tests/MarketIntelligence/MHP_0410Tests.cs. Run tests by targeted project command using actual repo tooling. Record PASS/FAIL logs and reviewer name.

## Rollback
Turn off V5 feature flag, revert only changed modules; for schema changes, write safe forward migration rather than destructive down migration.
