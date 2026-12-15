# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0410

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Authorized purchased/official deed handling: access rights, purpose, encryption, redaction, TTL and audit. Seller uploads not part of required workflow.

**Latest acceptance:** Given staff obtains deed through permitted channel, when stored, then purpose/retention and chain-of-custody enforced. Given unauthorized sharing or premium resale, then reject. No public or seller upload prerequisite.

**Latest hard dependencies:** MHP-0409;MHP-0315

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# MHP-0410 tests and definition of done

| ID | Scenario | Expected |
|---|---|---|
| V5-T0410-P | Approved synthetic record with valid actor, entity and rights | Documents used only with consent lawful basis and allowed expiry |
| V5-T0410-N | Sparse, ambiguous, invalid or wrong-class input | Public app cannot expose deed party contact details |
| V5-T0410-A | Unauthorized actor, inactive entitlement or expired consent | No sensitive values, returns FORBIDDEN/UNAVAILABLE |
| V5-T0410-R | Rights revoke, identity correction or deleted opt-in then reload | stale cache cleared and result suppressed |

## Required evidence file
`evidence/MHP-0410/verification.md` should record commit SHA, test command/output, changed paths, CI link, screenshot/fixture, reviewer and remaining gaps. File is created only during actual implementation.

## Definition of ready
All 3 hard predecessors Done; repository and test commands confirmed; source usage rights reviewed; no guessed parcel geometry.

## Definition of done
Implementation and four tests passing, mobile/web contract relevant checks, reviewer approves, rollback identified. Do not falsely mark tests run.
