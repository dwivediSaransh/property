# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0418

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Buyers submit wanted localities; willing sellers register with self-declared role and explicit consent. No title documents requested.

**Latest acceptance:** Given seller has no attachments, when opting in, then interest active with declared/unconfirmed role. Given consent withdrawn, alerts stop. Offline drafts never send until confirmed.

**Latest hard dependencies:** MHP-0417;MHP-0395;MHP-0439

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# MHP-0418 tests and definition of done

| ID | Scenario | Expected |
|---|---|---|
| V5-T0418-P | Approved synthetic record with valid actor, entity and rights | Draft and consent state sync across web/native identity |
| V5-T0418-N | Sparse, ambiguous, invalid or wrong-class input | Offline draft does not auto-publish without explicit consent |
| V5-T0418-A | Unauthorized actor, inactive entitlement or expired consent | No sensitive values, returns FORBIDDEN/UNAVAILABLE |
| V5-T0418-R | Rights revoke, identity correction or deleted opt-in then reload | stale cache cleared and result suppressed |

## Required evidence file
`evidence/MHP-0418/verification.md` should record commit SHA, test command/output, changed paths, CI link, screenshot/fixture, reviewer and remaining gaps. File is created only during actual implementation.

## Definition of ready
All 3 hard predecessors Done; repository and test commands confirmed; source usage rights reviewed; no guessed parcel geometry.

## Definition of done
Implementation and four tests passing, mobile/web contract relevant checks, reviewer approves, rollback identified. Do not falsely mark tests run.
