# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0392

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Seller selects approximate parcel/location, selling time preference and contact consent; platform staff may later resolve parcel via official records.

**Latest acceptance:** Given seller provides no documents, when interest saved, then matching can operate with consent and low-confidence location. Given false authority claim, moderation can pause introduction. Owner identity is never scraped.

**Latest hard dependencies:** MHP-0391;MHP-0247;MHP-0439

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# MHP-0392 context card (small-context model)

## Why
User problem: Build private interested-in-selling land onboarding.
Original V4 includes broad market metrics; this story supplies the missing exact society / land plot / map / seller-intent contract.

## Bounded scope
owner/agent declaration, parcel reference, price optional, private listing.

## Inputs and dependencies
MHP-0391; MHP-0391; MHP-0247.

## Entities & invariants
- Society, tower, plot, flat, deed and listing are **different** entities. Exact match requires evidence; map proximity is not proof.
- `REGISTERED_CONSIDERATION`, `ASKING`, and `ASR` never mix in the same metric numerator.
- Never infer BHK from unit area alone; never claim seller intent from land registry ownership.
- Deed registration date and execution date are separate; count eligible registered sale instrument only.
- Missing data means `UNAVAILABLE`, not `0`. Source rights may expire after purchase.
- Google Maps is the licensed map/search layer; parcel and transaction layers must come from independently authorized sources.

## Source portals for manual access / legal review only
- mahabhumi: https://mahabhumi.gov.in/Mahabhumilink/
- bhulekh: https://bhulekh.mahabhumi.gov.in/
- digitalsatbara: https://digitalsatbara.mahabhumi.gov.in/
- igr: https://igrmaharashtra.gov.in/
- igr_free: https://freesearchigrservice.maharashtra.gov.in/
- igr_paid: https://esearchigr.maharashtra.gov.in/
- easr: https://igreval.maharashtra.gov.in/eASR2.0/
- maharera: https://maharera.maharashtra.gov.in/
- google_maps: https://developers.google.com/maps/documentation/javascript/overview
- google_datasets: https://developers.google.com/maps/documentation/javascript/dds-datasets/overview
- google_deprecation: https://developers.google.com/maps/deprecations
- google_terms: https://cloud.google.com/maps-platform/terms/maps-service-terms
- maps_public: https://developers.google.com/maps/documentation/android-sdk/dds-datasets/overview
