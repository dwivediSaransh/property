# MHP-0364 tests and definition of done

| ID | Scenario | Expected |
|---|---|---|
| V5-T0364-P | Approved synthetic record with valid actor, entity and rights | Parcel and locality boundaries show source date and uncertainty; tap opens listing |
| V5-T0364-N | Sparse, ambiguous, invalid or wrong-class input | Place boundary cannot be presented as surveyed parcel edge |
| V5-T0364-A | Unauthorized actor, inactive entitlement or expired consent | No sensitive values, returns FORBIDDEN/UNAVAILABLE |
| V5-T0364-R | Rights revoke, identity correction or deleted opt-in then reload | stale cache cleared and result suppressed |

## Required evidence file
`evidence/MHP-0364/verification.md` should record commit SHA, test command/output, changed paths, CI link, screenshot/fixture, reviewer and remaining gaps. File is created only during actual implementation.

## Definition of ready
All 3 hard predecessors Done; repository and test commands confirmed; source usage rights reviewed; no guessed parcel geometry.

## Definition of done
Implementation and four tests passing, mobile/web contract relevant checks, reviewer approves, rollback identified. Do not falsely mark tests run.
