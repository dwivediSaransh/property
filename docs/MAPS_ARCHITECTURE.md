# Google Maps platform integration — implementation guardrails

## Recommended layers
- **Base map:** Google Maps JavaScript vector map for Next.js; Google Maps SDK for Android/iOS (through a maintained React Native binding). Use map IDs and keys scoped to Android package, iOS bundle and web domain.
- **Autocomplete:** Places API (New), one session token per user autocomplete session, field masks and debouncing to control costs. Return place suggestions, resolve to first-party canonical location IDs (never treat Place ID as cadastral owner record).
- **Pins and clustered listings:** AdvancedMarker/cluster + first-party listing API.
- **Private paid heat map:** Server-authorized aggregated H3/geo cells, delivered after subscription and rights checks, displayed as privately rendered deck.gl `HeatmapLayer` or authenticated GeoJSON overlays.
- **Public geography:** Data-driven styling for boundaries if Google coverage supports target Maharashtra region, or **licensed separately-sourced** cadastral boundaries with provenance. Google map styling boundaries are not a legal parcel boundary.
- **Google Datasets API:** uploaded dataset attached to map ID may be publicly accessible; use only non-sensitive publicly licensed shapes and metadata. Do NOT upload premium private registered deals, account-specific overlays or seller contacts.
- **Other:** Street View and 3D where supported; never use imagery to certify approach road, flood zone, encroachment, boundary or title.

## Critical 2026 product change
`google.maps.visualization.HeatmapLayer` has been discontinued. Use deck.gl or data-driven polygons. Old Drawing Library and KML Layer should not be the foundation of a new build.

## Cost and performance
Viewport bbox debounce, place-session tokens, minimal Places fields, client virtualization, clustering, tile/overlay request budget, per-key quota alarms, billing alerts, and list fallback.

## Data ownership
Store your own seller-provided coordinates and licensed authoritative geometry. Do not build an independent GIS/cadastral database by harvesting Google Maps content. Google geocoding storage/derivation obeys its service-specific terms.

## Official documentation
https://developers.google.com/maps/documentation/javascript/overview
https://developers.google.com/maps/documentation/javascript/dds-datasets/overview
https://developers.google.com/maps/deprecations
https://cloud.google.com/maps-platform/terms/maps-service-terms
https://developers.google.com/maps/documentation/android-sdk/dds-datasets/overview
