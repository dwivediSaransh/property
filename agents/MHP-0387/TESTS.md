# MHP-0387 tests and definition of done

| ID | Scenario | Expected |
|---|---|---|
| V5-T0387-P | Approved synthetic record with valid actor, entity and rights | Each ASR value has official zone/year/source and cannot masquerade as market sale rate |
| V5-T0387-N | Sparse, ambiguous, invalid or wrong-class input | Missing zone mapping returns NOT_MATCHED |
| V5-T0387-A | Unauthorized actor, inactive entitlement or expired consent | No sensitive values, returns FORBIDDEN/UNAVAILABLE |
| V5-T0387-R | Rights revoke, identity correction or deleted opt-in then reload | stale cache cleared and result suppressed |

## Required evidence file
`evidence/MHP-0387/verification.md` should record commit SHA, test command/output, changed paths, CI link, screenshot/fixture, reviewer and remaining gaps. File is created only during actual implementation.

## Definition of ready
All 3 hard predecessors Done; repository and test commands confirmed; source usage rights reviewed; no guessed parcel geometry.

## Definition of done
Implementation and four tests passing, mobile/web contract relevant checks, reviewer approves, rollback identified. Do not falsely mark tests run.
