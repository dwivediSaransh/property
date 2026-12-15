# Responsive grid and placement

- 320–599 mobile: page gutter 16px, single column, 60px top bar, 68px bottom navigation + safe area. Primary CTA sticky only when not obscuring content/keyboard. Filter sheet full-width, at most 90vh.
- 600–1023 tablet: 24px gutters; 2-col cards where readable; map/list vertical or 55/45 split; collapsible navigation.
- 1024–1439 desktop: max width 1280px centered; 32px gutters, 12-col grid, 304px filter rail, listing cards two columns; property detail 8/4 with sticky inquiry rail.
- 1440+: same max content; map/results 60/40 split; avoid wide unreadable copy (article 820px).
- Footer 4 cols desktop, stacked on mobile; legal, source methods, privacy and help visible from every route. Sticky elements must not cover focus or checkout/consent text.
- Frontend screen inventory is source of truth for individual route placements; each SVG is a wireframe, not pixel-perfect signed-off production visual.
