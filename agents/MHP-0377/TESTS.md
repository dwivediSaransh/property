# MHP-0377 tests and definition of done

| ID | Scenario | Expected |
|---|---|---|
| V5-T0377-P | Approved synthetic record with valid actor, entity and rights | Whole building sale or undivided share withheld from flat price median unless allocated credibly |
| V5-T0377-N | Sparse, ambiguous, invalid or wrong-class input | Artificially dividing deed price by number of apartments forbidden |
| V5-T0377-A | Unauthorized actor, inactive entitlement or expired consent | No sensitive values, returns FORBIDDEN/UNAVAILABLE |
| V5-T0377-R | Rights revoke, identity correction or deleted opt-in then reload | stale cache cleared and result suppressed |

## Required evidence file
`evidence/MHP-0377/verification.md` should record commit SHA, test command/output, changed paths, CI link, screenshot/fixture, reviewer and remaining gaps. File is created only during actual implementation.

## Definition of ready
All 3 hard predecessors Done; repository and test commands confirmed; source usage rights reviewed; no guessed parcel geometry.

## Definition of done
Implementation and four tests passing, mobile/web contract relevant checks, reviewer approves, rollback identified. Do not falsely mark tests run.
