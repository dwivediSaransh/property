# Proposed contracts — NOT implemented

Suggested domain types (actual repository/GraphQL naming must be reconciled before coding):

```graphql
enum BuyerCheckStatus { NOT_ASSESSED EVIDENCE_SUBMITTED REVIEWED NO_MATCH_WITHIN_SCOPE CONFLICT REQUIRES_REVIEW }
enum PriceMetricKind { SOLD_REGISTERED ASR_GUIDANCE LISTING_ASKING }
type SourceCoverage { sourceId: ID!, sourceLabel: String!, scope: String!, asOf: DateTime, complete: Boolean!, limitations: [String!]! }
type BuyerQuestion { key: String!, status: BuyerCheckStatus!, explanation: String!, coverage: [SourceCoverage!]! }
type VerificationSummary { listingId: ID!, reviewerCheckedAt: DateTime, questions: [BuyerQuestion!]! }
type MarketPoint { month: String!, saleDeedCount: Int, complete: Boolean!, reasonUnavailable: String }
type PriceAggregate { metricKind: PriceMetricKind!, currency: String!, perUnit: String!, median: Decimal, p25: Decimal, p75: Decimal, eligibleSample: Int!, suppressed: Boolean! }
type MarketSnapshot { geographyLabel: String!, periodStart: Date!, periodEnd: Date!, sourceCoverage: [SourceCoverage!]!, prices: [PriceAggregate!]!, monthlyRegisteredSales: [MarketPoint!]! }
```

GraphQL queries (illustrative): `propertySearch(filter, after)`, `verificationSummary(listingId)`, `marketSnapshot(area, class, period)`; mutations `requestOwnerContact`, `submitConditionalOffer`.

- `monthlyRegisteredSales.saleDeedCount = null` means missing data, **not 0**.
- Keep four source statuses: approved and complete, approved but partial, unlicensed and unavailable. Do not display sales metrics for unlicensed sources.
- For sold median, `eligibleSample < 10` -> `suppressed=true`, `median=null`.
- Price amounts must include area type (land, carpet, built-up) and canonical square metres; conversion should not contaminate comparability.
- No case/status field may imply title certification by the platform. Qualified counsel opinion is separate evidence.
- Default guest viewer receives redacted metadata and no original vault URLs.
