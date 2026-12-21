using Property.Api.Application;
using Property.Api.Domain;

namespace Property.Api.Infrastructure;

// Clearly synthetic, immutable fixture catalogue for the accepted NET061
// registry transaction examples. Only the four ids approved by the contract
// exist. No live Sub-Registrar, IGR/e-Search connection, certified copy, owner
// identity, title report, source-rights claim or payment data is represented.
// The fixture table is static readonly and is never handed to a caller.
public sealed class SyntheticRegistryTransactionPreviewRead : IRegistryTransactionPreviewRead
{
    private const string WindowFrom = "2026-07-01";
    private const string WindowTo = "2026-09-30";
    private const string SourceLabel = "Synthetic Index II fixture — no live registry connection";

    private static readonly RegistryTransactionFixture[] Fixtures =
    [
        // Covered zero window: a nil EC observation, never a title guarantee.
        new(
            "listing-1", "listing-1",
            RegistryTransactionLimits.CoverageZero, 0, WindowFrom, WindowTo,
            "SRO-PUNE-HAVELI-01", [],
            RegistryTransactionLimits.StatusNil, RegistryTransactionLimits.EcComplete,
            "SYN-EC-2026-HAV-ZERO-001", WindowFrom, WindowTo),

        // Coverage unavailable: null count, no transactions, no nil inference.
        new(
            "listing-2", "listing-2",
            RegistryTransactionLimits.CoverageUnavailable, null, null, null,
            "SRO-PUNE-MULSHI-02", [],
            RegistryTransactionLimits.StatusUnavailable, RegistryTransactionLimits.EcNotAvailable,
            null, null, null),

        // Two evidenced Index II deed entries with an evidenced mortgage; no
        // discharge is inferred without an explicit release record.
        new(
            "fixture-pune-flat-01", "fixture-pune-flat-01",
            RegistryTransactionLimits.CoverageRecorded, 2, WindowFrom, WindowTo,
            "SRO-PUNE-HAVELI-01",
            [
                new IndexIiDeedEntry(
                    "index-ii-2026-q3-0417", "SYN-2026-HAV-0417", "2026-08-14",
                    RegistryTransactionLimits.DeedSale,
                    RegisteredConsideration.Disclosed(7200000),
                    [
                        new RegistryParty(RegistryTransactionLimits.PartyExecutant, "Party A (redacted)"),
                        new RegistryParty(RegistryTransactionLimits.PartyClaimant, "Party B (redacted)"),
                    ],
                    "Synthetic Gat No. 412 (preview only)", "SRO-PUNE-HAVELI-01", SourceLabel),
                new IndexIiDeedEntry(
                    "index-ii-2026-q3-0418", "SYN-2026-HAV-0418", "2026-08-21",
                    RegistryTransactionLimits.DeedMortgage,
                    RegisteredConsideration.Unavailable(
                        "Consideration unavailable for this synthetic entry; missing consideration is never zero."),
                    [
                        new RegistryParty(RegistryTransactionLimits.PartyExecutant, "Party B (redacted)"),
                        new RegistryParty(RegistryTransactionLimits.PartyChargeHolder, "Financial institution (redacted)"),
                    ],
                    "Synthetic Gat No. 412 (preview only)", "SRO-PUNE-HAVELI-01", SourceLabel),
            ],
            RegistryTransactionLimits.StatusMortgage, RegistryTransactionLimits.EcComplete,
            "SYN-EC-2026-HAV-0418", WindowFrom, WindowTo),

        // One evidenced charge with PARTIAL coverage: the charge remains
        // registered and a later release is never inferred.
        new(
            "fixture-pune-office-02", "fixture-pune-office-02",
            RegistryTransactionLimits.CoverageRecorded, 1, WindowFrom, WindowTo,
            "SRO-PUNE-CITY-03",
            [
                new IndexIiDeedEntry(
                    "index-ii-2026-q3-0912", "SYN-2026-CIT-0912", "2026-09-08",
                    RegistryTransactionLimits.DeedCharge,
                    RegisteredConsideration.Disclosed(3450000),
                    [
                        new RegistryParty(RegistryTransactionLimits.PartyExecutant, "Party C (redacted)"),
                        new RegistryParty(RegistryTransactionLimits.PartyChargeHolder, "Financial institution (redacted)"),
                    ],
                    "Synthetic Gat No. 715 (preview only)", "SRO-PUNE-CITY-03", SourceLabel),
            ],
            RegistryTransactionLimits.StatusCharge, RegistryTransactionLimits.EcPartial,
            "SYN-EC-2026-CIT-0912", WindowFrom, WindowTo),
    ];

    public ValueTask<RegistryTransactionFixture?> GetAsync(
        string listingId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(listingId);
        cancellationToken.ThrowIfCancellationRequested();

        // Exact ordinal id lookup. An unmatched id yields null; it never widens
        // into a search or falls back to another fixture. Callers receive the
        // immutable projection only, never the stored fixture table.
        var fixture = Array.Find(Fixtures,
            item => string.Equals(item.ListingId, listingId, StringComparison.Ordinal));
        return ValueTask.FromResult(fixture);
    }
}
