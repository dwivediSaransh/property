# Contracts — MHP-0427

Input: `Staff-only RecordLookupRequest or SellerDeclaration with no legal-file upload.`

Output: `VerifiedStatus taxonomy and validation policy`

Minimal standardized fields (adapt to existing schema):
```json
{"propertyId":"uuid", "researchCaseId":"uuid", "checkType":"RoR|Deed|Court|Physical|Authority", "status":"NotAssessed|InProgress|Matched|Discrepancy|Inconclusive|Unavailable", "sourceType":"OfficialPortal|LicensedProvider|FieldObservation", "sourceRef":null, "checkedAt":null, "reviewerId":null, "scope":null, "limitations":[], "publicSummary":null}
```

Rules: Never expose private owner/court party details in public GraphQL. No source type implies clean title. Treat no case-search hits as `NoMatchWithinSearchedScope` only.
