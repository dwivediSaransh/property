# Product requirements

Version 5; consolidated 3 November 2026. Planning only. Delivery and acceptance are defined in [PROJECT_PLAN.md](PROJECT_PLAN.md).

## Customer promise

Help Pune/PCMC buyers discover properties and willing sellers, understand what has actually been checked, and compare lawful market context. Help sellers publish and manage inquiries without submitting title/property/identity documents. Separate seller declarations, staff findings and unresolved questions.

## Journeys and scope

- Buyer: society/locality or land reference search, category-specific filters, list/map, detail, save, opt-in inquiry and inquiry status. Approximate location is labelled; a map pin is not a cadastral boundary.
- Seller: role declaration, locality/society or Survey/Gat/CTS if known, category-specific area and asking price, optional photos, contact consent, moderation, publish, inquiry handling, withdraw and deletion. Declaration does not prove ownership.
- Staff research: resolve identity with confidence, confirm lawful source use, collect scoped references, reconcile findings, second-review, redact and publish dated itemized findings. Optional field visits capture observable facts only.
- Society/land explorer: distinct society/tower/BHK and carpet basis for flats; distinct land use, parcel identity, unit and boundary provenance for land. Broaden a match only with explicit labels; otherwise return unavailable.
- Paid pilot: authorized comparable registered-deed ranges, monthly eligible deed counts, ASR comparison, activity/rate heatmaps and reports only for approved classes, localities and complete periods. Show coverage before purchase. Source rights and redistribution govern exports.

## Availability and trust

Evidence dimensions remain independent: seller declaration, parcel identity, RoR, deed chain, court search, field inspection and professional opinion. Show checked date, source category, scope, confidence, limitations and next review where available. No automated clean-title, litigation-free, ownership or field-verified-title guarantee.

Market values distinguish registered consideration, advertised asking and ASR guidance. Publish sample N, period, class, verified area basis/unit, match confidence, exclusions, freshness and source-rights scope. Document counts are not unique homes sold. Do not pool flat, NA/residential plot and agricultural comparables. Missing/partial coverage is unavailable/partial, never an assumed zero. Suppress numeric comparable statistics below 10 eligible observations and whenever privacy rules require stronger suppression; validate repeated-filter attacks.

`contracts/ERROR_AND_STATE_POLICY.md` governs client error behavior. `product/DATA_STATES.csv` remains the detailed analytics state catalog; the descriptive UI states in `docs/PRODUCT_PRD.md` require explicit mapping to the approved backend enums before implementation. Never silently equate null, zero, suppressed, unavailable and forbidden.

## Free and paid

Free: listing, asking-price discovery, scoped evidence summaries, seller opt-in contact and market coverage preview. Paid: permitted analysis and convenience in covered areas. Do not imply payment unlocks missing data or that public official links are proprietary records. Native billing/restore/refund policy approval precedes any live purchase CTA.

## Exclusions

No mandatory customer document uploads; harvested owner contacts; private party transaction browser; statewide completeness promise; guaranteed appreciation, fair value or seller profit; automatic conveyance/title clearance; predictive valuation at launch; or unsupported official-source API assumption. Messaging, visits, offers, alerts and native releases must earn explicit stage scope approval rather than expanding the first pilot by default.

## Ownership and precedence

This document owns customer outcomes and boundaries. `PRODUCT_PRD.md` specifies society/land journeys; `INDEPENDENT_VERIFICATION.md` owns research safeguards; architecture/API documents are proposals until reconciled. Where older descriptive text conflicts, these zero-document safeguards and AGENTS.md apply. No public capability is claimed implemented.
