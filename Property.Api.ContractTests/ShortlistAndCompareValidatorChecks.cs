using System.Text.Json.Nodes;
using Property.Api.Application;
using Property.Api.Domain;

// Focused MHP-NET-037 checks: exercise the real pure validator against every
// accepted NET036 request example plus explicit positive/negative, precedence
// and boundary cases, and prove the result models preserve independent null
// money and synthetic provenance. No HTTP registration, persistence, identity
// or provider is exercised here.
public static class ShortlistAndCompareValidatorChecks
{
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
            {
                dir = dir.Parent;
            }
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
                if (value.TryGetValue<long>(out var integer)) return integer.ToString(System.Globalization.CultureInfo.InvariantCulture);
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

        var observedErrors = new List<ShortlistCompareError>();
        int requestExamples = 0;
        foreach (var entry in contract["examples"]!.AsArray())
        {
            var example = entry!.AsObject();
            if (example["direction"]?.GetValue<string>() != "request") continue;
            var id = example["id"]!.GetValue<string>();
            if (example["payload"] is not JsonObject payload) continue;
            var expect = example["expect"]!.AsObject();
            var expectedValid = expect["valid"]!.GetValue<bool>();
            var expectedCode = Raw(expect["errorCode"]);

            var request = new CompareRequest(
                Ids(payload["listingIds"]),
                Raw(payload["lang"]),
                UnknownKeys(payload, ShortlistCompareVocabularies.RequestFields));
            var result = ShortlistAndCompareValidator.ValidateCompare(request);
            Check(result.IsValid == expectedValid, id + " validity");
            Check(result.Error?.Code == expectedCode, id + " error code");
            if (result.Error is not null) observedErrors.Add(result.Error);
            if (result.IsValid)
            {
                Check(result.Value!.ListingIds.Count == payload["listingIds"]!.AsArray().Count,
                      id + " preserves requested item count in order");
                Check(result.Value.Locale == (Raw(payload["lang"]) ?? ShortlistCompareLimits.DefaultLocale)
                        .ToLowerInvariant(),
                      id + " resolves locale to a supported value");
            }
            requestExamples++;
        }
        Check(requestExamples == 10, "all 10 request examples exercised");

        void CheckArray(string[] actual, JsonNode? node, string label)
        {
            var expected = node!.AsArray().Select(item => item!.GetValue<string>()).ToArray();
            Check(actual.SequenceEqual(expected), label);
        }

        var constraints = contract["operations"]![0]!["constraints"]!.AsObject();
        var itemCount = contract["operations"]![0]!["itemCount"]!.AsObject();
        Check(itemCount["min"]!.GetValue<int>() == ShortlistCompareLimits.MinItems, "min item count matches contract");
        Check(itemCount["max"]!.GetValue<int>() == ShortlistCompareLimits.MaxItems, "max item count matches contract");
        CheckArray(ShortlistCompareErrorCodes.All, constraints["errorCodes"], "exact accepted error-code set");
        var listingId = constraints["listingId"]!.AsObject();
        Check(listingId["maxLength"]!.GetValue<int>() == ShortlistCompareLimits.ListingIdMaxLength,
              "listing id max length matches contract");
        Check(listingId["duplicateOutcome"]!.GetValue<string>() == ShortlistCompareErrorCodes.DuplicateListingId,
              "duplicate outcome code matches contract");
        Check(listingId["unknownIdOutcome"]!.GetValue<string>() == ShortlistCompareErrorCodes.UnknownListingId,
              "unknown id outcome code matches contract");
        Check(listingId["hostileIdOutcome"]!.GetValue<string>() == ShortlistCompareErrorCodes.InvalidListingId,
              "hostile id outcome code matches contract");
        var localeConstraint = constraints["locale"]!.AsObject();
        CheckArray(ShortlistCompareVocabularies.Locales, localeConstraint["allowed"], "supported locales match contract");
        Check(localeConstraint["default"]!.GetValue<string>() == ShortlistCompareLimits.DefaultLocale,
              "default locale matches contract");
        var money = constraints["money"]!.AsObject();
        Check(money["integerRupees"]!.GetValue<bool>() && money["finiteRequired"]!.GetValue<bool>(),
              "money is integer and finite by contract");
        Check(money["minValue"]!.GetValue<long>() == DiscoveryPreviewLimits.MoneyMinInr,
              "money minimum reuses the shared discovery-preview bound");
        Check(money["maxAbsolute"]!.GetValue<long>() == DiscoveryPreviewLimits.MoneyMaxAbsoluteInr,
              "money absolute cap reuses the shared discovery-preview bound");
        Check(money["falseZeroIsAbsent"]!.GetValue<bool>(), "false zero is absent by contract");

