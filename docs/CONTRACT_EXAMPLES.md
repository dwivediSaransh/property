# Minimum executable contract fixtures (examples, not production schema)

## Public listing search (GraphQL-style pseudocode)
```graphql
query SearchListings($filter: ListingSearchInput!, $first: Int!, $after: String) {
 searchListings(filter: $filter, first: $first, after: $after) {
  totalCount pageInfo { endCursor hasNextPage }
  nodes { id status type priceINR area { value unit } locality { id name } publicVerification { status checkedAt searchScope } }
 }
}
```

## Source-scoped verification summary
```json
{
  "listingId": "synthetic-listing-001",
  "titleReview": {"status": "NEEDS_REVIEW", "checkedAt": null, "scope": "DOCUMENTS_SUBMITTED", "findingCount": 1},
  "litigation": {"status": "NO_MATCH_WITHIN_SEARCHED_SCOPE", "checkedAt": "2026-10-01", "scope": "one selected court and searched party aliases"},
  "salePrice": {"status": "UNAVAILABLE", "reason": "NO_LICENSED_COVERAGE", "valueINRPerSqFt": null},
  "monthlySaleRegistrations": {"status": "UNAVAILABLE", "reason": "NO_COMPLETE_PERIOD", "count": null}
}
```

## GraphQL safe error codes
`INVALID_INPUT`, `UNAUTHENTICATED`, `FORBIDDEN`, `CONFLICT`, `NOT_FOUND`, `SOURCE_UNAVAILABLE`, `INSUFFICIENT_COVERAGE`, `PENDING_REVIEW`, `RATE_LIMITED`.

## Market metric field contract
`metricType`, `instrumentType`, `geoId`, `geoVersion`, `periodStart`, `periodEnd`, `sampleCount`, `coveredSourceCount`, `totalExpectedSources` (nullable), `coverageStatus`, `exclusionPolicyVersion`, `value`, `unit`, `computedAt`, `asOf`, `licenceRef`. Null means no authorized/valid metric, **not zero**.

## Role/consent matrix
Guest: approved public listing only; Buyer: own intent/lead and accepted safe contact; Seller: own draft and optional property photos; Agent: only mandate-scoped listings; Reviewer: assigned lawfully acquired evidence; Admin: delegated moderation; Data Steward: data-source licences. Customer title/property/identity uploads are never required for search, listing or inquiry. Review actions require separate authorization and full audit.
