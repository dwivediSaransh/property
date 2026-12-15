> Historical foundation context. Current product scope and zero-document safeguards are in `PRODUCT_REQUIREMENTS.md` and `PROJECT_PLAN.md`; these supersede earlier upload-dependent descriptions.

# Foundation requirements revision — NoBroker parity plus Maharashtra land intelligence

Status: **DESIGN BACKLOG ONLY**. Baseline: 38 epics, 190 stories, 380 tasks. V2 adds 5 epics, 50 stories and 100 small tasks; preserves all original IDs. See `docs/UI_UX_REFERENCE_AUDIT.md` for grounded public competitor references.

## Buyer five questions — do not collapse into one badge
1. **Is it verified?** Separately state listing existence/owner assertion, seller identity and authority, parcel/RoR match, registered deeds/encumbrance, RERA (where applicable), litigation search scope, reviewer findings, source and checked-at.
2. **Clear title?** No automatic clear-title outcome. Show chain-of-ownership record review, missing links and adverse findings; independently qualified advocate's opinion is a separate uploaded work product, with author/date/scope.
3. **No litigation?** Only `No matching cases found in checked sources as of [date]`, with jurisdiction, indexes and aliases searched. Unknown/partial source coverage -> `Not assessed` or `Limited search`, not `No litigation`.
4. **What did nearby properties sell for?** Registered-sale consideration for comparable property type/tenure/period and geolocation where authorized; show ₹/sq ft/sq m/guntha, robust median, interquartile range, sample count, period, dedup rules and distance. ASR guideline and listed asking prices always separate metrics. Suppress when fewer than 10 eligible observations; use no inferred pseudo-sales.
5. **How many monthly sale registrations?** Unique registered sale deeds, only for lawfully available transactional data and known SRO/geographic coverage. Show month, data completeness, sale-deed class and n, or `Unavailable` (never 0 for no feed). Government totals for all registered instruments are not equivalent to sales.

## Core user journeys
- Buyer: select Buy > locality/district/taluka/village > land/flat/commercial > budget + area > list/map > detail > five-question trust view > market panel > save/contact > site visit/optional conditional nonbinding offer.
- Seller: select owner/co-owner/agent/POA/builder > location/parcel > property category fields > optional photos and contact consent > preview > submit to reviewer > publication and inquiries. Preserve draft and explain review, including failure/appeal paths.
- Land: agricultural vs converted NA, permitted use, zoning, mutation, tenure, road access, water, boundaries, survey/Gat/CTS scope and acreage; avoid applying flat-specific carpet/BHK fields.
- Web and native share server validation/GraphQL contracts, Marathi/English locale labels, accessible error states, data provenance and privacy controls.

## Data and authority boundaries
- 7/12, 8A, mutation and property card are evidence sources, not sole ownership proof or general encumbrance clearance.
- MahaRERA only where legally applicable; project listing does not prove an individual land title.
- Registration portal viewer/search service does not imply bulk-download/API or resale licence.
- Do not invent locality transaction feeds; show unavailable until acquisition, coverage and legal reviews pass.
- All client metrics include source, period, coverage, unit, sample, last update and licence enforcement.

## Distinct labels
- `Not assessed`; `Evidence uploaded`; `Evidence reviewed`; `Mismatch / red flag`; `Professional legal opinion supplied` (qualified with author and date). Never `Government-verified clean title` or `No litigation guaranteed`.
- Registered sold rate, ASR guidance and asking price have distinct visual units and denominators.

## References
- https://www.nobroker.in/apps/
- https://www.nobroker.in/residential-land-plots-for-sale-in-the_metropole_residences_pune
- https://www.nobroker.in/flats-for-sale-in-ChIJ0xTEhMa4wjsRsr66NSCmVkc
- https://mahabhumi.gov.in/mahabhumilink
- https://bhumiabhilekh.maharashtra.gov.in/Services
- https://grievanceigr.maharashtra.gov.in/pdf/Citizen_Charter_English.pdf
- https://maharera.maharashtra.gov.in/
