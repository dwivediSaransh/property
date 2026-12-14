# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0086

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Evidence asset source is staff-sourced official portal, approved licensed provider or on-site inspection, with access purpose, retrieval date, evidence hash and privacy retention.

**Latest acceptance:** Given staff with approved source purpose, when evidence is captured, then provenance, source URL, restrictions and hash are recorded. Given unknown rights, publication/export is blocked. Given public user, raw private evidence is denied.

**Latest hard dependencies:** MHP-0010;MHP-0020;MHP-0030;MHP-0175;MHP-0428

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Coding agent execution package — MHP-0086

**Load only this file, `CONTEXT.md`, `TESTS.md` and the referenced story.** Avoid loading the entire 306-story backlog into a small context model.

## Assignment
**Title:** Define evidence asset metadata
**Epic:** EP-17 | **Wave:** 21 | **Sprint:** S04 | **Status:** Not Started
**Owner:** Backend Engineer | **Budget:** 50 minutes total (25 min implementation, 25 min test/review)

**Hard predecessors:** `MHP-0010`, `MHP-0020`, `MHP-0030`, `MHP-0175`
**Entry gate:** G04 (human approval required if applicable)
**External decision:** Sensitive data handling and retention approval require privacy/legal review

## Stop/go checks — before editing
1. Fetch current branch and HEAD SHA. Confirm target path and repo architecture; remote and local code may differ.
2. Check every predecessor's Done evidence in `backlog/stories.csv`; if not satisfied, STOP and report Blocked.
3. Check `governance/stage_gates.csv` for approved entry gate. Pending gate means STOP.
4. Check access rights/legal privacy constraints relevant to this artifact. Do not invent official APIs.

## Exact work instruction
**Target path:** `services/api/Modules/Evidence/EvidenceAsset.cs` (planned only)
**Success:** Asset stores owner, case, doc type, checksum, version and provenance.
**Failure case:** Reject document without owner and purpose.

1. Find the existing module/DI conventions; locate the actual entity and GraphQL mutation/query contracts.
2. Declare a single typed command, value object or policy in `services/api/Modules/Evidence/EvidenceAsset.cs` with immutable input where practical.
3. Guard actor authorization and cross-owner isolation before reading or changing records.
4. Validate inputs; implement outcome: Asset stores owner, case, doc type, checksum, version and provenance. Fail closed: Reject document without owner and purpose.
5. Persist atomically where needed; emit a correlation-aware audit event; add positive, negative and unauthorized tests.

## What to return
- Summary of change, list of files actually modified, branch/commit SHA.
- Test IDs T-MHP-0086-POS, T-MHP-0086-NEG, T-MHP-0086-AUTH with command and observed results.
- AC checklist (pass/fail with evidence), unresolved gaps, rollback note.
- If blocked, do not bypass dependencies or gate; record the blocker in CSV and stop.

**Story spec:** [`stories/MHP-0086.md`](../../stories/MHP-0086.md).

## V3 launch-readiness contract addendum
- **Target:** `services/api/Modules/Evidence/EvidenceAsset.cs` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Define evidence asset metadata (inspect repo and approved contract).`.
- **Output:** `Asset stores owner, case, doc type, checksum, version and provenance`.
- **Risk:** Sensitive data handling and retention approval require privacy/legal review
- **Strong acceptance:** AC1 Given a correctly authorized actor and valid prerequisites, when define evidence asset metadata is executed, then asset stores owner, case, doc type, checksum, version and provenance | AC2 Given invalid or contradictory input, when the operation is attempted, then reject document without owner and purpose | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in services/api/Modules/Evidence/EvidenceAsset.cs is covered by a focused passing positive, negative and access-control/review test with attached evidence
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
