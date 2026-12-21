using Property.Api.Application;
using Property.Api.Domain;

namespace Property.Api.Infrastructure;

// Clearly synthetic, immutable fixture catalogue for the accepted NET081
// Municipal Property Tax examples. Only the four PTINs approved by the contract
// exist. No live PMC/PCMC portal connection, certified bill, challan receipt,
// dues-clearance certificate, title opinion or payment data is represented.
// Every record carries sourceRightsStatus NOT_APPROVED and provenance
// SYNTHETIC_LOCAL_PREVIEW. Paid challans are municipal revenue receipts only.
public sealed class SyntheticMunicipalTaxPreviewRead : IMunicipalTaxPreviewRead
{
    private static readonly IReadOnlyDictionary<string, MunicipalTaxFixture> Fixtures =
        new Dictionary<string, MunicipalTaxFixture>(StringComparer.Ordinal)
        {
            // Cleared PMC assessment: two fully paid challans, no dues remain.
            ["PTIN00000001"] = new(
                "PTIN00000001", "Pune", "Shivajinagar",
                new TaxAssessment(
                    "PTIN00000001", MunicipalAuthority.Pmc, "2025-26", AssessmentStatus.Cleared,
                    false, null, "2025-04-10", "2025-09-18", 480000,
                    [
                        Receipt("CH-PMC-2025-000111", "2025-09-18", 24000, TaxPaymentMode.Upi),
                        Receipt("CH-PMC-2025-000112", "2025-05-06", 24000, TaxPaymentMode.OnlineCounter),
                    ],
                    DuesBreakdown.From(0, 0, 0, 0))),
            // Overdue PCMC assessment: arrears, penalty and interest are kept
            // distinct; the total is derived, never stored as a second source.
            ["PTIN00000002"] = new(
                "PTIN00000002", "Pune", "Pimpri",
                new TaxAssessment(
                    "PTIN00000002", MunicipalAuthority.Pcmc, "2024-25", AssessmentStatus.Overdue,
                    false, null, "2024-04-08", "2023-10-04", 360000,
                    [Receipt("CH-PCMC-2023-000044", "2023-10-04", 18000, TaxPaymentMode.OnlineCounter)],
                    DuesBreakdown.From(24000, 2400, 1800, 0))),
            // Disputed PMC assessment: the objection reference is recorded but
            // no appellate or tribunal adjudication is claimed anywhere.
            ["PTIN00000003"] = new(
                "PTIN00000003", "Pune", "Koregaon Park",
                new TaxAssessment(
                    "PTIN00000003", MunicipalAuthority.Pmc, "2025-26", AssessmentStatus.Disputed,
                    true, "OBJ-PMC-2025-000317", "2025-04-14", "2025-08-21", 720000,
                    [Receipt("CH-PMC-2025-000233", "2025-08-21", 18000, TaxPaymentMode.Upi)],
                    DuesBreakdown.From(18000, 0, 0, 0))),
            // Unindexed PCMC fixture: ARV, dates and dues stay null and the
            // receipt history is empty; none is coerced to zero or nil liability.
            ["PTIN00000004"] = new(
                "PTIN00000004", "Pune", "Chinchwad",
                new TaxAssessment(
                    "PTIN00000004", MunicipalAuthority.Pcmc, "2025-26", AssessmentStatus.Unindexed,
                    false, null, null, null, null, Array.Empty<TaxReceipt>(), null)),
        };

    public ValueTask<MunicipalTaxFixture?> GetAsync(
        string ptin, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(ptin);
        cancellationToken.ThrowIfCancellationRequested();

        // Exact ordinal lookup. An unmatched id yields null; it never widens
        // into a search or falls back to another property. Callers receive the
        // immutable snapshot, never the mutable catalogue table.
        return ValueTask.FromResult(
            Fixtures.TryGetValue(ptin, out var fixture) ? fixture : null);
    }

    private static TaxReceipt Receipt(
        string challanNumber, string receiptDate, int amountPaidInr, TaxPaymentMode mode) =>
        new(challanNumber, receiptDate, amountPaidInr, MunicipalTaxWire.Code(mode),
            MunicipalTaxWire.Code(TaxReceiptStatus.Paid), MunicipalTaxLimits.SourceRightsNotApproved);
}
