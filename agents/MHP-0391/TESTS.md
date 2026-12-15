# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0391

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Willingness to sell is separate from record ownership; owner/agent voluntarily opts in with contact channel and privacy settings.

**Latest acceptance:** Given self-declared interested seller, opt-in stores interest without document uploads. Given public land record containing holder name, never create unsolicited seller account or lead. Unverified authority label persists.

**Latest hard dependencies:** MHP-0289;MHP-0357;MHP-0427

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# MHP-0391 tests and definition of done

| ID | Scenario | Expected |
|---|---|---|
| V5-T0391-P | Approved synthetic record with valid actor, entity and rights | Owner or authorized agent explicitly opts in before any lead publication |
| V5-T0391-N | Sparse, ambiguous, invalid or wrong-class input | Land registry holder never auto-marked willing-to-sell |
| V5-T0391-A | Unauthorized actor, inactive entitlement or expired consent | No sensitive values, returns FORBIDDEN/UNAVAILABLE |
| V5-T0391-R | Rights revoke, identity correction or deleted opt-in then reload | stale cache cleared and result suppressed |

## Required evidence file
`evidence/MHP-0391/verification.md` should record commit SHA, test command/output, changed paths, CI link, screenshot/fixture, reviewer and remaining gaps. File is created only during actual implementation.

## Definition of ready
All 2 hard predecessors Done; repository and test commands confirmed; source usage rights reviewed; no guessed parcel geometry.

## Definition of done
Implementation and four tests passing, mobile/web contract relevant checks, reviewer approves, rollback identified. Do not falsely mark tests run.
