# MHP-0440 — Run no-document verification E2E and release gate regression

**Owner:** QA & Ops | **Sprint:** S10 | **Budget:** 60 minutes | **Status:** Not Started

## Outcome
Exercise seller draft -> moderate -> searchable -> staff source lookup -> optional field visit -> QA -> updated buyer status.

## Hard predecessors
- [ ] MHP-0438 must have PR/test evidence and Done status
- [ ] MHP-0439 must have PR/test evidence and Done status
- [ ] MHP-0228 must have PR/test evidence and Done status
- [ ] MHP-0247 must have PR/test evidence and Done status

## Before editing
1. Check current branch and commit SHA; read repository AGENTS.md, latest architecture and nearest existing tests.
2. Confirm paths in `CONTEXT.md` exist. If not, STOP and write a blocker; DO NOT invent directories or database schemas blindly.
3. Confirm live governmental portal access is allowed for intended use. Use SYNTHETIC fixtures until authorized.
4. Ask no user for legal documents; this is platform-owned research, not user upload verification.

## Definition of Done
- Implementation scoped to declared file(s) with migration and security as needed.
- Acceptance in TESTS.md executed (positive, negative, unauthorized, privacy, source rights).
- QA evidence includes logs, tests and unresolved gaps. No automatic title/no litigation guarantee.
- Code review and change log completed; no fake Finished status.

## Handoff format
`Story ID | branch+SHA | paths modified | tests+results | screenshots | source rights | blocker | rollback | reviewer`.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
