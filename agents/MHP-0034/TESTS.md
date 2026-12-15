# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0034

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Seller role mutation accepts role, contact consent and authority declaration; server stores status Unverified pending independent staff check.

**Latest acceptance:** Given no documents, when role mutation is valid, then seller profile saves. Given conflicting or false role fields, when submitted, then reject or mark review. Given another account identifier, when mutation is attempted, then authorization denies.

**Latest hard dependencies:** MHP-0032;MHP-0033;MHP-0427

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Test contract — MHP-0034

- `T-MHP-0034-POS` — authorized valid scenario: Owner can save draft and submit capacity-specific profile.
- `T-MHP-0034-NEG` — invalid/edge scenario: Reject changing another seller profile.
- `T-MHP-0034-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
Never auto-approve owner/POA identity or authority on signup; expiry/revocation blocks contact and publishing until reviewed.

- `REG-MHP-0034-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0034-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0034-POS` — happy: check `Implement seller profile mutation` and record observed status + evidence.
- `T-MHP-0034-NEG` — invalid data: check `Implement seller profile mutation` and record observed status + evidence.
- `T-MHP-0034-AUTH` — cross-user RBAC: check `Implement seller profile mutation` and record observed status + evidence.
- `REG-MHP-0034-EDGE` — replay/idempotency: check `Implement seller profile mutation` and record observed status + evidence.
- `REG-MHP-0034-MOBILE` — integrated parity/latency: check `Implement seller profile mutation` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