        var rejected = contract["operations"]![0]!["rejectedRequestFields"]!.AsObject();
        CheckArray(ShortlistCompareVocabularies.PrivateFields, rejected["contactAndPrivate"],
                   "private/contact/document fields match contract");
        CheckArray(ShortlistCompareVocabularies.MutationFields, rejected["mutation"],
                   "mutation/claim fields match contract");

        var units = contract["units"]!.AsObject();
        Check(units["currency"]!.GetValue<string>() == ShortlistCompareLimits.Currency, "INR currency matches contract");
        Check(units["askingPriceUnit"]!.GetValue<string>() == ShortlistCompareLimits.MoneyUnit,
              "asking price unit matches contract");
        Check(units["registrationConsiderationUnit"]!.GetValue<string>() == ShortlistCompareLimits.MoneyUnit,
              "registration consideration unit matches contract");
        CheckArray(ShortlistCompareVocabularies.AsrUnits, units["asrUnits"], "ASR units reuse shared vocabulary");
        var provenance = contract["provenance"]!.AsObject();
        Check(provenance["kind"]!.GetValue<string>() == ShortlistCompareLimits.SyntheticProvenanceKind,
              "synthetic provenance kind matches contract");
        Check(provenance["notLive"]!.GetValue<bool>() && provenance["noSourceRightsClaim"]!.GetValue<bool>()
              && provenance["noPersistence"]!.GetValue<bool>() && provenance["noContactCollection"]!.GetValue<bool>(),
              "provenance truth flags match contract");
        var boundary = contract["boundary"]!.AsObject();
        Check(boundary["runtimeEndpointInThisSlice"]!.GetValue<bool>() is false
              && boundary["noRuntimeEndpoint"]!.GetValue<bool>()
              && boundary["stateless"]!.GetValue<bool>() && boundary["readOnly"]!.GetValue<bool>(),
              "contract declares a stateless read-only slice with no runtime endpoint");

        static CompareRequest Req(string?[]? ids, string? lang = null, IReadOnlyList<string?>? unknown = null) =>
            new(ids, lang, unknown);

        void Case(string label, CompareRequest? request, string? expectedCode,
            string? expectedLocale = null, int? expectedItemCount = null)
        {
            var result = ShortlistAndCompareValidator.ValidateCompare(request);
            if (expectedCode is null)
            {
                Check(result.IsValid, label + " accepted");
                Check(result.Error is null, label + " has no error envelope");
                if (expectedLocale is not null)
                    Check(result.Value!.Locale == expectedLocale, label + " locale is " + expectedLocale);
                if (expectedItemCount is not null)
                    Check(result.Value!.ListingIds.Count == expectedItemCount, label + " item count");
            }
            else
            {
                Check(!result.IsValid && result.Error?.Code == expectedCode, label + " rejected as " + expectedCode);
                Check(result.Value is null, label + " yields no normalized query");
                if (result.Error is not null) observedErrors.Add(result.Error);
            }
        }

