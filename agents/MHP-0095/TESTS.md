# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0095

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Review UI compares declared location/area/role against official RoR facts gathered by trained researchers; unresolved name/area mismatches remain flagged.

**Latest acceptance:** Given record matched to parcel, when reviewed, then show source, date, basis and differences. Given unknown or contradictory record, then no positive title status. Seller is never prompted to provide 7/12.

**Latest hard dependencies:** MHP-0094

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Test contract — MHP-0095

- `T-MHP-0095-POS` — authorized valid scenario: Screen displays seller claim versus source-backed field and discrepancy.
- `T-MHP-0095-NEG` — invalid/edge scenario: Reject auto-marking a match as conclusive ownership.
- `T-MHP-0095-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
Compare owner names, shares, survey scope and mutation chronology; present mismatches without making a binary title-clear assertion.

- `REG-MHP-0095-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0095-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0095-POS` — happy: check `Build RoR evidence comparison screen` and record observed status + evidence.
- `T-MHP-0095-NEG` — invalid data: check `Build RoR evidence comparison screen` and record observed status + evidence.
- `T-MHP-0095-AUTH` — cross-user RBAC: check `Build RoR evidence comparison screen` and record observed status + evidence.
- `REG-MHP-0095-EDGE` — replay/idempotency: check `Build RoR evidence comparison screen` and record observed status + evidence.
- `REG-MHP-0095-MOBILE` — integrated parity/latency: check `Build RoR evidence comparison screen` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
