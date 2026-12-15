# Scope / security / data rights gates

- PUBLIC: search/listing/assessed findings stripped of PII. Contact identifiers stay on server until consent/eligibility enforcement.
- BUYER: only own saved searches, inquiries and interest alerts. Query and mutation must check `viewerId` on the server.
- SELLER: only their own drafts, listings and inbound inquiries; self-declared role is NOT independently verified.
- STAFF: specific assignment claims plus audit. Two-person review required before publishing authoritative research findings.
- INSPECTOR: assigned visit only, consent-aware location and image capture; no owner financial information.
- PREMIUM: paid query, tiles, export and bulk endpoints ALL enforce entitlement, allowable geo/time scope, source rights and small-cell suppression. UI paywall cannot secure server endpoints.
- IP and privacy: no direct backend exposure of unrestricted Google Places or official portal credentials, no secret in app bundle, no scraping without authorization; check Google Maps asset use and attribution.
- Payments: checkout adapters must respect web/Apple/Google platform rules; do not hardcode an external mobile payment route.
