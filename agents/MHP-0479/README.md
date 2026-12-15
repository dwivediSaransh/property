# MHP-0479: Design premium data gate and subscription tier

**Epic** EP-79 | **Sprint** S38 | **Status** Not Started | **Owner** Web/UI Agent | **Timebox** <=50 minutes | **Gate** UX-G02

## Why this story exists
Deliverable: **premium gate**. The design must be production-quality and predictable, not decorative.

## Ready-to-start checklist (stop if any item is missing)
1. Hard predecessor stories **MHP-0478** are Done with accepted evidence; if not, mark BLOCKED, do not create mock backend to pretend integration.
2. Review [MHP-0339](../../stories/MHP-0339.md) for existing behavior. Treat V5.1 backend/GraphQL contracts as authoritative; do not make up fields.
3. Brand tokens are approved at UX-G01 before using as final; until then prototype only.
4. Open `CONTEXT.md`, `CONTRACTS.md`, `IMPLEMENTATION.md`, `TESTS.md` in **that order**. They are short so a small-context agent does not need the entire backlog.
5. Verify actual repository structure and adapt **planned** path only after a reviewer approves. Do not create shadow component duplicates.

## Input assets
- `design/components/Component_Inventory.csv; design/screens/Screen_Inventory.csv; design/tokens/tokens.json`
- Responsive wireframes: `../../design/wireframes/desktop/*.svg`, `../../design/wireframes/mobile/*.svg`
- Existing feature compatibility: `MHP-0339`

## Proposed output
`apps/web/src/features/billing/MarketPaywall.tsx` (planned; repository not inspected). UI code+focused tests only; no DB schema or API contract changes without separate story.

## Acceptance outcomes
- **Positive:** Free teaser explains coverage and purchase details before CTA.
- **Negative:** No paywall implies guarantee of missing/unavailable official data.
- **Accessibility:** keyboard, screen reader, semantic controls; primary targets >=44x44; no color-only states.
- **Responsive:** 1440/1024/768/390/320; no clipped CTAs or body horizontal scroll.

## PR evidence / acceptance
Provide: story ID, exact changed files, linked PR, screenshot diffs, unit test names/results, accessibility checks, honest unknowns, rollback plan, and review sign-off. Leave `Status=Not Started` until actual implementation begins.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
