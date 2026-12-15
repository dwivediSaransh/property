# V5 product requirements: Society & Land Price Explorer

Specialist journey detail. `PRODUCT_REQUIREMENTS.md` owns customer scope and safeguards; `PROJECT_PLAN.md` owns the proposed delivery stages. The states below describe UI semantics and must be mapped explicitly to the approved backend contract before implementation.

## North star
For a resident searching their own society and a buyer looking at nearby land: discover properties and willing sellers; compare registered consideration, asking prices and government ASR separately; never guarantee clear title, exact fair market price, or seller willingness.

## Core journeys
1. Enter society/locality (Places Autocomplete + our canonical IDs). Resolve exact society/tower via source-backed aliases; select 1/2/3BHK and carpet area basis.
2. Paid panel shows n registered comparable deeds and median/p25/p75, n eligible count by month, dates and coverage; listed ASKING prices separately; ASR separately.
3. Explore land by district/taluka/village/survey/Gat/CTS or map. Show area, land-use claims evidence, registered comparables by use and size, ASR zone, boundary provenance/uncertainty.
4. Search nearby willing sellers: active listings and voluntary Open to Sell status; submit Wanted requests and seller opt-in alerts. Private identities are hidden until reciprocal consent.
5. Premium heat map: transaction activity by month, price rate by unit and class, ASR and data coverage. Never expose individual transaction coordinates, Google public dataset of paid/PII values, or small-cell reidentifiable metrics.

## User-facing states
- AVAILABLE: eligible sample, authorized licensed data, adequate coverage, correct configuration and area basis.
- PARTIAL: low confidence/widened comparables or incomplete source interval, show descriptive metadata only as permitted.
- SUPPRESSED: small cell/PII risk, no numeric value.
- UNAVAILABLE: source rights missing/expired, no comparable observations, unsupported locality.
- FORBIDDEN: entitlement or consent missing.

## Pricing language
A fair value cannot be conclusively determined from recorded consideration alone. A recorded price is not guaranteed to equal total consideration, renovation cost or fair market value. A seller's profit/loss depends on independently supplied cost basis, tax and fees. Report provides neutral market context, not a licensed appraisal.

## Staged MVP
- R0 free: declared seller role, zero-document listing, buyer search and consented inquiry; show itemized not-assessed states until separate staff research is approved.
- R0.5: society browse, accurate property identity, map/list, wanted request, opt-in nearby seller intent and free market data availability preview.
- R1 paid pilot: society BHK comparable medians and hyperlocal heatmaps in only approved Pune/PCMC localities. Unknown exact society matches return wider localities with explicit labeling or no figure.
- Later expansion: statewide onboarding, advanced AI models, deeper legal and satellite insight only after separately approved scope, evidence and source rights. Historical R2 labels are not a dated release commitment.
