# Web + Mobile detailed UX screen inventory

| Screen | Core UI | Empty/sparse handling |
|---|---|---|
| Homepage search | location, Buy/Rent/Land, map, seller-intent button | show nearby supported localities |
| Society chooser | search alias; district/locality; building selector | disambiguate two societies of same name |
| Society insight | 1/2/3 BHK chip, carpet/built-up indicator, registered median / P25-P75 / count, ASR, asking, history | explain unknown BHK / weak coverage / unlicensed source |
| Society map | layer picker, date range, density cells, nearby listings, seller intents | show coverage grey and aggregation limits |
| Land parcel detail | Gat/CTS search; cadastral polygon confidence; ASR; land use; sale comps; access context | missing official boundary -> approximate pin; no legal title guarantee |
| Sell interest wizard | explore/list status, land category, parcel ref, authority, contact preference | save draft, explicit seller opt-in |
| Buyer wanted request | radius polygon, budget, area, category, time, alert consent | no matching sellers -> save and notify only opted-in sellers |
| Reports & saved watches | receipts, report versions, alerts, source provenance | rights revoked -> paid metric hidden, refunds/support policy displayed |

**UX patterns:** desktop searchable side panel + map; mobile bottom sheet + cluster map; keyboard accessible filters, touch targets, explicit INR/area basis, skeleton/offline list and deep-link guards.

**Example (synthetic only):** a society 2 BHK median figure is never shown unless n>=pilot threshold and verified BHK/area comparability.