        Case("single fixture", Req(["listing-1"]), null, "en", 1);
        Case("four fixtures at capacity", Req(["listing-1", "listing-2", "listing-3", "listing-4"]),
             null, "en", 4);
        Case("five fixtures exceed capacity", Req(["listing-1", "listing-2", "listing-3", "listing-4", "listing-5"]),
             ShortlistCompareErrorCodes.InvalidItemCount);
        Case("empty array", Req([]), ShortlistCompareErrorCodes.InvalidItemCount);
        Case("null array", Req(null), ShortlistCompareErrorCodes.InvalidItemCount);
        Case("null request", null, ShortlistCompareErrorCodes.InvalidItemCount);
        Case("repeated id", Req(["listing-2", "listing-2"]), ShortlistCompareErrorCodes.DuplicateListingId);
        Case("case-variant duplicate", Req(["listing-1", "LISTING-1"]), ShortlistCompareErrorCodes.DuplicateListingId);
        Case("traversal id", Req(["listing-1", "../../etc/passwd"]), ShortlistCompareErrorCodes.InvalidListingId);
        Case("control-character id", Req(["listing-1", "listing-1\u0001"]), ShortlistCompareErrorCodes.InvalidListingId);
        Case("blank id", Req([""]), ShortlistCompareErrorCodes.InvalidListingId);
        Case("null id element", new CompareRequest([null], null, null), ShortlistCompareErrorCodes.InvalidListingId);
        Case("overlong id", Req([new string('a', 65)]), ShortlistCompareErrorCodes.InvalidListingId);
        Case("well-formed unknown id", Req(["listing-1", "does-not-exist"]), ShortlistCompareErrorCodes.UnknownListingId);

        foreach (var field in ShortlistCompareVocabularies.PrivateFields)
            Case("private field " + field, Req(["listing-1"], unknown: [field]),
                 ShortlistCompareErrorCodes.PrivateFieldsPresent);
        foreach (var field in ShortlistCompareVocabularies.MutationFields)
            Case("mutation field " + field, Req(["listing-1"], unknown: [field]),
                 ShortlistCompareErrorCodes.MutationFieldsRejected);
        Case("unknown field", Req(["listing-1"], unknown: ["debug"]), ShortlistCompareErrorCodes.UnknownField);
        Case("private field wins over mutation", Req(["listing-1"], unknown: ["ownerPhone", "status"]),
             ShortlistCompareErrorCodes.PrivateFieldsPresent);
        Case("mutation field wins over unknown", Req(["listing-1"], unknown: ["status", "x-custom"]),
             ShortlistCompareErrorCodes.MutationFieldsRejected);

        Case("marathi locale", Req(["listing-1"], "mr"), null, "mr", 1);
        Case("uppercase locale normalized", Req(["listing-1"], "EN"), null, "en", 1);
        Case("unsupported locale", Req(["listing-1"], "hi"), ShortlistCompareErrorCodes.InvalidLocale);
        Case("hostile locale", Req(["listing-1"], "../../etc/passwd"), ShortlistCompareErrorCodes.InvalidLocale);
        Case("regional locale rejected", Req(["listing-1"], "en-IN"), ShortlistCompareErrorCodes.InvalidLocale);

