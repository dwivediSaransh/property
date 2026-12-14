# MHP-0426 context card (small-context model)

## Why
User problem: Write launch certificate rollback and post-release monitoring checklist.
Original V4 includes broad market metrics; this story supplies the missing exact society / land plot / map / seller-intent contract.

## Bounded scope
signoff responsibilities incident backout data deletion and complaint flows.

## Inputs and dependencies
MHP-0425; MHP-0425; MHP-0354; MHP-0306.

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
