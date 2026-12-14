# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0418

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Buyers submit wanted localities; willing sellers register with self-declared role and explicit consent. No title documents requested.

**Latest acceptance:** Given seller has no attachments, when opting in, then interest active with declared/unconfirmed role. Given consent withdrawn, alerts stop. Offline drafts never send until confirmed.

**Latest hard dependencies:** MHP-0417;MHP-0395;MHP-0439

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# MHP-0418 context card (small-context model)

## Why
User problem: Build native wanted request and private seller onboarding.
Original V4 includes broad market metrics; this story supplies the missing exact society / land plot / map / seller-intent contract.

## Bounded scope
seller opt-in and buyer buyer-wanted wizard state sync.

## Inputs and dependencies
MHP-0417; MHP-0417; MHP-0395.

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
