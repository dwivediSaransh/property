# MHP-0366 input/output contract

## API shape (illustrative; align with live GraphQL schema before code)
```json
{
  "request": {
    "actorId": "SYNTHETIC-USER",
    "geoId": "SYNTHETIC-PUNE",
    "propertyClass": "RESALE_FLAT",
    "configuration": "2BHK",
    "areaBasis": "CARPET_SQFT",
    "period": "LAST_12_COMPLETE_MONTHS",
    "sourceMode": "SYNTHETIC"
  },
  "response": {
    "state": "AVAILABLE | PARTIAL | SUPPRESSED | UNAVAILABLE | FORBIDDEN",
    "metricValue": "nullable decimal",
    "sampleSize": "nullable int",
    "matchedEntityConfidence": "decimal or null",
    "asOf": "ISO date or null",
    "rightsVersion": "nullable string",
    "sourceRefs": [
      "approved source IDs only"
    ],
    "disclaimer": "Not certified title/guaranteed price"
  }
}
```

## Rules
- Source rights and entitlement checked in ASP.NET Core resolver/service, never only hidden in React.
- Unique source references are private unless publication permission exists; only approved aggregate values go to public web/mobile.
- All returned prices specify `{currency:INR, priceKind, areaBasis, sampleSize, sourceAsOf, confidence, coverageState}`.
- For map entities return the boundary geometry source and confidence. No automatic grant of seller contact identity.

## Output requirement
Map zoom and filter loops cap requests; empty errors display list fallback.

## Negative contract
API rate limit and map tile failure never block plain list search.
