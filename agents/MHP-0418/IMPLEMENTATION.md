# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0418

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Buyers submit wanted localities; willing sellers register with self-declared role and explicit consent. No title documents requested.

**Latest acceptance:** Given seller has no attachments, when opting in, then interest active with declared/unconfirmed role. Given consent withdrawn, alerts stop. Offline drafts never send until confirmed.

**Latest hard dependencies:** MHP-0417;MHP-0395;MHP-0439

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# MHP-0418 implementation recipe

## Planned first edit (DO NOT assume path exists)
`apps/mobile/src/features/market/BuildNativeWantedRequestAndPrivateSellerOnboarding.tsx`; tests `tests/MarketIntelligence/MHP_0418Tests.cs`.

## Implementation microtask MHT-0835 (30 min)
1. Inspect repository tree, current feature module, interfaces, migrations and tests; choose an existing matching folder. Do not create an unrelated architecture.
2. Verify all hard predecessors: **MHP-0417; MHP-0417; MHP-0395**. Obtain one accepted DTO schema and synthetic fixture.
3. Implement only this slice: **seller opt-in and buyer buyer-wanted wizard state sync**. Respect feature flag `MARKET_SOCIETY_V5_ENABLED`.
4. Use explicit permission checks and typed states `AVAILABLE/PARTIAL/SUPPRESSED/UNAVAILABLE/FORBIDDEN`; keep source and rights-version metadata.
5. Refuse data import if rights are missing. Never extract names or coordinates of owners from government portals for unsolicited marketing.

## Pseudocode
```text
handler(input, actor):
    validate input enum, area unit, hierarchy and location reference
    assert authorized for request scope, otherwise FORBIDDEN
    assert source rights active for requested data use, otherwise UNAVAILABLE
    lookup canonical IDs without assuming matching name or nearby pin is exact
    execute one bounded operation: seller opt-in and buyer buyer-wanted wizard state sync
    if unsupported or confidence too low: return PARTIAL or UNAVAILABLE
    enforce sample minimum, privacy suppression and premium server-side entitlement
    attach asOf, sourceVersion, rightsVersion and confidence labels
    return typed response, never inferred 'verified title' or 'no litigation'
```

## Test/review microtask MHT-0836 (30 min)
Add tests/MarketIntelligence/MHP_0418Tests.cs. Run tests by targeted project command using actual repo tooling. Record PASS/FAIL logs and reviewer name.

## Rollback
Turn off V5 feature flag, revert only changed modules; for schema changes, write safe forward migration rather than destructive down migration.
