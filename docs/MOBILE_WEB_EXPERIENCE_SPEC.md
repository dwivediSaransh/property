# Detailed product UX flows — web + React Native, planning only

## Buyer search
1. Anonymous land/buy/residential/commercial mode > city/district selector > autocomplete for 3 localities or landmarks.
2. Category-specific filters: price, plot/usable area, flat BHK, agricultural/NA tenure, road access, owner listed, photo presence, verification progress, date listed and availability.
3. Cards show location (privacy-safe approximate), ₹ asking price, normalized size, property class, short verification status; separate buttons Save, Hide, View details, Contact.
4. Web results stay URL-shareable and map/list synchronized; native has tabs Search, Map, Saved, Inbox, Profile.
5. Property detail: photo map, seller role and status, survey/CTS/Gat scoped identity, amenities/boundaries, verification five-question summary, registered sold median and last-N-month deed counts only if lawful and statistically sufficient.
6. Contact first asks for consent/login then masks phone until contact consent and authorization are satisfied; viewing request; optional nonbinding offer and professional agreement handoff.

## Seller wizard
- Step 1: Role self-declaration (owner, co-owner, POA, agent, builder); no identity/title upload required. Declaration does not prove ownership.
- Step 2: Site (district/taluka/village or city/ward/locality, survey/Gat/CTS; approximate map pin, not parcel verification).
- Step 3: Category form (flat, farmland/NA, commercial, warehouse): price/units/area, legal restrictions and permits, amenities.
- Step 4: Optional property photos; no title/property/identity documents required. Staff independently research lawful sources in a separate permissioned workflow.
- Step 5: Preview and review; status Draft/Submitted/Needs clarification/Published/Rejected; autosave and draft recovery.

## Web and native acceptance screens
- Desktop 1440px; tablet 768px; mobile web 360px; iOS/Android notches/safe areas; large text; keyboard navigation; screen reader; Marathi locale; low bandwidth.
- Privacy: public result never leaks private evidence, phone or exact parcel coordinates unless policy permits.
- Failure: source unavailable, too few sales, licence expired, no internet, invalid/suspended listing, buyer unauthenticated, evidence disputed.
- AI/automation cannot change source availability or legal conclusions without human evidence and signoff.

## Domain and API consistency checklist
- `PropertyClass` flags vs `AreaKind` semantics consistent across backend, Next.js/React and React Native.
- `VerifiedEvidenceState` never collapses missing data to true; `NoMatchWithinScope` not a clearance certificate.
- All monetary amounts INR, metrics include unit, dataset scope and date.
- GraphQL typed filter DTO supports cursor pagination, geo lookup with alias disambiguation and published-only constraints.
