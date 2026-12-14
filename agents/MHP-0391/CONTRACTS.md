# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0391

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Willingness to sell is separate from record ownership; owner/agent voluntarily opts in with contact channel and privacy settings.

**Latest acceptance:** Given self-declared interested seller, opt-in stores interest without document uploads. Given public land record containing holder name, never create unsolicited seller account or lead. Unverified authority label persists.

**Latest hard dependencies:** MHP-0289;MHP-0357;MHP-0427

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# MHP-0391 input/output contract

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
Owner or authorized agent explicitly opts in before any lead publication.

## Negative contract
Land registry holder never auto-marked willing-to-sell.
