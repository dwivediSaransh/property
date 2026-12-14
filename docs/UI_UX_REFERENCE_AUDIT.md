# Competitive UX audit — behavioral reference only (2026-10-30)

Sources: [NoBroker app](https://www.nobroker.in/apps/), [NoBroker residential plot search](https://www.nobroker.in/residential-land-plots-for-sale-in-the_metropole_residences_pune), [NoBroker flat search](https://www.nobroker.in/flats-for-sale-in-ChIJ0xTEhMa4wjsRsr66NSCmVkc). Public observations are not evidence of access to competitor's source code, internal flows, actual market performance, or private screens. Do not copy trade dress, proprietary imagery or CSS.

| Capability | Public NoBroker benchmark | Required V2 implementation | Story IDs |
|---|---|---|---|
| Search | locality/landmark search; list/map | 3 chips, village/taluka resolution, map/list deep-link parity | MHP-0212, 0214, 0217 |
| Price filter | buy price range | INR upper/lower bounds plus land unit economics | MHP-0213, 0220 |
| Residential | BHK, furnishing, status | conditional flat fields, no accidental land BHK requirement | MHP-0213 |
| Plots | plot area, ownership, boundary wall | agricultural/NA/tenure/access/parcel filters | MHP-0048, 0213 |
| Seller posting | owner-first property listing | role and evidence gated five-step seller wizard, mobile autosave | MHP-0216, 0218 |
| Contact | connect directly to owner | masked contact until eligibility/consent, rate-limited request | MHP-0233–0236 |
| Mobile | dedicated app | Android + iOS search, seller wizard, listing detail and trust cards | MHP-0217–0219, 0229 |
| Verification | listing/owner trust language | five evidence-scoped questions and review trails | MHP-0223–0232 |
| Transaction intelligence | not assumed present in competitor | actual registered sold price median and monthly sale-deed counts where lawful | MHP-0191–0210 |
| Contract assistance | agreements/paperwork services | nonbinding offers and professional contract/registration handoff | MHP-0237–0240 |

## Web layout specification
- Desktop header: Buy / Sell / Land / Commercial, location autocomplete, Sign in, List a property. Search strip: multi-locality, category, budget, area and More Filters; tabbed list/map responsive results. Listing detail: photo gallery, location privacy, asking price, parcel/area, five-question trust cards, monthly registered sales & comparable rates with legal/coverage disclosure, contact CTA.
- Responsive: 360px minimum, sticky search + filter drawer with chips, 44px minimum tap controls, bottom navigation, accessible modal focus, no fixed-width tables.

## React Native layout specification
- Buyer tabs: Search, Map, Saved, Inbox, Profile; seller tabs: My listings, Leads, Verification, Profile (adjust by role).
- Search filter modal and seller draft use the same API and form schema. Never use mobile-only validation or hard-coded local currency conversion.
- iOS safe-area, Android back, camera denied fallback, offline error/retry, deep links, push opt-in and accessible screen-reader labels.

## Explicit product states
- Available; Loading; Empty result; Auth required; Source unavailable; Insufficient data; Stale data; Review pending; Evidence conflict; Access denied; Low connectivity.
