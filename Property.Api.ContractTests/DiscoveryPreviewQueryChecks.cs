using System.Globalization;
using System.Text.Json.Nodes;
using Property.Api.Application;
using Property.Api.Domain;

// Focused NET-027 checks: exercise the real pure validator against the accepted
// NET-026 JSON examples plus explicit positive/negative and boundary cases.
public static class DiscoveryPreviewQueryChecks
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
            while (dir is not null && !File.Exists(Path.Combine(
                dir.FullName, "contracts", "api-preview", "DISCOVERY_PREVIEW_CONTRACT.json")))
            {
                dir = dir.Parent;
            }
            repoRoot = dir?.FullName;
        }
        if (string.IsNullOrWhiteSpace(repoRoot))
            throw new InvalidOperationException("NET026 contract not found; set PROPERTY_REPO_ROOT");
        var contractPath = Path.Combine(repoRoot, "contracts", "api-preview",
            "DISCOVERY_PREVIEW_CONTRACT.json");
        var contract = JsonNode.Parse(await File.ReadAllTextAsync(contractPath, cancellationToken))!;
        Check(contract["contract"]?.GetValue<string>() == "property-discovery-preview",
              "accepted NET026 discovery-preview contract loaded");

        static string? Raw(JsonNode? node)
        {
            if (node is null) return null;
            if (node is JsonValue value)
            {
                if (value.TryGetValue<long>(out var integer)) return integer.ToString(CultureInfo.InvariantCulture);
                if (value.TryGetValue<double>(out var number)) return number.ToString("R", CultureInfo.InvariantCulture);
            }
            return node.GetValue<string>();
        }

        // Every accepted request example must produce the expected validity and code.
        int exampleCount = 0;
        foreach (var entry in contract["examples"]!.AsArray())
        {
            var example = entry!.AsObject();
            if (example["direction"]?.GetValue<string>() != "request") continue;
            var op = example["op"]!.GetValue<string>();
            var id = example["id"]!.GetValue<string>();
            var payload = example["payload"]!.AsObject();
            var expect = example["expect"]!.AsObject();
            var expectedValid = expect["valid"]!.GetValue<bool>();
            var expectedCode = Raw(expect["errorCode"]);

            bool valid;
            string? actualCode;
            if (op == "search")
            {
                var request = new DiscoverySearchRequest(
                    Raw(payload["vocabulary"]), Raw(payload["locality"]), Raw(payload["propertyType"]),
                    Raw(payload["propertyClass"]), Raw(payload["budgetMin"]), Raw(payload["budgetMax"]),
                    Raw(payload["page"]), Raw(payload["pageSize"]), Raw(payload["lang"]));
                var result = DiscoveryPreviewQueryValidator.ValidateSearch(request);
                valid = result.IsValid;
                actualCode = result.Error?.Code;
            }
            else if (op == "details")
            {
                var request = new DiscoveryDetailRequest(
                    Raw(payload["vocabulary"]), Raw(payload["listingId"]), Raw(payload["lang"]));
                var result = DiscoveryPreviewQueryValidator.ValidateDetail(request);
                valid = result.IsValid;
                actualCode = result.Error?.Code;
            }
            else continue;

            exampleCount++;
            Check(valid == expectedValid, "NET026 request example " + id + " validity");
            Check(actualCode == expectedCode, "NET026 request example " + id + " error code");
        }
        Check(exampleCount == 12, "all 12 accepted NET026 request examples exercised");

        // App-owned constants must mirror the accepted contract, not invent values.
        void CheckArray(string[] actual, JsonNode? node, string label)
        {
            var expected = node!.AsArray().Select(item => item!.GetValue<string>()).ToArray();
            Check(actual.SequenceEqual(expected), label);
        }

        var constraints = contract["constraints"]!.AsObject();
        var pagination = constraints["pagination"]!.AsObject();
        Check(DiscoveryPreviewLimits.PageDefault == pagination["pageDefault"]!.GetValue<int>(), "page default matches contract");
        Check(DiscoveryPreviewLimits.PageMin == pagination["pageMin"]!.GetValue<int>(), "page minimum matches contract");
        Check(DiscoveryPreviewLimits.PageSizeDefault == pagination["pageSizeDefault"]!.GetValue<int>(), "page-size default matches contract");
        Check(DiscoveryPreviewLimits.PageSizeMin == pagination["pageSizeMin"]!.GetValue<int>(), "page-size minimum matches contract");
        Check(DiscoveryPreviewLimits.PageSizeMax == pagination["pageSizeMax"]!.GetValue<int>(), "page-size maximum matches contract");

        var money = constraints["money"]!.AsObject();
        Check(money["integerRupees"]!.GetValue<bool>() && money["finiteRequired"]!.GetValue<bool>(), "money is integer and finite by contract");
        Check(DiscoveryPreviewLimits.MoneyMinInr == money["minValue"]!.GetValue<long>(), "money minimum matches contract");
        Check(DiscoveryPreviewLimits.MoneyMaxAbsoluteInr == money["maxAbsolute"]!.GetValue<long>(), "money maximum matches contract");

        var vocabularies = constraints["vocabularies"]!.AsObject();
        CheckArray(DiscoveryPreviewVocabularies.CanonicalLocalities, vocabularies["canonical"]?["locality"], "canonical localities match contract");
        CheckArray(DiscoveryPreviewVocabularies.PropertyTypes, vocabularies["canonical"]?["propertyType"], "property types match contract");
        CheckArray(DiscoveryPreviewVocabularies.PropertyClasses, vocabularies["canonical"]?["propertyClass"], "property classes match contract");
        CheckArray(DiscoveryPreviewVocabularies.WebLocalities, vocabularies["web"]?["locality"], "web localities match contract");
        CheckArray(DiscoveryPreviewVocabularies.MobileLocalities, vocabularies["mobile"]?["locality"], "mobile localities match contract");
        CheckArray(DiscoveryPreviewVocabularies.Locales, constraints["locale"]?["allowed"], "supported locales match contract");
        CheckArray(DiscoveryPreviewErrorCodes.All, constraints["errorCodes"], "validator emits exactly the accepted error-code set");

        var units = contract["units"]!.AsObject();
        Check(units["currency"]!.GetValue<string>() == DiscoveryPreviewLimits.Currency, "INR currency unit matches contract");
        Check(units["moneyBaseUnit"]!.GetValue<string>() == DiscoveryPreviewLimits.MoneyUnit, "rupee base unit matches contract");
        Check(units["carpetAreaUnit"]!.GetValue<string>() == DiscoveryPreviewLimits.CarpetAreaUnit, "carpet area unit matches contract");
        Check(units["landAreaUnit"]!.GetValue<string>() == DiscoveryPreviewLimits.LandAreaUnit, "land area unit matches contract");
        CheckArray(DiscoveryPreviewVocabularies.AsrUnits, units["asrUnits"], "ASR units match contract");
        Check(contract["redaction"]!["marker"]!.GetValue<string>() == DiscoveryPreviewLimits.RedactionMarker, "redaction marker matches contract");

        var fixtures = contract["provenance"]!["sourceFixtureIds"]!.AsArray()
            .Select(item => item!.GetValue<string>()).ToArray();
        Check(DiscoveryPreviewVocabularies.KnownSyntheticListingIds.All(fixtures.Contains),
              "known synthetic identifiers are all contract fixture identifiers");
        Check(DiscoveryPreviewLimits.MinCohortSampleN ==
              constraints["coverage"]!["minCohortSampleN"]!.GetValue<int>(), "cohort suppression threshold matches contract");

        var observedFailures = new List<DiscoveryValidationResult<DiscoverySearchQuery>>();

        void SearchCase(string label, DiscoverySearchRequest? request, string? expectedCode)
        {
            var result = DiscoveryPreviewQueryValidator.ValidateSearch(request);
            if (expectedCode is null)
            {
                Check(result.IsValid, label + " accepted");
                Check(result.Error is null, label + " has no error envelope");
            }
            else
            {
                Check(!result.IsValid && result.Error?.Code == expectedCode, label + " rejected as " + expectedCode);
                Check(result.Value is null, label + " yields no normalized query");
                observedFailures.Add(result);
            }
        }

        SearchCase("null search request uses bounded defaults", null, null);
        SearchCase("empty search request", new(null, null, null, null, null, null, null, null, null), null);
        SearchCase("page-size upper bound accepted", new("web", null, null, null, null, null, "1", "24", "en"), null);
        SearchCase("page-size above bound rejected", new("web", null, null, null, null, null, "1", "25", "en"),
            DiscoveryPreviewErrorCodes.InvalidPageSize);
        SearchCase("non-numeric page rejected", new("web", null, null, null, null, null, "x", "12", "en"),
            DiscoveryPreviewErrorCodes.InvalidPage);
        SearchCase("non-numeric page size rejected", new("web", null, null, null, null, null, "1", "x", "en"),
            DiscoveryPreviewErrorCodes.InvalidPageSize);
        SearchCase("budget maximum boundary accepted", new("web", null, null, null, null, "1000000000000", "1", "12", "en"), null);
        SearchCase("budget overflow rejected", new("web", null, null, null, null, "1000000000001", "1", "12", "en"),
            DiscoveryPreviewErrorCodes.InvalidBudgetTooLarge);
        SearchCase("exponent overflow rejected", new("web", "pune", null, null, "1e30", null, "1", "12", "en"),
            DiscoveryPreviewErrorCodes.InvalidBudgetTooLarge);
        SearchCase("NaN budget rejected", new("web", null, null, null, "NaN", null, "1", "12", "en"),
            DiscoveryPreviewErrorCodes.InvalidBudgetNonFinite);
        SearchCase("Infinity budget rejected", new("web", null, null, null, "Infinity", null, "1", "12", "en"),
            DiscoveryPreviewErrorCodes.InvalidBudgetNonFinite);
        SearchCase("malformed budget rejected", new("web", null, null, null, "not-a-number", null, "1", "12", "en"),
            DiscoveryPreviewErrorCodes.InvalidBudgetNonFinite);
        SearchCase("fractional rupees rejected", new("web", null, null, null, "1.5", null, "1", "12", "en"),
            DiscoveryPreviewErrorCodes.InvalidBudgetNonFinite);
        SearchCase("negative maximum rejected", new("web", null, null, null, null, "-5", "1", "12", "en"),
            DiscoveryPreviewErrorCodes.InvalidBudgetNegative);
        SearchCase("reversed budget rejected", new("web", "pune", "apartment", null, "9000000", "1000000", "1", "12", "en"),
            DiscoveryPreviewErrorCodes.InvalidBudgetRange);
        SearchCase("unknown property type rejected", new("web", "pune", "penthouse", null, null, null, "1", "12", "en"),
            DiscoveryPreviewErrorCodes.InvalidPropertyType);
        SearchCase("unknown property class rejected", new("mobile", "wakad", null, "Studio", null, null, "1", "12", null),
            DiscoveryPreviewErrorCodes.InvalidPropertyClass);
        SearchCase("mobile locality on web rejected", new("web", "wakad", null, null, null, null, "1", "12", "en"),
            DiscoveryPreviewErrorCodes.InvalidLocality);
        SearchCase("web locality on mobile rejected", new("mobile", "pune", null, null, null, null, "1", "12", null),
            DiscoveryPreviewErrorCodes.InvalidLocality);
        SearchCase("unsupported language rejected", new("web", null, null, null, null, null, "1", "12", "hi"),
            DiscoveryPreviewErrorCodes.InvalidLocale);
        SearchCase("Marathi token accepted as draft", new("web", null, null, null, null, null, "1", "12", "mr"), null);
        SearchCase("mobile all-locality accepted", new("mobile", "all", null, "Residential Apartment", "0", "10000000", "1", "12", null), null);

        void DetailCase(string label, DiscoveryDetailRequest? request, string? expectedCode)
        {
            var result = DiscoveryPreviewQueryValidator.ValidateDetail(request);
            if (expectedCode is null)
            {
                Check(result.IsValid && result.Value is not null, label + " accepted");
            }
            else
            {
                Check(!result.IsValid && result.Error?.Code == expectedCode, label + " rejected as " + expectedCode);
                Check(result.Value is null, label + " yields no normalized query");
            }
        }

        DetailCase("null detail request", null, DiscoveryPreviewErrorCodes.InvalidListingId);
        DetailCase("empty detail identifier", new("web", "", "en"), DiscoveryPreviewErrorCodes.InvalidListingId);
        DetailCase("path traversal identifier", new("web", "../../etc/passwd", "en"), DiscoveryPreviewErrorCodes.InvalidListingId);
        DetailCase("null-byte identifier", new("web", "a\0b", "en"), DiscoveryPreviewErrorCodes.InvalidListingId);
        DetailCase("overlong identifier", new("web", new string('a', 65), "en"), DiscoveryPreviewErrorCodes.InvalidListingId);
        DetailCase("unknown well-formed identifier", new("web", "does-not-exist", "en"), DiscoveryPreviewErrorCodes.UnknownListingId);
        DetailCase("known synthetic fixture identifier", new("mobile", "fixture-pune-office-02", null), null);
        DetailCase("detail unsupported language", new("web", "listing-1", "hi"), DiscoveryPreviewErrorCodes.InvalidLocale);

        // Errors are bounded, client-safe and never carry private or diagnostic data.
        foreach (var result in observedFailures)
        {
            var error = result.Error!;
            Check(error.ClientSafe && DiscoveryPreviewErrorCodes.All.Contains(error.Code),
                  "error " + error.Code + " is client-safe and in the accepted set");
            var message = error.Message;
            Check(!message.Contains("Exception", StringComparison.OrdinalIgnoreCase)
                  && !message.Contains("StackTrace", StringComparison.OrdinalIgnoreCase)
                  && !message.Contains("property-api", StringComparison.OrdinalIgnoreCase)
                  && !message.Contains('/') && !message.Contains('\\') && !message.Contains('@'),
                  "error " + error.Code + " message has no diagnostic or private detail");
        }

        // Independent nullable source states: absence is null, never zero or derived.
        var provenance = PreviewProvenance.Synthetic("listing-1");
        Check(provenance.Kind == DiscoveryPreviewLimits.SyntheticProvenanceKind
              && provenance.NotLive && provenance.NoSourceRightsClaim,
              "preview provenance is explicit synthetic, not live and makes no source-rights claim");

        var absentAsking = new DiscoveryPreviewItem("listing-1", "Synthetic Pune apartment listing", "pune",
            "Residential Apartment", null, 7_200_000, AsrGuidance.None(), "unavailable", provenance);
        Check(absentAsking.AskingPrice is null && absentAsking.RegistrationConsideration == 7_200_000,
              "absent asking price stays null while consideration is independent");
        Check(absentAsking.AsrGuidance is not null && absentAsking.AsrGuidance.AmountInr is null
              && absentAsking.AsrGuidance.Unit is null, "unavailable ASR has null amount and unit");

        var absentConsideration = new DiscoveryPreviewItem("listing-1", "Synthetic Pune apartment listing", "pune",
            "Residential Apartment", 7_500_000, null,
            new AsrGuidance(AsrGuidance.Available, 6_800_000, DiscoveryPreviewLimits.AsrUnitPerCarpetSqft,
                "2026-04-01T00:00:00.000Z"), "available", provenance);
        Check(absentConsideration.AskingPrice == 7_500_000 && absentConsideration.RegistrationConsideration is null,
              "absent consideration stays null while asking price is independent");
        Check(absentConsideration.AsrGuidance is not null && absentConsideration.AsrGuidance.AmountInr == 6_800_000,
              "available ASR keeps its own bounded value");
        Check(new MarketComparison("SUPPRESSED", null, 4, "Cohort below minimum").Value is null,
              "suppressed market value is null, not zero");

        return checks;
    }
}
