# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0247

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Publishing may require moderation, essential public fields, seller declaration, opt-in and anti-fraud review but not deed/7-12 uploads. Independent research determines separate badges.

**Latest acceptance:** Given valid moderated listing with no documents, when publication checked, then may publish as Not Independently Assessed. Given false verified claim, then reject or remove claim. Given no seller contact opt-in, then lead routing remains disabled.

**Latest hard dependencies:** MHP-0043;MHP-0062;MHP-0132;MHP-0427;MHP-0429

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# MHP-0247: Create listing publication eligibility projector

**One atomic scope:** Return exact field-level reasons a draft cannot be published. Implement only the declared file/contract plus its closest tests.

| Attribute | Value |
|---|---|
| Epic / Sprint / Wave | EP-44 / S08 / 43 |
| Priority / Owner | P0 / Backend Engineer |
| Gate | G05 (not approved) |
| Hard dependencies | MHP-0043;MHP-0062;MHP-0132 |
| Status | **Not Started** |
| Planned source file | `services/api/Application/Listings/PublicationEligibility.cs` |
| Time box | 55 min maximum; implement 30, tests and evidence 25 |

## Goal and exact contract
**Input:** `Evaluate(draftId,media,authority,moderation)`.  
**Output:** `Reasons[]`.  
**Expected behavior:** Return exact field-level reasons a draft cannot be published. Implement only the declared file/contract plus its closest tests.

## Algorithm in scoped change
Combine property-type required-field rules, photo scan result and policy flags into reason codes.

## Hard stop conditions
- A predecessor lacks Done evidence, or G05 lacks human approval.
- Planned path conflicts with actual codebase; first report difference and request scoped update.
- Missing rights for official data or missing role/tenant authorization.
- Cannot demonstrate negative and access-denied tests.

## Execution microsteps
1. Read [CONTEXT.md](CONTEXT.md), [IMPLEMENTATION.md](IMPLEMENTATION.md), [TESTS.md](TESTS.md), and [the parent story](../../stories/MHP-0247.md).
2. Verify codebase version and all hard predecessors; inspect nearby file and test conventions.
3. Implement only the `services/api/Application/Listings/PublicationEligibility.cs` contract with typed errors and the specified fallback.
4. Execute the positive, negative, permission and retry tests against synthetic fixtures.
5. Report actual changed files, tested commit SHA, test logs, failing checks, review and rollback.

**Do not self-approve the stage gate or mark Done without actual evidence.**


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
