using System.Text.Json;
using System.Text.Json.Nodes;
using Property.Api.Application;
using Property.Api.Domain;
using Property.Api.Infrastructure;

// Focused MHP-NET-038 checks: drive the real application service through the
// accepted NET036 contract examples using the real synthetic catalogue adapter.
// They prove the projection, independent money disclosures, synthetic
// provenance, missing/unavailable status, bounded unknown-id errors, cancellation
// and catalogue immutability. No HTTP registration, identity, provider,
// persistence or live data is exercised here (NET039 owns the endpoint slice).
public static class ShortlistCompareServiceChecks
{
    private static readonly JsonSerializerOptions WireJson = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    public static async Task<int> RunAsync(CancellationToken cancellationToken = default)
    {
        int checks = 0;
        void Check(bool condition, string label)
        {
            if (!condition) throw new InvalidOperationException(label);
            checks++;
            Console.WriteLine($"PASS {label}");
        }

        string? repoRoot = Environment.GetEnvironmentVariable("PROPERTY_REPO_ROOT");
        if (string.IsNullOrWhiteSpace(repoRoot))
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "contracts", "api-preview", "SHORTLIST_AND_COMPARE_PREVIEW_CONTRACT.json")))
                dir = dir.Parent;
            repoRoot = dir?.FullName;
        }
        if (string.IsNullOrWhiteSpace(repoRoot))
            throw new InvalidOperationException("NET036 contract not found; set PROPERTY_REPO_ROOT");
        var contractPath = Path.Combine(repoRoot, "contracts", "api-preview",
            "SHORTLIST_AND_COMPARE_PREVIEW_CONTRACT.json");
        var contract = JsonNode.Parse(await File.ReadAllTextAsync(contractPath, cancellationToken))!;
        Check(contract["contract"]?.GetValue<string>() == "property-shortlist-and-compare-preview",
              "accepted NET036 shortlist-and-compare contract loaded");
        Check(contract["story"]?.GetValue<string>() == "MHP-NET-036", "contract story is the accepted predecessor");

        static string? Raw(JsonNode? node)
        {
            if (node is null) return null;
            if (node is JsonValue value)
            {
                if (value.TryGetValue<string>(out var text)) return text;
                if (value.TryGetValue<long>(out var integer))
                    return integer.ToString(System.Globalization.CultureInfo.InvariantCulture);
            }
            return null;
        }

        static IReadOnlyList<string?>? Ids(JsonNode? node) =>
            node is JsonArray array
                ? array.Select(item => item is null ? null : Raw(item)).ToArray()
                : null;

        static string[] UnknownKeys(JsonObject payload, string[] allowed) =>
            payload.Select(pair => pair.Key)
                   .Where(key => !allowed.Contains(key, StringComparer.Ordinal))
                   .ToArray();

        JsonNode? FourResponse(string id)
        {
            foreach (var entry in contract["examples"]!.AsArray())
            {
                var example = entry!.AsObject();
                if (example["id"]?.GetValue<string>() == id)
                    return example["payload"];
            }
            return null;
        }

        var service = new ShortlistCompareService(new SyntheticShortlistCompareRead());

        // The accepted four-column response example is the golden payload. Drive
        // the service with exactly its listing ids and compare serialized JSON.
        var fourExample = FourResponse("compare-resp-valid-max-four");
        Check(fourExample is not null, "accepted four-column response example present");
        var fourIds = fourExample!["columns"]!.AsArray()
            .Select(c => c!["listingId"]!.GetValue<string>()).ToArray();
        Check(fourIds.SequenceEqual(["listing-1", "listing-2", "listing-3", "listing-4"]),
              "four-column example uses the bounded synthetic fixture ids");
        var four = await service.CompareAsync(new CompareRequest(fourIds, "en"), cancellationToken);
        Check(four.Error is null && four.Response is not null,
              "four-column comparison succeeds with no error envelope");
        var fourJson = JsonSerializer.Serialize(four.Response!, WireJson);
        Check(JsonNode.DeepEquals(JsonNode.Parse(fourJson), fourExample),
              "four-column response matches the accepted NET036 example exactly");

        // Separate price-basis disclosures and independent null money per column.
        var columns = four.Response!.Columns;
        Check(columns.Length == fourIds.Length, "one column per requested id in request order");
        Check(columns[0].AskingPrice == 7_500_000 && columns[0].RegistrationConsideration == 7_200_000
              && columns[0].AsrGuidance is { State: "AVAILABLE", AmountInr: 6_800_000,
                  Unit: DiscoveryPreviewLimits.AsrUnitPerCarpetSqft },
              "listing-1 carries three independent present INR price bases");
        Check(columns[1].RegistrationConsideration is null
              && columns[1].AsrGuidance is { AmountInr: 8_100_000 }
              && columns[1].Coverage == ShortlistCompareLimits.CoverageUnavailable,
              "missing consideration stays null without erasing ASR or forcing availability");
        Check(columns[2].PropertyType == "villa" && columns[2].PropertyClass is null,
              "villa keeps its web type and records no invented mobile class");
        Check(columns[3].AsrGuidance?.Unit == DiscoveryPreviewLimits.AsrUnitPerLandSqm
              && columns[3].RegistrationConsideration is null,
              "plot ASR uses land unit while consideration stays independently absent");
        Check(columns.All(c => c.Provenance.Kind == ShortlistCompareLimits.SyntheticProvenanceKind
              && c.Provenance.NotLive && c.Provenance.NoSourceRightsClaim
              && c.Provenance.SourceFixtureId == c.ListingId),
              "every column carries matching synthetic provenance with its fixture id");
        Check(four.Response.Provenance.NotLive && four.Response.Provenance.NoSourceRightsClaim
              && four.Response.Provenance.NoPersistence,
              "envelope provenance is explicit synthetic and denies persistence");

        // Units map and three separate comparative disclosures.
        Check(four.Response.Currency == ShortlistCompareLimits.Currency
              && four.Response.Units["askingPrice"] == ShortlistCompareLimits.MoneyUnit
              && four.Response.Units["registrationConsideration"] == ShortlistCompareLimits.MoneyUnit,
              "envelope declares INR and per-field rupee units");
        Check(four.Response.ComparativeNotes.Select(n => n.Field).SequenceEqual(
                  ["askingPrice", "registrationConsideration", "asrGuidance"]),
              "three independent price-basis disclosures are returned separately");
        Check(four.Response.CrossLocality is not null
              && four.Response.CrossLocality.LocalitiesCompared.SequenceEqual(["pune", "pcmc"]),
              "cross-locality disclosure names only the distinct declared web localities");
        Check(four.Response.PriceBasisIndependence.Contains("independent", StringComparison.OrdinalIgnoreCase),
              "price-basis independence statement is present");

        // Single-item missing-money example: null/unavailable, never zero or copied.
        var missingExample = FourResponse("compare-resp-missing-money-not-zero");
        Check(missingExample is not null, "accepted missing-money response example present");
        var single = await service.CompareAsync(new CompareRequest(["listing-5"], "en"), cancellationToken);
        Check(single.Error is null && single.Response is not null && single.Response.Columns.Length == 1,
              "single-item comparison succeeds with one column");
        var singleColumn = single.Response!.Columns[0];
        Check(singleColumn.AskingPrice == 13_000_000 && singleColumn.RegistrationConsideration is null
              && singleColumn.AsrGuidance is null
              && singleColumn.Coverage == ShortlistCompareLimits.CoverageUnavailable,
              "missing consideration and ASR are null/unavailable, never zero or inferred");
        Check(singleColumn.RegistrationConsideration != 0 && singleColumn.AsrGuidance is not { AmountInr: 0 }
              && single.Response.CrossLocality is null,
              "no false zero and no cross-locality note for a single-locality comparison");
        Check(singleColumn.Provenance.SourceFixtureId == "listing-5",
              "single missing-money column carries its own synthetic provenance");

        // Every accepted request example must be consumed by the real service,
        // proving validation is wired in rather than bypassed by the projection.
        int requestExamples = 0;
        foreach (var entry in contract["examples"]!.AsArray())
        {
            var example = entry!.AsObject();
            if (example["direction"]?.GetValue<string>() != "request") continue;
            var payload = example["payload"]!.AsObject();
            var expect = example["expect"]!.AsObject();
            var expectedValid = expect["valid"]!.GetValue<bool>();
            var request = new CompareRequest(
                Ids(payload["listingIds"]), Raw(payload["lang"]),
                UnknownKeys(payload, ShortlistCompareVocabularies.RequestFields));
            var outcome = await service.CompareAsync(request, cancellationToken);
            Check((outcome.Response is not null) == expectedValid,
                  example["id"] + " service validity matches accepted example");
            Check(outcome.Error?.Code == Raw(expect["errorCode"]),
                  example["id"] + " service error code matches accepted example");
            if (outcome.Error is not null)
                Check(outcome.Response is null && outcome.Error.ClientSafe,
                      example["id"] + " failure carries no partial payload and is client-safe");
            requestExamples++;
        }
        Check(requestExamples == 10, "all 10 accepted request examples drive the service");

        // A well-formed uncatalogued id and a missing reader projection are both
        // bounded client-safe errors, never an arbitrary fixture or partial data.
        var unknown = await service.CompareAsync(new CompareRequest(["does-not-exist"], "en"), cancellationToken);
        Check(unknown.Error?.Code == ShortlistCompareErrorCodes.UnknownListingId
              && unknown.Response is null,
              "uncatalogued id yields a safe unknown-id error with no comparison payload");
        var stubService = new ShortlistCompareService(new MissingFixtureRead());
        var missingProjection = await stubService.CompareAsync(new CompareRequest(["listing-1"], "en"), cancellationToken);
        Check(missingProjection.Error?.Code == ShortlistCompareErrorCodes.UnknownListingId
              && missingProjection.Response is null,
              "reader gap is a safe unknown-id outcome, not a fabricated column");
        var emptyStub = new ShortlistCompareService(new EmptyFixtureRead());
        var emptyProjection = await emptyStub.CompareAsync(new CompareRequest(["listing-1"], "en"), cancellationToken);
        Check(emptyProjection.Error?.Code == ShortlistCompareErrorCodes.UnknownListingId
              && emptyProjection.Response is null,
              "reader count mismatch is a safe unknown-id outcome");

        // The catalogue never hands out its stored arrays; caller mutation cannot
        // change a later read.
        var reader = new SyntheticShortlistCompareRead();
        var firstRead = await reader.ReadAsync(["listing-1"], cancellationToken);
        var before = string.Join("|", firstRead[0]!.EvidenceLimitations);
        firstRead[0]!.EvidenceLimitations[0] = "tampered";
        var secondRead = await reader.ReadAsync(["listing-1"], cancellationToken);
        Check(string.Join("|", secondRead[0]!.EvidenceLimitations) == before && before != "tampered",
              "caller mutation cannot alter the immutable fixture catalogue");

        // Cancellation is observed after validation and before/around the read.
        using (var cancellation = new CancellationTokenSource())
        {
            cancellation.Cancel();
            try
            {
                await service.CompareAsync(new CompareRequest(["listing-1"], "en"), cancellation.Token);
                throw new InvalidOperationException("Cancellation was ignored by comparison service");
            }
            catch (OperationCanceledException) { Check(true, "comparison service honors pre-cancelled token"); }
        }

        // Non-vacuity: outcomes and columns are distinguishable.
        Check(four.Response is not null && unknown.Response is null,
              "non-vacuity: valid comparison is distinguishable from unknown-id error");
        Check(columns[0].AskingPrice != columns[1].AskingPrice
              && columns[1].RegistrationConsideration != columns[2].RegistrationConsideration,
              "non-vacuity: columns carry distinct per-fixture projections");

        return checks;
    }
}

// Test-only read stubs for the defensive service paths. These are plain port
// implementations, never authorization switches or production registrations.
sealed class MissingFixtureRead : IShortlistCompareRead
{
    public ValueTask<IReadOnlyList<CompareColumn?>> ReadAsync(
        IReadOnlyList<string> listingIds, CancellationToken cancellationToken) =>
        ValueTask.FromResult<IReadOnlyList<CompareColumn?>>([null]);
}

sealed class EmptyFixtureRead : IShortlistCompareRead
{
    public ValueTask<IReadOnlyList<CompareColumn?>> ReadAsync(
        IReadOnlyList<string> listingIds, CancellationToken cancellationToken) =>
        ValueTask.FromResult<IReadOnlyList<CompareColumn?>>([]);
}
