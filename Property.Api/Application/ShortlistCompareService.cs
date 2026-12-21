using Property.Api.Domain;

namespace Property.Api.Application;

// Application orchestration only: validate with the accepted NET037 validator,
// read through the app-owned port, then assemble the bounded comparison envelope.
// No I/O, identity, provider, persistence or transport concern lives here.
public sealed class ShortlistCompareService
{
    private readonly IShortlistCompareRead reader;

    // The accepted NET036 example declares the unit map value for asrGuidance as
    // the set of permitted units or null. Derive that descriptor from the shared
    // vocabulary so the three price bases keep one definition of their units.
    private static readonly string AsrUnitsDescriptor =
        string.Join("|", ShortlistCompareVocabularies.AsrUnits);
    private static readonly string AsrUnitMapValue = AsrUnitsDescriptor + "|null";

    private const string AskingPriceNote =
        "Advertised, unverified seller statement; compared side by side, never treated as registered value.";
    private const string RegistrationConsiderationNote =
        "Independent registered-consideration disclosure; null where the synthetic fixture has none.";
    private const string AsrGuidanceNote =
        "Informational rate only; not used to infer consideration, market value or title.";
    private const string CrossLocalityNote =
        "Web locality ids are compared as declared. No equivalence is asserted between web pcmc and mobile wakad, or web pune and mobile hinjawadi.";
    private const string UnknownListingMessage =
        "Listing identifier is not available in this preview.";

    public ShortlistCompareService(IShortlistCompareRead reader) =>
        this.reader = reader ?? throw new ArgumentNullException(nameof(reader));

    public async ValueTask<ShortlistCompareResult> CompareAsync(
        CompareRequest? request, CancellationToken cancellationToken = default)
    {
        var validation = ShortlistAndCompareValidator.ValidateCompare(request);
        if (!validation.IsValid)
            return ShortlistCompareResult.Failure(validation.Error!);

        cancellationToken.ThrowIfCancellationRequested();
        var query = validation.Value!;
        var projections = await reader.ReadAsync(query.ListingIds, cancellationToken);

        // The validator admits only the five known synthetic fixtures. A reader
        // gap is still a bounded, client-safe unknown-id outcome: no partial
        // columns, no fabricated substitute and no echo of the requested id.
        if (projections.Count != query.ListingIds.Count || projections.Any(p => p is null))
            return ShortlistCompareResult.Failure(new ShortlistCompareError(
                ShortlistCompareErrorCodes.UnknownListingId, UnknownListingMessage));

        var columns = projections.Select(p => p!).ToArray();
        var units = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["askingPrice"] = ShortlistCompareLimits.MoneyUnit,
            ["registrationConsideration"] = ShortlistCompareLimits.MoneyUnit,
            ["asrGuidance"] = AsrUnitMapValue,
        };

        // Only distinct declared localities are named. A single-locality or
        // repeated-locality comparison carries no cross-locality disclosure and
        // never invents an equivalence between web and mobile vocabularies.
        var localities = columns.Select(c => c.Locality.Id)
            .Distinct(StringComparer.Ordinal).ToArray();
        var crossLocality = localities.Length > 1
            ? new CompareCrossLocality(localities, CrossLocalityNote)
            : null;

        return ShortlistCompareResult.Success(new CompareResponse(
            ShortlistCompareLimits.Currency,
            units,
            columns,
            ShortlistCompareLimits.PriceBasisIndependence,
            ComparativeNotes(),
            crossLocality,
            CompareEnvelopeProvenance.Synthetic()));
    }

    // Descriptive disclosures, one per independent price basis. No figure is
    // derived from an absent value and no market value, title or verification
    // claim is produced by this read-only projection.
    private static CompareComparativeNote[] ComparativeNotes() =>
    [
        new("askingPrice", ShortlistCompareLimits.MoneyUnit, AskingPriceNote),
        new("registrationConsideration", ShortlistCompareLimits.MoneyUnit, RegistrationConsiderationNote),
        new("asrGuidance", AsrUnitsDescriptor, AsrGuidanceNote),
    ];
}

// Either the bounded comparison payload or a single client-safe error. A success
// carries no error and a failure carries no partial comparison data.
public sealed record ShortlistCompareResult(CompareResponse? Response, ShortlistCompareError? Error)
{
    public static ShortlistCompareResult Success(CompareResponse response) => new(response, null);
    public static ShortlistCompareResult Failure(ShortlistCompareError error) => new(null, error);
}
