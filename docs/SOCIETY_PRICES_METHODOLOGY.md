# Exact Society and BHK registered-price methodology

1. Resolve stable `SocietyId` then `TowerId` (if evidence exists); do not infer society from a nearby map pin. Source aliases and corrections logged.
2. Read eligible registered **sale** events only from explicitly authorized sources. Exclude gift/mortgage/POA/lease/transfer without comparable consideration and multi-property bundles without defensible allocation. Avoid double count for joint parties.
3. PropertyClass = `RESALE_FLAT`, BHK (`1`, `2`, `3`, `4`, `OTHER`, `UNKNOWN`) from evidenced approved plans, seller upload or deed if field actually exists. Never assume Index-II includes BHK. UNKNOWN never forced into 2BHK pool.
4. AreaBasis must match: CARPET_SQFT vs BUILTUP_SQFT vs SUPERBUILTUP_SQFT. Convert sq m to sq ft exactly with 10.76391041671; retain original source unit and accuracy. `UNKNOWN` -> exclude from per-unit metric.
5. Registered consideration INR divided by eligible comparable area -> rate INR/sqft, filter partial/fractional deeds, bundle sales and nonsensical values. Store exclusion reason and dataset version.
6. For enough data (pilot proposal n>=10, privacy review required) show median and P25–P75 and count, dates, effective source coverage; optional mean with outlier disclosure. 12 most recent complete months by registration date, separate deed execution date.
7. Fall back from exact tower to society to nearby society only with explicit radius, interval and changed scope label; don't auto-present suburb statistics as exact society.
8. Always display separate `registered recorded price`, `currently advertised ask` and `e-ASR benchmark`; none is conclusive fair market price.
9. Monthly registrations: deduplicated eligible completed sale instruments for a location where source coverage exists; counts are not the total market if feed incomplete. Unknown months are missing not zero.
10. Only licensed/authorized data with accurate matching may be sold. Data source, right, timestamp, update lag, suppression and coverage shown.
