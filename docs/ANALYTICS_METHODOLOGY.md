# Proposed market statistics and visualization policy — reviewer signoff required

## Population and definitions
1. Classified eligible market sale *documents*, not every registered instrument. Keep sales agreement, conveyance and correction relationships; count uniquely sold property only when source and group confidently support it.
2. Registered *consideration* is the value recorded in eligible documents. It may not reflect all fees or unreported economic consideration. Do not assume true market price.
3. Convert to standard relevant area basis only when source explicitly states what area is measured. Never divide a flat value by a plot area or super-built-up area when comparing carpet areas. Normalize acre, guntha, hectare, sqm, sqft with conversion tests.
4. Distinguish primary flat, resale flat, independent house, agricultural parcel, NA/residential plot and commercial; use consistent property class and size bracket. For NA land and agricultural land include permissible zoning status and parcel type only when verified.
5. Median is the robust central registered rate. Show arithmetic mean to satisfy user request; mean should be marked outlier-sensitive. Report P25/P75 and N. Median/percentiles computed on *transaction-level per-unit rates*; do not weight by area unless separately named.
6. Percentiles computed with linear interpolation per approved version; standardize rounding to INR per unit. Outlier flags reviewed, not silently removed.
7. Trend: complete months only by registration date; late registrations change earlier snapshots, so version and `asOf` are mandatory. Group by SRO jurisdiction carefully: SRO boundaries are **not** locality boundaries.
8. Comparable matching: property type, area basis, size band, quality, geography precision, time window; exact unit / building / parcel / locality distinguished. Report excluded reasons and ambiguous cases.

## Proposed pilot thresholds (not established statistical truth)
- Show price median/mean/percentiles only with **at least 10 eligible comparable records** in the selected cell/window. Apply reviewer statistical-quality approval; 10 is a product safety floor, not a confidence guarantee.
- Show counts only if at least **5** eligible events per display cell, and avoid differencing attacks by using consistent partitioning and suppression.
- No price for zero/unknown/partial-license coverage. For too few samples, broaden geography/window with explicit user consent and visible new scope, or show no metric.
- Distinguish exact '0 in fully covered source population' from 'no data'.
- Any cell with unapproved coverage or license gets unavailable rather than interpolation.

## Heatmap layers
A. **Sale registration activity**: unique eligible registered *document* keys per aggregated geographic cell and period. Label exactly; no implying unique homes sold.
B. **Recorded consideration median**: INR/sqft *carpet* for flats, INR/sqm or acre for land, matched category only. Legend includes P25/P75 and N; suppress cells below threshold.
C. **ASR valuation zone**: annual guidance by official zone, fiscal year and property category; separate color key, never overlay as registered sold.
D. **Data coverage**: hatching for missing SRO, uncertain matching, out-of-date or unlicensed cells.

## Buyer comparison
Asking-rate delta = (asking comparable normalized rate / registered median - 1) * 100. This is NOT a likelihood of overpaying; view requires comparability and recent adequate sample. Seller profit/loss cannot be known: optional private scenario allows purchase basis and expenses, client-only by default.

## Security
Source rights, retention and privacy must permit the derivative and redistribution. No named parties or exact individual deed detail in public/paid heatmaps; suppressed cells must not be inferable by adjacent query differencing. Apply coarsening and daily rate limits.
