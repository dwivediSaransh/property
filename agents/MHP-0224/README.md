# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0224

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Separate record located, parcel match, physical visit, authority, court search scope, professional opinion; NotAssessed/InProgress/Matched/Discrepancy/Inconclusive/Unavailable.

**Latest acceptance:** Given only a physical visit, then title=NotAssessed. Given only RoR, then title is not auto-clear. Given limited case search, then no-litigation false positive prohibited. Staff evidence and reviewer must be recorded.

**Latest hard dependencies:** MHP-0223;MHP-0437

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Agent instructions — MHP-0224: Model evidence-checked component statuses

**Read first:** `../../AGENTS.md`, `../../stories/MHP-0224.md`, `CONTEXT.md`, `TESTS.md`.
**Timebox:** 50 minutes. **Epic:** EP-41. **Gate:** G07.
**Required Done predecessors:** MHP-0223.

## Before coding
1. Inspect actual local/remote branch, latest SHA and existing path; repository is not connected here.
2. Validate every predecessor has Done evidence and the gate is human-approved. Otherwise return BLOCKED; do not write code.
3. Confirm lawful third-party data use and test only synthetic records.

## Implement exactly one scoped change in `services/verification/VerificationComponents.cs`
- **Input/contract:** `VerificationComponents`.
- **Success:** Separate seller identity, authority, parcel, RoR, deeds, RERA, court and reviewer checks.
- **Failure:** Conflicting evidence blocks affirmative summary; no single legal-clean flag.
- Backend: ensure tenancy auth/validated inputs/source lineage; UI: generated API types, labels, accessibility and fail-safe states.
- Keep change diff focused, review with existing style, never copy copyrighted competitor UI/assets.

## Return evidence
- Changed files (actual, not planned), branch/commit SHA and test commands/results.
- AC1–AC5 marked pass/fail with links, performance/privacy notes, unresolved blockers and rollback steps.
- **Never mark Done because this task document exists.**

## V3 launch-readiness contract addendum
- **Target:** `services/verification/VerificationComponents.cs` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Model evidence-checked component statuses (inspect repo and approved contract).`.
- **Output:** `Separate seller identity, authority, parcel, RoR, deeds, RERA, court and reviewer checks`.
- **Risk:** No live code or verified rights; requires branch/path reconciliation, gate approval and tested implementation
- **Strong acceptance:** AC1: Separate seller identity, authority, parcel, RoR, deeds, RERA, court and reviewer checks. AC2: Conflicting evidence blocks affirmative summary; no single legal-clean flag. AC3: unauthorized actor cannot access protected data or mutate a different tenant property. AC4: source/permission/coverage metadata is included when dependent on external data. AC5: focused positive, negative, authorization and offline/empty regressions reviewed.
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
