# Reference relational/data-contract design (.NET 8, Hot Chocolate, EF Core, Azure SQL)

- `SourceRight(SourceId,RightId,Purpose,DerivativeAllowed,RedistributionAllowed,Effective,Expires,ApprovalEvidence,RevokedAt)`
- `MarketSourceCoverage(SourceId,GeoId,SroId,Month,Class,Expected,Observed,Completeness,AsOf,ApprovedAt)`
- `ImportBatch(Id,SourceRightId,Hash,FormatVersion,RowCount,QuarantineCount,CreatedAt,Status)`
- `RawSourceRow(Id,BatchId,Line,EncryptedPayload,DeletionAt,SourceDocumentHash)` — restricted access; no raw exports.
- `RegistrationEvent(Id,OfficeCode,Year,DocumentNo,InstrumentType,RegistrationDate,ConsiderationINR,Area,AreaUnit,AreaBasis,GeoId,QualityFlags,SourceId)`
- `RegistrationGroup(Id,EventId,PropertyKey,GroupConfidence,UniquePropertyCountSupported)` — keep agreement and conveyance document-count semantics distinct.
- `ComparableExclusion(EventId,ReasonCode,RuleVersion,ReviewerOverrideRef)`
- `AsrSchedule(Id,FiscalYear,ZoneId,PropertyClass,UnitRate,Unit,SourceRef,MatchConfidence,ApprovalAt)`
- `MarketCell(Id,ShapeGeography,GridScale,LocationPrecision,SourceVersion)` — spatial index and explicit privacy granularity.
- `MarketSnapshot(Id,GeoId,Period,PropertyClass,AreaBasis,Median,Mean,P25,P75,N,Availability,SourceVersion,AsOf,MethodVersion)`
- `PremiumPlan(Code,Scope,Credits,Status)`, `PurchaseOrder(Id,AccountId,Provider,ProviderReference,State)`, `Entitlement(Id,AccountId,Scope,ValidUntil,RevokedAt)`, `UsageLedger(Id,AccountId,ReportKey,IdempotencyKey)`, `PremiumReport(Id,OwnerId,SnapshotId,CreatedAt,LicenseVersion)`.

All decimals use fixed-precision decimal columns, not floats for INR. Use SQL `geography` or controlled geometries where valid; persist standardized units and original amounts. All foreign keys indexed; unique composite index on `(SourceId, OfficeCode, Year, DocumentNo)` where applicable, and on payment event idempotency key. Use outbox for settlement events and kill switch for revocations. Aggregate caches keyed by rights version, geography, type, month, unit basis and methodology version; invalidate on rights or coverage changes.

## GraphQL design

```graphql
scalar DateTime
scalar Decimal

enum MarketState { AVAILABLE THIN PARTIAL UNAVAILABLE RESTRICTED STALE AMBIGUOUS }
enum MarketLayer { SALE_DOCUMENT_DENSITY REGISTERED_MEDIAN ASR_GUIDANCE COVERAGE }
input MarketQueryInput { geoId: ID!, propertyClass: String!, areaBasis: String!, windowMonths: Int!, layer: MarketLayer! }
type MarketPriceSummary { state: MarketState!, median: Decimal, mean: Decimal, p25: Decimal, p75: Decimal, sampleN: Int!, rateUnit: String, sourceVersion: String!, asOf: DateTime!, explanation: String! }
type MarketCellSummary { cellId: ID!, state: MarketState!, saleDocumentCount: Int, medianRate: Decimal, sourceCompleteness: Decimal, sampleN: Int!, geometryPrecision: String! }
type MarketInsight { state: MarketState!, pricing: MarketPriceSummary, cells: [MarketCellSummary!]!, period: String!, propertyClass: String!, coverage: String!, licenseVersion: String! }
type Query { marketInsight(input: MarketQueryInput!): MarketInsight! }
```

Enforce authorization **in server resolver** prior to DB, cache or serialization. Use paging, bounding-box/query complexity limits and no field exposing PII. Result states are semantically distinct from null prices and 0 transactions. API analytics is read-only, buying/selling remains human-mediated.
