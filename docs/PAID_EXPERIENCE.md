# Product design: paid insights for web and mobile

## Desktop web
- Left rail: locality breadcrumb district > taluka > village / ward, property class, unit, period (12 complete months default), apply and save filter.
- Map center: only user-selected heat layer; visually distinguish volume (blue scale), sold unit-rate (sequential), ASR guidance (outline zones), missing data (hatched). The final brand palette follows existing design tokens; no need to invent red/green price advice.
- Right rail: median/mean/P25-P75, N, completeness, as-of, comparables chart and type labels.
- Detail page: verified listing information separately, price comparison, buyer questions, allowed report download and direct-human seller contact.

## Native Android/iOS
- Search bar and filter bottom sheet; list/map switch, tap cell -> detail bottom sheet; safe-area support; screen reader captions.
- Price insight detail card with compact N, source type, as-of, period and link to methodology; show locked state before purchase but don't preload premium values.
- User can restore entitlement across devices; Apple/Google in-app policy must be reviewed and implemented before a live purchase CTA.

## Locked vs partial vs unavailable
- Locked: covered locality but user not entitled; show supported *coverage teaser*, no premium value leakage.
- Partial/unavailable: user is entitled or not, but source lacks sufficient lawful data; do not imply payment will unlock nonexistent stats.
- Low sample: 'Only N eligible sales found in selected source coverage; no reliable median shown'.
- Offer ASR public official reference and a manual licensed report request where permissible; never fabricate comparable sales.

## User research and analytics
Usability tests with buyer/seller in Maharashtra using Marathi/English terms. Track discovery to paywall, paywall conversion, paid report viewed, data unavailable/coverage searches, churn/refund reasons, and reduction in buyer-reported uncertainty; no evidence the platform reduced overpayment without a validated study.
