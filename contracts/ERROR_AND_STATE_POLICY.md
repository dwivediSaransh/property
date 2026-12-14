# UI ↔ API state and error policy

All GraphQL operations use typed inputs. Backend authorization is authoritative; UI hiding is not access control. Clients must use request cancellation, idempotency for mutations, pagination and error normalization. No direct client SQL or portal scraping.

| State / code | Web and React Native behavior | Server responsibility |
|---|---|---|
| Loading | skeleton, one active request, cancel stale search | bounded timeout, correlation ID |
| No results | explicit empty result, expand filters; no fabricated listing | return empty collection with totalCount=0 |
| AUTH_REQUIRED | preserve intended route and present sign-in | 401 equivalent and no data leakage |
| FORBIDDEN | explain lack of role and safe back navigation | record-based checks, audit for staff |
| ENTITLEMENT_REQUIRED | show premium preview and permitted purchase flow | check entitlement at resolver/service boundary |
| DATA_UNAVAILABLE | show no comparable price or missing record | no fallback to asking prices or ASR as transaction values |
| SOURCE_RIGHTS_RESTRICTED | explain unavailability and provenance limits | prevent restricted record delivery and caching |
| INSUFFICIENT_SAMPLES | suppressed price/heat map, visible sample coverage | aggregation suppression and privacy checks |
| VALIDATION_FAILED | field-level errors; accessible summary | validate DTO, allowed enum and range |
| CONFLICT | ask to reload changed draft | optimistic concurrency/version check |
| RATE_LIMITED | show retry guidance, do not loop | rate limit OTP, inquiry, search, map endpoints |
| NETWORK_ERROR / TIMEOUT | retry on explicit action, preserve draft | safe idempotency / circuit breaker |

Seller documents are never mandatory to list. Seller photos are optional. Staff perform official-source and lawful site research. Field observations do not certify title. Research summaries cannot claim 'no litigation' solely because no match was found.

Market APIs return `coverage`, `eligibleSampleCount`, `areaBasis`, `asOf`, `provenance`, `sourceRights` and `suppressionReason` where applicable. Do not derive a transaction median from ASR or asking prices.
