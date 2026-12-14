# MHP-0306: Assemble human-approved GA versus limited pilot launch certificate

**One atomic scope:** Pilot permitted only within approved scope; GA requires all agreed exit criteria and UAT artifacts. Implement only the declared file/contract plus its closest tests.

| Attribute | Value |
|---|---|
| Epic / Sprint / Wave | EP-53 / S13 / 74 |
| Priority / Owner | P0 / Cross-Functional Lead |
| Gate | G10 (not approved) |
| Hard dependencies | MHP-0305;MHP-0252;MHP-0258;MHP-0264;MHP-0270;MHP-0276;MHP-0282;MHP-0288;MHP-0294;MHP-0300;MHP-0210;MHP-0240 |
| Status | **Not Started** |
| Planned source file | `release/GO_NO_GO.md` |
| Time box | 55 min maximum; implement 30, tests and evidence 25 |

## Goal and exact contract
**Input:** `GateEvidence(sourceRights,tests,security,legal,performance)`.  
**Output:** `Decision`.  
**Expected behavior:** Pilot permitted only within approved scope; GA requires all agreed exit criteria and UAT artifacts. Implement only the declared file/contract plus its closest tests.

## Algorithm in scoped change
Generate linkable checklist, trace to 54 epics and 306 stories, require signatures with dates.

## Hard stop conditions
- A predecessor lacks Done evidence, or G10 lacks human approval.
- Planned path conflicts with actual codebase; first report difference and request scoped update.
- Missing rights for official data or missing role/tenant authorization.
- Cannot demonstrate negative and access-denied tests.

## Execution microsteps
1. Read [CONTEXT.md](CONTEXT.md), [IMPLEMENTATION.md](IMPLEMENTATION.md), [TESTS.md](TESTS.md), and [the parent story](../../stories/MHP-0306.md).
2. Verify codebase version and all hard predecessors; inspect nearby file and test conventions.
3. Implement only the `release/GO_NO_GO.md` contract with typed errors and the specified fallback.
4. Execute the positive, negative, permission and retry tests against synthetic fixtures.
5. Report actual changed files, tested commit SHA, test logs, failing checks, review and rollback.

**Do not self-approve the stage gate or mark Done without actual evidence.**


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