        // Structured result models: independent null money, explicit coverage,
        // provenance and units are preserved rather than flattened or zeroed.
        var column = new CompareColumn(
            "listing-2", "Synthetic Pune 3 BHK apartment preview",
            new CompareLocality("pune", "Pune", ShortlistCompareLimits.VocabularyWeb),
            "apartment", "Residential Apartment", 9_200_000, null, null,
            ShortlistCompareLimits.CoverageUnavailable,
            ["Synthetic fixture data; registered consideration is unavailable and not verified title."],
            PreviewProvenance.Synthetic("listing-2"));
        Check(column.AskingPrice == 9_200_000 && column.RegistrationConsideration is null
              && column.AsrGuidance is null, "three price bases stay independent and nullable");
        Check(column.Coverage == ShortlistCompareLimits.CoverageUnavailable
              && column.RegistrationConsideration != 0 && column.AsrGuidance is not { AmountInr: 0 },
              "absent money is null/unavailable, never false zero");
        Check(column.Provenance.SourceFixtureId == "listing-2" && column.Provenance.NotLive
              && column.Provenance.NoSourceRightsClaim && column.Provenance.Kind == ShortlistCompareLimits.SyntheticProvenanceKind,
              "per-column synthetic provenance carries its fixture id");
        var absentAsr = AsrGuidance.None();
        Check(absentAsr.AmountInr is null && absentAsr.Unit is null && absentAsr.EffectiveDate is null
              && absentAsr.State == AsrGuidance.Unavailable, "absent ASR is state-only with null amount/unit/date");
        var envelopeProvenance = CompareEnvelopeProvenance.Synthetic();
        Check(envelopeProvenance.NotLive && envelopeProvenance.NoSourceRightsClaim
              && envelopeProvenance.NoPersistence && envelopeProvenance.Kind == ShortlistCompareLimits.SyntheticProvenanceKind,
              "envelope provenance is explicit synthetic and denies persistence");
        var compareBoundary = CompareBoundary.Synthetic();
        Check(compareBoundary.Stateless && compareBoundary.ReadOnly && !compareBoundary.ShortlistSessionPersisted
              && !compareBoundary.ContactCollected && !compareBoundary.StorageWritesAllowed
              && !compareBoundary.PaidEnabled && compareBoundary.PersistenceState == ShortlistCompareLimits.PersistenceState,
              "boundary denies session, contact, storage and paid behavior");
        var response = new CompareResponse(
            ShortlistCompareLimits.Currency,
            new Dictionary<string, string>
            {
                ["askingPrice"] = ShortlistCompareLimits.MoneyUnit,
                ["registrationConsideration"] = ShortlistCompareLimits.MoneyUnit,
            },
            [column],
            ShortlistCompareLimits.PriceBasisIndependence,
            [new CompareComparativeNote("askingPrice", ShortlistCompareLimits.MoneyUnit, "Advertised, unverified.")],
            null,
            envelopeProvenance);
        Check(response.Currency == "INR" && response.Columns.Length == 1
              && response.Units["askingPrice"] == "INR_RUPEES"
              && response.PriceBasisIndependence.Contains("independent", StringComparison.OrdinalIgnoreCase),
              "comparison response envelope declares INR units and price-basis independence");

        // Non-vacuity: checks must discriminate each distinct outcome.
        Check(ShortlistAndCompareValidator.ValidateCompare(Req(["listing-1"])).IsValid
              != ShortlistAndCompareValidator.ValidateCompare(Req([])).IsValid,
              "non-vacuity: valid input is distinguishable from empty input");
        Check(ShortlistAndCompareValidator.ValidateCompare(Req(["listing-1", "listing-1"])).Error!.Code
              != ShortlistAndCompareValidator.ValidateCompare(Req(["listing-1", "unknown-id"])).Error!.Code,
              "non-vacuity: duplicate and unknown outcomes differ");
        Check(ShortlistAndCompareValidator.ValidateCompare(Req(["listing-1"], unknown: ["ownerPhone"])).Error!.Code
              != ShortlistAndCompareValidator.ValidateCompare(Req(["listing-1"], unknown: ["x-custom"])).Error!.Code,
              "non-vacuity: private and unknown field outcomes differ");
        Check(ShortlistAndCompareValidator.ValidateCompare(Req(["listing-1"], "hi")).Error!.Code
              != ShortlistAndCompareValidator.ValidateCompare(Req(["listing-1"], "en")).Error?.Code,
              "non-vacuity: invalid and supported locale outcomes differ");

        foreach (var error in observedErrors)
        {
            Check(error.ClientSafe && ShortlistCompareErrorCodes.All.Contains(error.Code),
                  "error " + error.Code + " is client-safe and in the accepted set");
            Check(!error.Message.Contains("Exception", StringComparison.OrdinalIgnoreCase)
                  && !error.Message.Contains("StackTrace", StringComparison.OrdinalIgnoreCase)
                  && !error.Message.Contains("property-api", StringComparison.OrdinalIgnoreCase)
                  && !error.Message.Contains("..", StringComparison.Ordinal)
                  && !error.Message.Contains('/') && !error.Message.Contains('\\')
                  && !error.Message.Contains('@') && !error.Message.Contains("passwd"),
                  "error " + error.Code + " message has no diagnostic or private detail");
        }

        return checks;
    }
}
