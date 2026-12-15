# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0285

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Seller enters category, location, area, price, role declaration and consent; photos optional; resumes after app restart.

**Latest acceptance:** Given no deed/7-12 or camera permission, when saving, then wizard succeeds. Given no staff review, then no verification marker. Given invalid login, then drafts stay inaccessible.

**Latest hard dependencies:** MHP-0284;MHP-0439

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# MHP-0285: Create mobile seller listing wizard and photo upload

**One atomic scope:** Owner/agent/developer have adaptive steps and can resume after app restart. Implement only the declared file/contract plus its closest tests.

| Attribute | Value |
|---|---|
| Epic / Sprint / Wave | EP-50 / S10 / 58 |
| Priority / Owner | P0 / Mobile Engineer |
| Gate | G12 (not approved) |
| Hard dependencies | MHP-0284 |
| Status | **Not Started** |
| Planned source file | `apps/mobile/src/features/sell/SellPropertyWizard.tsx` |
| Time box | 55 min maximum; implement 30, tests and evidence 25 |

## Goal and exact contract
**Input:** `DraftStep(role,type,answers,media)`.  
**Output:** `DraftProgress`.  
**Expected behavior:** Owner/agent/developer have adaptive steps and can resume after app restart. Implement only the declared file/contract plus its closest tests.

## Algorithm in scoped change
Serialize local encrypted draft metadata; retry presigned upload; no raw docs in telemetry.

## Hard stop conditions
- A predecessor lacks Done evidence, or G12 lacks human approval.
- Planned path conflicts with actual codebase; first report difference and request scoped update.
- Missing rights for official data or missing role/tenant authorization.
- Cannot demonstrate negative and access-denied tests.

## Execution microsteps
1. Read [CONTEXT.md](CONTEXT.md), [IMPLEMENTATION.md](IMPLEMENTATION.md), [TESTS.md](TESTS.md), and [the parent story](../../stories/MHP-0285.md).
2. Verify codebase version and all hard predecessors; inspect nearby file and test conventions.
3. Implement only the `apps/mobile/src/features/sell/SellPropertyWizard.tsx` contract with typed errors and the specified fallback.
4. Execute the positive, negative, permission and retry tests against synthetic fixtures.
5. Report actual changed files, tested commit SHA, test logs, failing checks, review and rollback.

**Do not self-approve the stage gate or mark Done without actual evidence.**


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
