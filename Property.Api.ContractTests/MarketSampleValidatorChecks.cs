using System.Collections.Immutable;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using Property.Api.Application;
using Property.Api.Domain;

// Focused MHP-NET-102 checks: exercise the real typed market sample, raw
// request shape and pure validator against every closed MHP-NET-101 contract
// vocabulary plus valid, partial-payload, hostile-payload, non-coercion,
// no-echo, bounded-error and immutability cases. No HTTP endpoint, live source,
// provider, persistence, entitlement, property association or client cutover
// is exercised here; the later classifier, aggregation, service and HTTP slices
// consume the accepted typed request.
public static class MarketSampleValidatorChecks
{
    private static readonly string[] KnownLeafFields =
    [
        "request",
        "suppliedFieldNames",
        "scope",
        "window",
        "documents",
        "asOf",
        "locale",
        "propertyClass",
        "areaBasis",
        "geography",
        "sroCode",
        "district",
        "taluka",
        "locality",
        "from",
        "to",
        "documentId",
        "documentKey",
        "documentKind",
        "registrationDate",
        "consideration",
        "area",
        "sourceFixtureIds",
        "isBundle",
        "allocationStatus",
        "fractionalShare",
        "supersedes",
        "jointPartyCount",
        "amountInr",
        "currency",
        "availability",
        "value",
        "unit",
        "basis",
    ];

    public static async Task<int> RunAsync(CancellationToken cancellationToken = default)
    {
        int checks = 0;
        void Check(bool condition, string label)
        {
            if (!condition) throw new InvalidOperationException(label);
            checks++;
            Console.WriteLine($"PASS {label}");
        }

        static bool Echoes(string text, string value)
        {
            if (string.IsNullOrEmpty(value) || value.Length < 4) return false;
            var tokens = System.Text.RegularExpressions.Regex.Split(text, @"[^\p{L}\p{N}]+");
            if (tokens.Any(token => string.Equals(token, value, StringComparison.OrdinalIgnoreCase)))
                return true;
            return value.Length >= 6 && text.Contains(value, StringComparison.OrdinalIgnoreCase);
        }

        static string? RawString(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;

        static bool? RawBool(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<bool>(out var flag) ? flag : null;

        static string[] Strings(JsonNode? node) =>
            node!.AsArray().Select(item => item!.GetValue<string>()).ToArray();

        static JsonObject Object(JsonNode? node) => node!.AsObject();

        // ---------- contract parity ----------
        var repoRoot = Environment.GetEnvironmentVariable("PROPERTY_REPO_ROOT");
        if (string.IsNullOrWhiteSpace(repoRoot))
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir is not null
                   && !File.Exists(Path.Combine(dir.FullName, "contracts", "api-preview",
                       "MARKET_SAMPLE_PREVIEW_CONTRACT.json")))
            {
                dir = dir.Parent;
            }

            repoRoot = dir?.FullName;
        }

        if (string.IsNullOrWhiteSpace(repoRoot))
            throw new InvalidOperationException("MHP-NET-101 contract not found; set PROPERTY_REPO_ROOT");

        var contractPath = Path.Combine(repoRoot, "contracts", "api-preview",
            "MARKET_SAMPLE_PREVIEW_CONTRACT.json");
        var contract = Object(JsonNode.Parse(
            await File.ReadAllTextAsync(contractPath, cancellationToken)));

        Check(RawString(contract["contract"]) == MarketSampleLimits.Contract,
              "contract identity matches domain constant");
        Check(RawString(contract["story"]) == "MHP-NET-101",
              "contract names the accepted predecessor MHP-NET-101");
        Check(RawBool(contract["languageNeutral"]) is true
              && RawBool(contract["boundary"]?["runtimeEndpointInThisSlice"]) is false
              && RawBool(contract["boundary"]?["provenanceOnly"]) is true
              && RawBool(contract["boundary"]?["noRealInputs"]) is true
              && RawBool(contract["boundary"]?["noIngestionOfRealRecords"]) is true
              && RawBool(contract["boundary"]?["noSourceLicence"]) is true
              && RawBool(contract["boundary"]?["noPaidEntitlement"]) is true
              && RawBool(contract["boundary"]?["noDeployment"]) is true
              && RawBool(contract["boundary"]?["noRealMarketRecommendation"]) is true
              && RawBool(contract["boundary"]?["noDataRelease"]) is true
              && RawBool(contract["boundary"]?["noTitleInference"]) is true
              && RawBool(contract["boundary"]?["neverInferPropertyCount"]) is true
              && RawBool(contract["boundary"]?["noChangeToOriginalProductGates"]) is true,
              "contract boundary is provenance-only, synthetic and gate-preserving");

        var closedEnums = Object(contract["closedEnums"]);
        Check(Strings(closedEnums["documentKinds"]).SequenceEqual(MarketSampleLimits.DocumentKinds),
              "closed document kinds match the contract exactly");
        Check(Strings(closedEnums["nonSaleKinds"]).SequenceEqual(MarketSampleLimits.NonSaleKinds),
              "closed non-sale kinds match the contract exactly");
        Check(Strings(closedEnums["eligibleKinds"]).SequenceEqual(MarketSampleLimits.EligibleKinds),
              "closed eligible kinds match the contract exactly");
        Check(Strings(closedEnums["propertyClasses"]).SequenceEqual(MarketSampleLimits.PropertyClasses),
              "closed property classes match the contract exactly");
        Check(Strings(closedEnums["areaBases"]).SequenceEqual(MarketSampleLimits.AreaBases),
              "closed area bases match the contract exactly");
        Check(Strings(closedEnums["areaUnits"]).SequenceEqual(MarketSampleLimits.AreaUnits),
              "closed area units match the contract exactly");
        Check(Strings(closedEnums["considerationAvailability"]).SequenceEqual(MarketSampleLimits.ConsiderationAvailabilities),
              "closed consideration availability matches the contract exactly");
        Check(Strings(closedEnums["coverageStates"]).SequenceEqual(MarketSampleLimits.CoverageStates),
              "closed coverage states match the contract exactly");
        Check(Strings(closedEnums["countStates"]).SequenceEqual(MarketSampleLimits.CountStates),
              "closed count states match the contract exactly");
        Check(Strings(closedEnums["rateStates"]).SequenceEqual(MarketSampleLimits.RateStates),
              "closed rate states match the contract exactly");
        Check(Strings(closedEnums["asrStates"]).SequenceEqual(MarketSampleLimits.AsrStates),
              "closed ASR states match the contract exactly");
        Check(Strings(closedEnums["askingStates"]).SequenceEqual(MarketSampleLimits.AskingStates),
              "closed asking states match the contract exactly");
        Check(Strings(closedEnums["metricStates"]).SequenceEqual(MarketSampleLimits.MetricStates),
              "closed metric states match the contract exactly");
        Check(Strings(closedEnums["suppressionReasons"]).SequenceEqual(MarketSampleLimits.SuppressionReasons),
              "closed suppression reasons match the contract exactly");
        Check(Strings(closedEnums["eligibilityReasons"]).SequenceEqual(MarketSampleLimits.EligibilityReasons),
              "closed eligibility reasons match the contract exactly");
        Check(Strings(closedEnums["exampleClasses"]).SequenceEqual(MarketSampleLimits.ExampleClasses),
              "closed example classes match the contract exactly");
        Check(Strings(closedEnums["exampleDirections"]).SequenceEqual(MarketSampleLimits.ExampleDirections),
              "closed example directions match the contract exactly");
        Check(Strings(closedEnums["aggregationMetricKinds"]).SequenceEqual(MarketSampleLimits.AggregationMetricKinds),
              "closed aggregation metric kinds match the contract exactly");
        Check(Strings(closedEnums["errorCodes"]).SequenceEqual(MarketSampleErrorCodes.All),
              "closed error codes match the contract exactly, in order");
        Check(Strings(closedEnums["locales"]).SequenceEqual(MarketSampleLimits.SupportedLocales),
              "closed locales match the contract exactly");
        Check(closedEnums["httpStatuses"]!.AsArray().Select(item => item!.GetValue<int>())
                .SequenceEqual(MarketSampleLimits.HttpStatuses),
              "closed HTTP statuses match the contract exactly");

        var documentSchema = Object(contract["documentSchema"]);
        Check(Strings(documentSchema["required"]).SequenceEqual(new[]
        {
            "documentId",
            "documentKey",
            "documentKind",
            "registrationDate",
            "consideration",
            "area",
            "propertyClass",
            "geography",
            "sourceFixtureIds",
        }), "document required fields match the contract exactly");
        Check(Strings(documentSchema["forbiddenFields"]).SequenceEqual(MarketSampleLimits.ForbiddenFields),
              "document forbidden fields equal the private plus mutation/entitlement closed lists");
        Check(Strings(Object(contract["units"])["areaUnits"]).SequenceEqual(MarketSampleLimits.AreaUnits),
              "contract area units match the domain units");
        Check(RawString(Object(contract["units"])["currency"]) == MarketSampleLimits.ConsiderationCurrency,
              "contract currency is INR");
        Check(RawString(Object(contract["units"])["localePolicy"]?["default"]) == MarketSampleLimits.DefaultLocale,
              "contract locale default is en");
        Check(Strings(Object(contract["units"])["localePolicy"]?["rejected"]).SequenceEqual(new[] { "hi-IN" }),
              "contract rejects hi-IN without silent mapping");
        Check(RawString(Object(contract["units"])["proposedThresholds"]?["status"])
                == "SYNTHETIC_FIXTURE_PROPOSAL_NOT_APPROVED_METHODOLOGY",
              "contract threshold policy stays unapproved synthetic fixture proposal");
        Check(RawInt(Object(contract["units"])["proposedThresholds"]?["priceMinN"]) == 10
              && RawInt(Object(contract["units"])["proposedThresholds"]?["countMinN"]) == 5,
              "contract proposed thresholds are n>=10 price and n>=5 count");

        var documentFields = Object(documentSchema["fields"]);
        foreach (var required in Strings(documentSchema["required"]))
            Check(documentFields.ContainsKey(required), "document schema declares required field " + required);

        Check(contract["examples"]!.AsArray().Count == 5, "contract carries five response examples");
        Check(contract["goldens"]!.AsArray().Count == 13, "contract carries thirteen goldens");
        var scenarioIds = contract["fixtures"]!["scenarios"]!.AsArray()
            .Select(item => item!["id"]!.GetValue<string>()).ToArray();
        var exampleIds = contract["examples"]!.AsArray()
            .Select(item => item!["id"]!.GetValue<string>()).ToArray();
        Check(scenarioIds.SequenceEqual(exampleIds),
              "contract fixture scenario ids match the five example ids");

        // Every example carries synthetic provenance, a fixed asOf and no forbidden
        // or source-rights key at any depth.
        foreach (var exampleNode in contract["examples"]!.AsArray())
        {
            var example = Object(exampleNode);
            var payload = Object(example["payload"]);
            var provenance = Object(payload["provenance"]);
            Check(RawBool(provenance["notLive"]) is true
                  && RawBool(provenance["noSourceRightsClaim"]) is true
                  && RawBool(provenance["noOfficialValuationClaim"]) is true
                  && RawBool(provenance["noTitleApprovalClaim"]) is true
                  && RawBool(provenance["noLegalAdviceClaim"]) is true
                  && RawBool(provenance["noPriceInferenceClaim"]) is true,
                  example["id"]!.GetValue<string>() + " example carries all six provenance flags");
            Check(RawString(payload["asOf"]) is { Length: 24 }, example["id"]!.GetValue<string>() + " example carries a fixed asOf");
            WalkForbidden(payload, example["id"]!.GetValue<string>());
        }

        // ---------- raw input helpers ----------
        static MarketSampleGeographyInput Geography(
            string? sro = "SRO-PUNE-HAVELI-01",
            string? district = "Pune",
            string? taluka = "Haveli",
            string? locality = null,
            bool includeLocality = false,
            IEnumerable<string>? extra = null)
        {
            var names = new List<string> { "sroCode", "district", "taluka" };
            if (locality is not null || includeLocality)
                names.Add("locality");
            if (extra is not null)
                names.AddRange(extra);

            return new MarketSampleGeographyInput(
                names.ToArray(),
                true,
                sro,
                sro is not null,
                district,
                district is not null,
                taluka,
                taluka is not null,
                locality,
                locality is not null || includeLocality);
        }

        static MarketSampleConsiderationInput Consideration(
            double? amount,
            string availability,
            string currency = "INR",
            bool includeAmount = true,
            IEnumerable<string>? extra = null)
        {
            var names = new List<string> { "currency", "availability" };
            if (amount is not null || includeAmount)
                names.Add("amountInr");
            if (extra is not null)
                names.AddRange(extra);

            return new MarketSampleConsiderationInput(
                names.ToArray(),
                true,
                amount,
                amount is not null || includeAmount,
                currency,
                true,
                availability,
                true);
        }

        static MarketSampleAreaInput Area(
            string? valueText = null,
            double? valueNumber = null,
            string unit = "SqFt",
            string basis = "CARPET_SQFT",
            IEnumerable<string>? extra = null)
        {
            var textPresent = valueText is not null;
            var numberPresent = valueNumber is not null;
            if (!textPresent && !numberPresent)
                throw new ArgumentException("An area value representation is required.");

            var names = new List<string> { "value", "unit", "basis" };
            if (extra is not null)
                names.AddRange(extra);

            return new MarketSampleAreaInput(
                names.ToArray(),
                true,
                valueText,
                textPresent,
                valueNumber,
                numberPresent,
                unit,
                true,
                basis,
                true);
        }

        static MarketSampleDocumentInput Document(
            string documentId = "DOC-001",
            string documentKey = "KEY-001",
            string documentKind = "SALE_DEED",
            string registrationDate = "2026-03-01",
            double? amount = 7500000,
            string availability = "DISCLOSED",
            string currency = "INR",
            bool includeAmount = true,
            string? areaValue = "1200",
            double? areaNumber = null,
            string unit = "SqFt",
            string basis = "CARPET_SQFT",
            string propertyClass = "RESALE_FLAT",
            string? sro = "SRO-PUNE-HAVELI-01",
            string district = "Pune",
            string taluka = "Haveli",
            string? locality = null,
            bool includeLocality = false,
            string[]? fixtures = null,
            bool isBundle = false,
            string allocationStatus = "ALLOCATABLE",
            double? fractionalShare = null,
            string? supersedes = null,
            int jointPartyCount = 0,
            IEnumerable<string>? extra = null,
            IEnumerable<string>? extraConsideration = null,
            IEnumerable<string>? extraArea = null,
            IEnumerable<string>? extraGeography = null)
        {
            var resolvedFixtures = fixtures is null ? new[] { "SYN-MKT-001" } : fixtures;
            var effectiveAreaValue = areaNumber is not null ? null : areaValue;
            var consideration = Consideration(amount, availability, currency, includeAmount, extraConsideration);
            var area = Area(effectiveAreaValue, areaNumber, unit, basis, extraArea);
            var geography = Geography(sro, district, taluka, locality, includeLocality, extraGeography);

            var names = new List<string>
            {
                "documentId",
                "documentKey",
                "documentKind",
                "registrationDate",
                "consideration",
                "area",
                "propertyClass",
                "geography",
                "sourceFixtureIds",
                "isBundle",
                "allocationStatus",
                "jointPartyCount",
            };
            if (fractionalShare is not null)
                names.Add("fractionalShare");
            if (supersedes is not null)
                names.Add("supersedes");
            if (extra is not null)
                names.AddRange(extra);

            return new MarketSampleDocumentInput(
                names.ToArray(),
                true,
                documentId,
                true,
                documentKey,
                true,
                documentKind,
                true,
                registrationDate,
                true,
                consideration,
                true,
                area,
                true,
                propertyClass,
                true,
                geography,
                true,
                resolvedFixtures,
                true,
                isBundle,
                true,
                allocationStatus,
                true,
                fractionalShare,
                fractionalShare is not null,
                supersedes,
                supersedes is not null,
                jointPartyCount,
                true);
        }

        static MarketSampleScopeInput Scope(
            string propertyClass = "RESALE_FLAT",
            string areaBasis = "CARPET_SQFT",
            MarketSampleGeographyInput? geography = null,
            IEnumerable<string>? extra = null)
        {
            geography ??= Geography();
            var names = new List<string> { "propertyClass", "areaBasis", "geography" };
            if (extra is not null)
                names.AddRange(extra);

            return new MarketSampleScopeInput(
                names.ToArray(),
                true,
                propertyClass,
                true,
                areaBasis,
                true,
                geography,
                true);
        }

        static MarketSampleWindowInput Window(
            string from = "2026-01-01",
            string to = "2026-06-30",
            IEnumerable<string>? extra = null)
        {
            var names = new List<string> { "from", "to" };
            if (extra is not null)
                names.AddRange(extra);

            return new MarketSampleWindowInput(
                names.ToArray(),
                true,
                from,
                true,
                to,
                true);
        }

        static MarketSampleRequestInput Request(
            MarketSampleScopeInput? scope = null,
            MarketSampleWindowInput? window = null,
            ImmutableArray<MarketSampleDocumentInput>? documents = null,
            string? asOf = "2026-11-25T00:00:00.000Z",
            bool asOfPresent = true,
            string? locale = null,
            bool localePresent = false,
            IEnumerable<string>? extra = null)
        {
            scope ??= Scope();
            window ??= Window();
            var resolvedDocuments = documents ?? ImmutableArray.Create(Document());

            var names = new List<string> { "scope", "window", "documents", "asOf" };
            if (locale is not null || localePresent)
                names.Add("locale");
            if (extra is not null)
                names.AddRange(extra);

            return new MarketSampleRequestInput(
                names.ToArray(),
                true,
                scope,
                true,
                window,
                true,
                resolvedDocuments,
                true,
                asOf,
                asOfPresent,
                locale,
                localePresent);
        }

        static MarketSampleValidationResult Validate(MarketSampleRequestInput request) =>
            MarketSampleValidator.Validate(request);

        MarketSampleError DeniedError(MarketSampleRequestInput request)
        {
            var result = Validate(request);
            if (result.IsValid || result.Request is not null || result.Errors.Length != 1)
                throw new InvalidOperationException("Expected exactly one bounded denial");

            return result.Errors[0];
        }

        void CheckDenied(
            string label,
            MarketSampleRequestInput request,
            string code,
            string? expectedField = null,
            params string[] rejectedValues)
        {
            var error = DeniedError(request);
            Check(!Validate(request).IsValid && Validate(request).Request is null,
                  label + " returns a denied envelope with no request");
            Check(error.ClientSafe, label + " error is client-safe");
            Check(MarketSampleErrorCodes.All.Contains(error.Code, StringComparer.Ordinal),
                  label + " uses a closed error code");
            Check(error.Code == code, label + " uses the expected closed code " + code);
            Check(error.Message == MarketSampleErrorCodes.ClientMessages[error.Code],
                  label + " uses the constant bounded message");
            Check(error.Field.Length > 0 && !error.Field.Contains('\0'), label + " names a non-empty field");
            Check(KnownLeafFields.Any(leaf => error.Field.EndsWith("." + leaf, StringComparison.Ordinal)
                                          || error.Field == leaf)
                  || error.Field.StartsWith("documents[", StringComparison.Ordinal),
                  label + " uses a closed field path");
            foreach (var value in rejectedValues)
                Check(!Echoes(error.Message + " " + error.Field, value),
                      label + " does not echo the rejected value");
        }

        void CheckAccepted(string label, MarketSampleRequestInput request)
        {
            var result = Validate(request);
            Check(result.IsValid && result.Request is not null && result.Errors.IsEmpty,
                  label + " is accepted with a typed request and no errors");
        }

        void WalkForbidden(JsonNode? node, string label)
        {
            switch (node)
            {
                case JsonObject obj:
                    foreach (var pair in obj)
                    {
                        Check(!MarketSampleLimits.ForbiddenFields.Contains(pair.Key, StringComparer.Ordinal)
                              && !MarketSampleLimits.SourceRightsFields.Contains(pair.Key, StringComparer.Ordinal),
                              label + " contains no forbidden or source-rights key: " + pair.Key);
                        WalkForbidden(pair.Value, label + "." + pair.Key);
                    }

                    break;
                case JsonArray array:
                    for (var index = 0; index < array.Count; index++)
                        WalkForbidden(array[index], label + "[" + index + "]");
                    break;
            }
        }

        static int RawInt(JsonNode? node) => node is JsonValue value && value.TryGetValue<int>(out var number) ? number : -1;

        // ---------- accepted valid samples ----------
        CheckAccepted("minimal valid request", Request());
        var minimal = Validate(Request()).Request!;
        Check(minimal.Scope.PropertyClass == "RESALE_FLAT", "minimal request preserves the scope class");
        Check(minimal.Scope.AreaBasis == "CARPET_SQFT", "minimal request preserves the scope basis");
        Check(minimal.Scope.Geography.SroCode == "SRO-PUNE-HAVELI-01", "minimal request preserves the SRO slot");
        Check(minimal.Scope.Geography.District == "Pune" && minimal.Scope.Geography.Taluka == "Haveli",
              "minimal request preserves geography district and taluka");
        Check(minimal.Scope.Geography.Locality is null, "minimal request keeps locality absent rather than null-filled");
        Check(minimal.Window.From.ToString("yyyy-MM-dd") == "2026-01-01"
              && minimal.Window.To.ToString("yyyy-MM-dd") == "2026-06-30",
              "minimal request preserves the complete synthetic window");
        Check(minimal.AsOf.ToString("yyyy-MM-dd") == "2026-11-25",
              "minimal request preserves asOf date (actual: " + minimal.AsOf.ToString("yyyy-MM-dd") + ")");
        Check(minimal.Locale == "en", "minimal request defaults to canonical en without a locale key");
        Check(minimal.Documents.Length == 1, "minimal request preserves the single document");
        var minimalDocument = minimal.Documents[0];
        Check(minimalDocument.DocumentId == "DOC-001" && minimalDocument.DocumentKey == "KEY-001",
              "typed document preserves identifiers");
        Check(minimalDocument.DocumentKind == "SALE_DEED", "typed document preserves the sale deed kind");
        Check(minimalDocument.RegistrationDate.ToString("yyyy-MM-dd") == "2026-03-01",
              "typed document preserves the registration date");
        Check(minimalDocument.Consideration.AmountInr == 7500000
              && minimalDocument.Consideration.Currency == "INR"
              && minimalDocument.Consideration.Availability == "DISCLOSED",
              "typed document preserves disclosed positive consideration");
        Check(minimalDocument.Area.Value == 1200m
              && minimalDocument.Area.Unit == "SqFt"
              && minimalDocument.Area.Basis == "CARPET_SQFT",
              "typed document preserves area value, unit and basis");
        Check(minimalDocument.PropertyClass == "RESALE_FLAT", "typed document preserves property class");
        Check(minimalDocument.Bundle.IsBundle == false && minimalDocument.Bundle.AllocationStatus == "ALLOCATABLE",
              "typed document preserves non-bundle allocatable defaults");
        Check(minimalDocument.FractionalShare is null && minimalDocument.Supersedes is null
              && minimalDocument.JointPartyCount == 0,
              "typed document preserves absent fractional/supersession and zero joint-party defaults");
        Check(minimalDocument.SourceFixtureIds.SequenceEqual(new[] { "SYN-MKT-001" }),
              "typed document preserves source fixture ids");

        CheckAccepted("explicit en locale request",
            Request(locale: "en", localePresent: true));
        Check(Validate(Request(locale: "en", localePresent: true)).Request!.Locale == "en",
              "explicit en locale is preserved");

        CheckAccepted("Marathi locale request",
            Request(locale: "mr", localePresent: true));
        Check(Validate(Request(locale: "mr", localePresent: true)).Request!.Locale == "mr",
              "explicit mr locale is preserved");

        CheckAccepted("locality value request",
            Request(documents: ImmutableArray.Create(Document(locality: "Wakad", includeLocality: true))));
        Check(Validate(Request(documents: ImmutableArray.Create(
            Document(locality: "Wakad", includeLocality: true)))).Request!.Documents[0].Geography.Locality == "Wakad",
              "typed document preserves a non-null locality without inferring the SRO");

        CheckAccepted("land zero area is allowed only on a LAND basis",
            Request(documents: ImmutableArray.Create(Document(
                areaValue: "0", unit: "SqM", basis: "LAND_SQM"))));
        Check(Validate(Request(documents: ImmutableArray.Create(Document(
            areaValue: "0", unit: "SqM", basis: "LAND_SQM")))).Request!.Documents[0].Area.Value == 0m,
              "typed document preserves a zero LAND_SQM area");

        CheckAccepted("numeric area value is accepted",
            Request(documents: ImmutableArray.Create(Document(areaNumber: 1250.5))));
        Check(Validate(Request(documents: ImmutableArray.Create(Document(areaNumber: 1250.5))))
              .Request!.Documents[0].Area.Value == 1250.5m,
              "typed document preserves a numeric decimal area value");

        CheckAccepted("bundle, fractional share and explicit supersession are valid typed inputs",
            Request(documents: ImmutableArray.Create(Document(
                isBundle: true,
                allocationStatus: "UNALLOCATABLE",
                fractionalShare: 0.5,
                supersedes: "DOC-000",
                jointPartyCount: 3))));
        var bundleDocument = Validate(Request(documents: ImmutableArray.Create(Document(
            isBundle: true,
            allocationStatus: "UNALLOCATABLE",
            fractionalShare: 0.5,
            supersedes: "DOC-000",
            jointPartyCount: 3)))).Request!.Documents[0];
        Check(bundleDocument.Bundle.IsBundle && bundleDocument.Bundle.AllocationStatus == "UNALLOCATABLE",
              "typed document preserves bundle and allocation status");
        Check(bundleDocument.FractionalShare == 0.5m, "typed document preserves an explicit fractional share");
        Check(bundleDocument.Supersedes == "DOC-000", "typed document preserves an explicit supersession key");
        Check(bundleDocument.JointPartyCount == 3, "typed document preserves a non-negative joint-party count");

        foreach (var nonSaleKind in MarketSampleLimits.NonSaleKinds)
            CheckAccepted("non-sale kind is valid typed input: " + nonSaleKind,
                Request(documents: ImmutableArray.Create(Document(documentKind: nonSaleKind))));

        var twelve = Enumerable.Range(0, 12)
            .Select(index => Document(
                documentId: "DOC-" + index.ToString("D3"),
                documentKey: "KEY-" + index.ToString("D3"),
                registrationDate: "2026-03-" + (index % 28 + 1).ToString("D2"),
                amount: 7000000 + index * 100000))
            .ToArray();
        CheckAccepted("twelve-document adequate sample is accepted",
            Request(documents: ImmutableArray.Create(twelve)));
        var twelveResult = Validate(Request(documents: ImmutableArray.Create(twelve))).Request!;
        Check(twelveResult.Documents.Length == 12, "twelve-document sample preserves every document");
        Check(Enumerable.Range(0, 12).All(index => twelveResult.Documents[index].DocumentId == "DOC-" + index.ToString("D3")),
              "twelve-document sample preserves deterministic document order");

        CheckAccepted("zero-document covered sample is accepted",
            Request(documents: ImmutableArray.Create<MarketSampleDocumentInput>()));
        Check(Validate(Request(documents: ImmutableArray.Create<MarketSampleDocumentInput>()))
              .Request!.Documents.Length == 0,
              "zero-document sample is a valid exact zero input, not a denial");

        // ---------- rejected envelopes: closed codes and bounded fields ----------
        CheckDenied("null request is rejected", null!, MarketSampleErrorCodes.InvalidQuery, MarketSampleLimits.FieldRequest);

        CheckDenied("missing scope key is rejected",
            new MarketSampleRequestInput(
                new[] { "window", "documents", "asOf" }, true,
                Scope(), false,
                Window(), true,
                ImmutableArray.Create(Document()), true,
                "2026-11-25T00:00:00.000Z", true,
                null, false),
            MarketSampleErrorCodes.InvalidQuery, MarketSampleLimits.FieldScope);

        CheckDenied("present null scope is rejected",
            new MarketSampleRequestInput(
                new[] { "scope", "window", "documents", "asOf" }, true,
                null, true,
                Window(), true,
                ImmutableArray.Create(Document()), true,
                "2026-11-25T00:00:00.000Z", true,
                null, false),
            MarketSampleErrorCodes.InvalidQuery, MarketSampleLimits.FieldScope);

        CheckDenied("partial scope payload is rejected",
            Request(scope: new MarketSampleScopeInput(
                new[] { "propertyClass", "areaBasis" }, true,
                "RESALE_FLAT", true,
                "CARPET_SQFT", true,
                null, false),
                window: Window()),
            MarketSampleErrorCodes.InvalidQuery, MarketSampleLimits.FieldSuppliedFieldNames);

        CheckDenied("unknown top-level field is rejected",
            Request(extra: new[] { "futureFilter" }),
            MarketSampleErrorCodes.UnknownFieldsPresent, MarketSampleLimits.FieldSuppliedFieldNames, "futureFilter");

        CheckDenied("private top-level field is rejected",
            Request(extra: new[] { "ownerPhone" }),
            MarketSampleErrorCodes.PrivateFieldsPresent, MarketSampleLimits.FieldSuppliedFieldNames, "ownerPhone");

        CheckDenied("mutation top-level field is rejected",
            Request(extra: new[] { "titleVerified" }),
            MarketSampleErrorCodes.MutationFieldsPresent, MarketSampleLimits.FieldSuppliedFieldNames, "titleVerified");

        CheckDenied("entitlement top-level field is rejected",
            Request(extra: new[] { "entitlement" }),
            MarketSampleErrorCodes.MutationFieldsPresent, MarketSampleLimits.FieldSuppliedFieldNames, "entitlement");

        CheckDenied("source-rights top-level assertion is rejected",
            Request(extra: new[] { "sourceRightsApproved" }),
            MarketSampleErrorCodes.SourceRightsDenied, MarketSampleLimits.FieldSuppliedFieldNames, "sourceRightsApproved");

        CheckDenied("duplicate supplied field names are rejected",
            Request(extra: new[] { "scope" }),
            MarketSampleErrorCodes.InvalidQuery, MarketSampleLimits.FieldSuppliedFieldNames, "scope");

        CheckDenied("empty supplied field name is rejected",
            Request(extra: new[] { "" }),
            MarketSampleErrorCodes.InvalidQuery, MarketSampleLimits.FieldSuppliedFieldNames, "");

        CheckDenied("overlong supplied field name is rejected",
            Request(extra: new[] { new string('z', MarketSampleLimits.MaxTextLength + 1) }),
            MarketSampleErrorCodes.InvalidQuery, MarketSampleLimits.FieldSuppliedFieldNames);

        CheckDenied("oversized supplied field list is rejected",
            Request(extra: Enumerable.Range(0, MarketSampleLimits.MaxSuppliedFieldNames + 1)
                .Select(index => "f" + index).ToArray()),
            MarketSampleErrorCodes.InvalidQuery, MarketSampleLimits.FieldSuppliedFieldNames);

        CheckDenied("unsupported scope property class is rejected",
            Request(scope: Scope("COMMERCIAL_PLOT")),
            MarketSampleErrorCodes.InvalidPropertyClass, MarketSampleLimits.FieldPropertyClass, "COMMERCIAL_PLOT");

        CheckDenied("unsupported scope area basis is rejected",
            Request(scope: Scope(areaBasis: "SQUARE_FEET")),
            MarketSampleErrorCodes.InvalidAreaBasis, MarketSampleLimits.FieldAreaBasis, "SQUARE_FEET");

        CheckDenied("scope missing property class key is rejected",
            Request(scope: new MarketSampleScopeInput(
                new[] { "areaBasis", "geography" }, true,
                null, false,
                "CARPET_SQFT", true,
                Geography(), true)),
            MarketSampleErrorCodes.InvalidQuery, MarketSampleLimits.FieldPropertyClass);

        CheckDenied("scope missing area basis key is rejected",
            Request(scope: new MarketSampleScopeInput(
                new[] { "propertyClass", "geography" }, true,
                "RESALE_FLAT", true,
                null, false,
                Geography(), true)),
            MarketSampleErrorCodes.InvalidQuery, MarketSampleLimits.FieldAreaBasis);

        CheckDenied("scope null geography object is rejected",
            Request(scope: new MarketSampleScopeInput(
                new[] { "propertyClass", "areaBasis", "geography" }, true,
                "RESALE_FLAT", true,
                "CARPET_SQFT", true,
                null, true)),
            MarketSampleErrorCodes.InvalidQuery, MarketSampleLimits.FieldGeography);

        CheckDenied("scope unknown geography key is rejected",
            Request(scope: Scope(extra: new[] { "zip" })),
            MarketSampleErrorCodes.UnknownFieldsPresent, MarketSampleLimits.FieldSuppliedFieldNames, "zip");

        CheckDenied("scope unknown SRO code is rejected",
            Request(scope: Scope(geography: Geography(sro: "SRO-PUNE-UNKNOWN-99"))),
            MarketSampleErrorCodes.UnknownFixtureId, MarketSampleLimits.FieldGeography + "." + MarketSampleLimits.FieldSroCode,
            "SRO-PUNE-UNKNOWN-99");

        CheckDenied("malformed scope SRO code is rejected",
            Request(scope: Scope(geography: Geography(sro: "not a code!"))),
            MarketSampleErrorCodes.InvalidQuery, MarketSampleLimits.FieldGeography + "." + MarketSampleLimits.FieldSroCode,
            "not a code!");

        CheckDenied("scope missing district is rejected",
            Request(scope: Scope(geography: Geography(district: ""))),
            MarketSampleErrorCodes.InvalidQuery, MarketSampleLimits.FieldGeography + "." + MarketSampleLimits.FieldDistrict);

        CheckDenied("scope overlong district is rejected",
            Request(scope: Scope(geography: Geography(district: new string('d', MarketSampleLimits.MaxTextLength + 1)))),
            MarketSampleErrorCodes.InvalidQuery, MarketSampleLimits.FieldGeography + "." + MarketSampleLimits.FieldDistrict);

        CheckDenied("scope present null locality is rejected",
            Request(scope: Scope(geography: Geography(locality: null, includeLocality: true))),
            MarketSampleErrorCodes.InvalidQuery, MarketSampleLimits.FieldGeography + "." + MarketSampleLimits.FieldLocality);

        CheckDenied("scope empty locality is rejected",
            Request(scope: Scope(geography: Geography(locality: "", includeLocality: true))),
            MarketSampleErrorCodes.InvalidQuery, MarketSampleLimits.FieldGeography + "." + MarketSampleLimits.FieldLocality);

        // Document-level identifier, kind and date rejection.
        CheckDenied("malformed document id is rejected",
            Request(documents: ImmutableArray.Create(Document(documentId: "BAD ID!"))),
            MarketSampleErrorCodes.InvalidIdentifier,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldDocumentId, 0), "BAD ID!");

        CheckDenied("overlong document id is rejected",
            Request(documents: ImmutableArray.Create(Document(documentId: new string('d', 65)))),
            MarketSampleErrorCodes.InvalidIdentifier,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldDocumentId, 0));

        CheckDenied("malformed document key is rejected",
            Request(documents: ImmutableArray.Create(Document(documentKey: "KEY/001"))),
            MarketSampleErrorCodes.InvalidIdentifier,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldDocumentKey, 0), "KEY/001");

        CheckDenied("malformed supersedes key is rejected",
            Request(documents: ImmutableArray.Create(Document(supersedes: "BAD/KEY"))),
            MarketSampleErrorCodes.InvalidIdentifier,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldSupersedes, 0), "BAD/KEY");

        CheckDenied("unsupported document kind is rejected",
            Request(documents: ImmutableArray.Create(Document(documentKind: "DEED"))),
            MarketSampleErrorCodes.InvalidQuery,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldDocumentKind, 0), "DEED");

        CheckDenied("impossible registration date is rejected",
            Request(documents: ImmutableArray.Create(Document(registrationDate: "2026-02-30"))),
            MarketSampleErrorCodes.InvalidDate,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldRegistrationDate, 0), "2026-02-30");

        CheckDenied("future registration date is rejected",
            Request(documents: ImmutableArray.Create(Document(registrationDate: "2026-12-01"))),
            MarketSampleErrorCodes.InvalidDate,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldRegistrationDate, 0), "2026-12-01");

        CheckDenied("malformed registration date is rejected",
            Request(documents: ImmutableArray.Create(Document(registrationDate: "01/03/2026"))),
            MarketSampleErrorCodes.InvalidDate,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldRegistrationDate, 0), "01/03/2026");

        CheckDenied("missing document id key is rejected",
            Request(documents: ImmutableArray.Create(new MarketSampleDocumentInput(
                new[] { "documentKey", "documentKind", "registrationDate", "consideration", "area",
                    "propertyClass", "geography", "sourceFixtureIds", "isBundle", "allocationStatus", "jointPartyCount" },
                true,
                null, false,
                "KEY-001", true,
                "SALE_DEED", true,
                "2026-03-01", true,
                ConsiderValid(), true,
                AreaValid(), true,
                "RESALE_FLAT", true,
                Geography(), true,
                new[] { "SYN-MKT-001" }, true,
                false, true,
                "ALLOCATABLE", true,
                null, false,
                null, false,
                0, true))),
            MarketSampleErrorCodes.InvalidQuery,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldDocumentId, 0));

        // ConsiderValid/AreaValid are local aliases for the valid nested inputs.
        static MarketSampleConsiderationInput ConsiderValid() =>
            Consideration(7500000, "DISCLOSED");

        static MarketSampleAreaInput AreaValid() =>
            Area("1200");

        // Consideration rejection matrix.
        CheckDenied("consideration missing key is rejected",
            Request(documents: ImmutableArray.Create(new MarketSampleDocumentInput(
                new[] { "documentId", "documentKey", "documentKind", "registrationDate", "consideration",
                    "area", "propertyClass", "geography", "sourceFixtureIds", "isBundle",
                    "allocationStatus", "jointPartyCount" },
                true,
                "DOC-001", true,
                "KEY-001", true,
                "SALE_DEED", true,
                "2026-03-01", true,
                ConsiderValid(), false,
                AreaValid(), true,
                "RESALE_FLAT", true,
                Geography(), true,
                new[] { "SYN-MKT-001" }, true,
                false, true,
                "ALLOCATABLE", true,
                null, false,
                null, false,
                0, true))),
            MarketSampleErrorCodes.InvalidQuery,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldConsideration, 0));

        CheckDenied("disclosed zero consideration is rejected",
            Request(documents: ImmutableArray.Create(Document(amount: 0))),
            MarketSampleErrorCodes.InvalidConsideration,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldConsideration, 0)
                + "." + MarketSampleLimits.FieldAmountInr, "0");

        CheckDenied("negative consideration is rejected",
            Request(documents: ImmutableArray.Create(Document(amount: -5))),
            MarketSampleErrorCodes.InvalidConsideration,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldConsideration, 0)
                + "." + MarketSampleLimits.FieldAmountInr, "-5");

        CheckDenied("infinite consideration is rejected",
            Request(documents: ImmutableArray.Create(Document(amount: double.PositiveInfinity))),
            MarketSampleErrorCodes.InvalidConsideration,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldConsideration, 0)
                + "." + MarketSampleLimits.FieldAmountInr);

        CheckDenied("NaN consideration is rejected",
            Request(documents: ImmutableArray.Create(Document(amount: double.NaN))),
            MarketSampleErrorCodes.InvalidConsideration,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldConsideration, 0)
                + "." + MarketSampleLimits.FieldAmountInr);

        CheckDenied("non-integral consideration is rejected",
            Request(documents: ImmutableArray.Create(Document(amount: 7500000.5))),
            MarketSampleErrorCodes.InvalidConsideration,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldConsideration, 0)
                + "." + MarketSampleLimits.FieldAmountInr);

        CheckDenied("non-INR consideration currency is rejected",
            Request(documents: ImmutableArray.Create(Document(currency: "USD"))),
            MarketSampleErrorCodes.InvalidConsideration,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldConsideration, 0)
                + "." + MarketSampleLimits.FieldCurrency, "USD");

        CheckDenied("unsupported consideration availability is rejected",
            Request(documents: ImmutableArray.Create(Document(availability: "CONFIDENTIAL"))),
            MarketSampleErrorCodes.InvalidConsideration,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldConsideration, 0)
                + "." + MarketSampleLimits.FieldAvailability, "CONFIDENTIAL");

        CheckDenied("unavailable consideration with a value is rejected",
            Request(documents: ImmutableArray.Create(Document(
                amount: 100, availability: "UNAVAILABLE", includeAmount: true))),
            MarketSampleErrorCodes.InvalidConsideration,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldConsideration, 0)
                + "." + MarketSampleLimits.FieldAmountInr, "100");

        CheckDenied("unavailable consideration with present-null amount is rejected",
            Request(documents: ImmutableArray.Create(Document(
                amount: null, availability: "UNAVAILABLE", includeAmount: true))),
            MarketSampleErrorCodes.InvalidConsideration,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldConsideration, 0)
                + "." + MarketSampleLimits.FieldAmountInr);

        CheckDenied("suppressed consideration with a value is rejected",
            Request(documents: ImmutableArray.Create(Document(
                amount: 100, availability: "SUPPRESSED", includeAmount: true))),
            MarketSampleErrorCodes.InvalidConsideration,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldConsideration, 0)
                + "." + MarketSampleLimits.FieldAmountInr, "100");

        CheckDenied("consideration unknown key is rejected",
            Request(documents: ImmutableArray.Create(Document(
                extraConsideration: new[] { "note" }))),
            MarketSampleErrorCodes.UnknownFieldsPresent,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldConsideration, 0)
                + "." + MarketSampleLimits.FieldSuppliedFieldNames, "note");

        CheckDenied("consideration private key is rejected",
            Request(documents: ImmutableArray.Create(Document(
                extraConsideration: new[] { "ownerPhone" }))),
            MarketSampleErrorCodes.PrivateFieldsPresent,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldConsideration, 0)
                + "." + MarketSampleLimits.FieldSuppliedFieldNames, "ownerPhone");

        CheckDenied("consideration mutation key is rejected",
            Request(documents: ImmutableArray.Create(Document(
                extraConsideration: new[] { "verified" }))),
            MarketSampleErrorCodes.MutationFieldsPresent,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldConsideration, 0)
                + "." + MarketSampleLimits.FieldSuppliedFieldNames, "verified");

        CheckDenied("consideration source-rights key is rejected",
            Request(documents: ImmutableArray.Create(Document(
                extraConsideration: new[] { "sourceRights" }))),
            MarketSampleErrorCodes.SourceRightsDenied,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldConsideration, 0)
                + "." + MarketSampleLimits.FieldSuppliedFieldNames, "sourceRights");

        // Area rejection matrix.
        CheckDenied("area missing key is rejected",
            Request(documents: ImmutableArray.Create(new MarketSampleDocumentInput(
                new[] { "documentId", "documentKey", "documentKind", "registrationDate", "consideration",
                    "area", "propertyClass", "geography", "sourceFixtureIds", "isBundle",
                    "allocationStatus", "jointPartyCount" },
                true,
                "DOC-001", true,
                "KEY-001", true,
                "SALE_DEED", true,
                "2026-03-01", true,
                ConsiderValid(), true,
                AreaValid(), false,
                "RESALE_FLAT", true,
                Geography(), true,
                new[] { "SYN-MKT-001" }, true,
                false, true,
                "ALLOCATABLE", true,
                null, false,
                null, false,
                0, true))),
            MarketSampleErrorCodes.InvalidQuery,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldArea, 0));

        CheckDenied("unsupported area unit is rejected",
            Request(documents: ImmutableArray.Create(Document(unit: "Yard"))),
            MarketSampleErrorCodes.InvalidAreaUnit,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldArea, 0)
                + "." + MarketSampleLimits.FieldUnit, "Yard");

        CheckDenied("unsupported area basis is rejected",
            Request(documents: ImmutableArray.Create(Document(basis: "SQUARE_FEET"))),
            MarketSampleErrorCodes.InvalidAreaBasis,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldArea, 0)
                + "." + MarketSampleLimits.FieldBasis, "SQUARE_FEET");

        CheckDenied("incompatible basis and unit are rejected",
            Request(documents: ImmutableArray.Create(Document(unit: "Acre", basis: "CARPET_SQFT"))),
            MarketSampleErrorCodes.InvalidAreaBasis,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldArea, 0)
                + "." + MarketSampleLimits.FieldBasis, "Acre");

        CheckDenied("zero flat area is rejected",
            Request(documents: ImmutableArray.Create(Document(
                areaValue: "0", unit: "SqFt", basis: "CARPET_SQFT"))),
            MarketSampleErrorCodes.InvalidAreaBasis,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldArea, 0)
                + "." + MarketSampleLimits.FieldBasis, "0");

        CheckDenied("negative area is rejected",
            Request(documents: ImmutableArray.Create(Document(areaValue: "-1"))),
            MarketSampleErrorCodes.InvalidQuery,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldArea, 0)
                + "." + MarketSampleLimits.FieldValue, "-1");

        CheckDenied("nonfinite text area is rejected",
            Request(documents: ImmutableArray.Create(Document(areaValue: "NaN"))),
            MarketSampleErrorCodes.InvalidQuery,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldArea, 0)
                + "." + MarketSampleLimits.FieldValue, "NaN");

        CheckDenied("overlong area is rejected",
            Request(documents: ImmutableArray.Create(Document(areaValue: new string('9', 400)))),
            MarketSampleErrorCodes.InvalidQuery,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldArea, 0)
                + "." + MarketSampleLimits.FieldValue);

        CheckDenied("area with both value representations is rejected",
            Request(documents: ImmutableArray.Create(new MarketSampleDocumentInput(
                new[] { "documentId", "documentKey", "documentKind", "registrationDate", "consideration",
                    "area", "propertyClass", "geography", "sourceFixtureIds", "isBundle",
                    "allocationStatus", "jointPartyCount" },
                true,
                "DOC-001", true,
                "KEY-001", true,
                "SALE_DEED", true,
                "2026-03-01", true,
                ConsiderValid(), true,
                new MarketSampleAreaInput(
                    new[] { "value", "unit", "basis" }, true,
                    "1200", true,
                    1200d, true,
                    "SqFt", true,
                    "CARPET_SQFT", true),
                true,
                "RESALE_FLAT", true,
                Geography(), true,
                new[] { "SYN-MKT-001" }, true,
                false, true,
                "ALLOCATABLE", true,
                null, false,
                null, false,
                0, true))),
            MarketSampleErrorCodes.InvalidQuery,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldArea, 0)
                + "." + MarketSampleLimits.FieldValue);

        CheckDenied("area with neither value representation is rejected",
            Request(documents: ImmutableArray.Create(new MarketSampleDocumentInput(
                new[] { "documentId", "documentKey", "documentKind", "registrationDate", "consideration",
                    "area", "propertyClass", "geography", "sourceFixtureIds", "isBundle",
                    "allocationStatus", "jointPartyCount" },
                true,
                "DOC-001", true,
                "KEY-001", true,
                "SALE_DEED", true,
                "2026-03-01", true,
                ConsiderValid(), true,
                new MarketSampleAreaInput(
                    new[] { "unit", "basis" }, true,
                    null, false,
                    null, false,
                    "SqFt", true,
                    "CARPET_SQFT", true),
                true,
                "RESALE_FLAT", true,
                Geography(), true,
                new[] { "SYN-MKT-001" }, true,
                false, true,
                "ALLOCATABLE", true,
                null, false,
                null, false,
                0, true))),
            MarketSampleErrorCodes.InvalidQuery,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldArea, 0)
                + "." + MarketSampleLimits.FieldValue);

        CheckDenied("document unsupported property class is rejected",
            Request(documents: ImmutableArray.Create(Document(propertyClass: "COMMERCIAL_PLOT"))),
            MarketSampleErrorCodes.InvalidPropertyClass,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldPropertyClass, 0), "COMMERCIAL_PLOT");

        CheckDenied("document unknown SRO code is rejected",
            Request(documents: ImmutableArray.Create(Document(sro: "SRO-PUNE-UNKNOWN-99"))),
            MarketSampleErrorCodes.UnknownFixtureId,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldGeography, 0)
                + "." + MarketSampleLimits.FieldSroCode, "SRO-PUNE-UNKNOWN-99");

        CheckDenied("document missing geography key is rejected",
            Request(documents: ImmutableArray.Create(new MarketSampleDocumentInput(
                new[] { "documentId", "documentKey", "documentKind", "registrationDate", "consideration",
                    "area", "propertyClass", "sourceFixtureIds", "isBundle", "allocationStatus",
                    "jointPartyCount" },
                true,
                "DOC-001", true,
                "KEY-001", true,
                "SALE_DEED", true,
                "2026-03-01", true,
                ConsiderValid(), true,
                AreaValid(), true,
                "RESALE_FLAT", true,
                null, false,
                new[] { "SYN-MKT-001" }, true,
                false, true,
                "ALLOCATABLE", true,
                null, false,
                null, false,
                0, true))),
            MarketSampleErrorCodes.InvalidQuery,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldGeography, 0));

        // Source fixture rejection matrix.
        CheckDenied("empty source fixture ids are rejected",
            Request(documents: ImmutableArray.Create(Document(fixtures: Array.Empty<string>()))),
            MarketSampleErrorCodes.InvalidFixtureId,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldSourceFixtureIds, 0));

        CheckDenied("malformed source fixture id is rejected",
            Request(documents: ImmutableArray.Create(Document(fixtures: new[] { "REG-001" }))),
            MarketSampleErrorCodes.InvalidFixtureId,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldSourceFixtureIds, 0), "REG-001");

        CheckDenied("duplicate source fixture ids are rejected",
            Request(documents: ImmutableArray.Create(Document(fixtures: new[] { "SYN-MKT-001", "SYN-MKT-001" }))),
            MarketSampleErrorCodes.InvalidFixtureId,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldSourceFixtureIds, 0), "SYN-MKT-001");

        CheckDenied("source fixture ids without a SYN-MKT namespace are rejected",
            Request(documents: ImmutableArray.Create(Document(fixtures: new[] { "SYN-ASR-WAKAD" }))),
            MarketSampleErrorCodes.InvalidFixtureId,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldSourceFixtureIds, 0), "SYN-ASR-WAKAD");

        CheckDenied("overlong source fixture id is rejected",
            Request(documents: ImmutableArray.Create(Document(fixtures: new[] { new string('S', 130) }))),
            MarketSampleErrorCodes.InvalidFixtureId,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldSourceFixtureIds, 0));

        CheckDenied("too many source fixture ids are rejected",
            Request(documents: ImmutableArray.Create(Document(fixtures: Enumerable.Range(0, 65)
                .Select(index => "SYN-MKT-" + index.ToString("D3")).ToArray()))),
            MarketSampleErrorCodes.InvalidFixtureId,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldSourceFixtureIds, 0));

        // Optional field and allocation rejection matrix.
        CheckDenied("unsupported bundle allocation status is rejected",
            Request(documents: ImmutableArray.Create(Document(allocationStatus: "APPROVED"))),
            MarketSampleErrorCodes.InvalidCoverage,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldAllocationStatus, 0), "APPROVED");

        CheckDenied("zero fractional share is rejected",
            Request(documents: ImmutableArray.Create(Document(fractionalShare: 0))),
            MarketSampleErrorCodes.InvalidQuery,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldFractionalShare, 0), "0");

        CheckDenied("over-unity fractional share is rejected",
            Request(documents: ImmutableArray.Create(Document(fractionalShare: 1.5))),
            MarketSampleErrorCodes.InvalidQuery,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldFractionalShare, 0), "1.5");

        CheckDenied("non-finite fractional share is rejected",
            Request(documents: ImmutableArray.Create(Document(fractionalShare: double.PositiveInfinity))),
            MarketSampleErrorCodes.InvalidQuery,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldFractionalShare, 0));

        CheckDenied("negative joint-party count is rejected",
            Request(documents: ImmutableArray.Create(Document(jointPartyCount: -1))),
            MarketSampleErrorCodes.InvalidQuery,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldJointPartyCount, 0), "-1");

        CheckDenied("oversized joint-party count is rejected",
            Request(documents: ImmutableArray.Create(Document(jointPartyCount: MarketSampleLimits.MaxJointPartyCount + 1))),
            MarketSampleErrorCodes.InvalidQuery,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldJointPartyCount, 0));

        CheckDenied("document private key is rejected",
            Request(documents: ImmutableArray.Create(Document(extra: new[] { "ownerEmail" }))),
            MarketSampleErrorCodes.PrivateFieldsPresent,
            MarketSampleLimits.FieldDocumentSuppliedFieldNames(0), "ownerEmail");

        CheckDenied("document mutation key is rejected",
            Request(documents: ImmutableArray.Create(Document(extra: new[] { "clearTitle" }))),
            MarketSampleErrorCodes.MutationFieldsPresent,
            MarketSampleLimits.FieldDocumentSuppliedFieldNames(0), "clearTitle");

        CheckDenied("document entitlement key is rejected",
            Request(documents: ImmutableArray.Create(Document(extra: new[] { "isAdmin" }))),
            MarketSampleErrorCodes.MutationFieldsPresent,
            MarketSampleLimits.FieldDocumentSuppliedFieldNames(0), "isAdmin");

        CheckDenied("document source-rights key is rejected",
            Request(documents: ImmutableArray.Create(Document(extra: new[] { "officialRecord" }))),
            MarketSampleErrorCodes.SourceRightsDenied,
            MarketSampleLimits.FieldDocumentSuppliedFieldNames(0), "officialRecord");

        CheckDenied("document unknown key is rejected",
            Request(documents: ImmutableArray.Create(Document(extra: new[] { "internalNote" }))),
            MarketSampleErrorCodes.UnknownFieldsPresent,
            MarketSampleLimits.FieldDocumentSuppliedFieldNames(0), "internalNote");

        CheckDenied("document missing supplied field names is rejected",
            Request(documents: ImmutableArray.Create(new MarketSampleDocumentInput(
                null, false,
                "DOC-001", true,
                "KEY-001", true,
                "SALE_DEED", true,
                "2026-03-01", true,
                ConsiderValid(), true,
                AreaValid(), true,
                "RESALE_FLAT", true,
                Geography(), true,
                new[] { "SYN-MKT-001" }, true,
                false, true,
                "ALLOCATABLE", true,
                null, false,
                null, false,
                0, true))),
            MarketSampleErrorCodes.InvalidQuery,
            MarketSampleLimits.FieldDocumentSuppliedFieldNames(0));

        CheckDenied("document present null supplied field names is rejected",
            Request(documents: ImmutableArray.Create(new MarketSampleDocumentInput(
                null, true,
                "DOC-001", true,
                "KEY-001", true,
                "SALE_DEED", true,
                "2026-03-01", true,
                ConsiderValid(), true,
                AreaValid(), true,
                "RESALE_FLAT", true,
                Geography(), true,
                new[] { "SYN-MKT-001" }, true,
                false, true,
                "ALLOCATABLE", true,
                null, false,
                null, false,
                0, true))),
            MarketSampleErrorCodes.InvalidQuery,
            MarketSampleLimits.FieldDocumentSuppliedFieldNames(0));

        // Window, asOf and locale rejection matrix.
        CheckDenied("reversed window is rejected",
            Request(window: Window("2026-06-30", "2026-01-01")),
            MarketSampleErrorCodes.InvalidDate, MarketSampleLimits.FieldWindow, "2026-06-30");

        CheckDenied("future window is rejected",
            Request(window: Window("2026-10-01", "2026-12-01")),
            MarketSampleErrorCodes.InvalidDate, MarketSampleLimits.FieldWindow, "2026-12-01");

        CheckDenied("impossible window date is rejected",
            Request(window: Window("2026-02-30", "2026-03-01")),
            MarketSampleErrorCodes.InvalidDate, MarketSampleLimits.FieldWindow, "2026-02-30");

        CheckDenied("window missing from key is rejected",
            Request(window: new MarketSampleWindowInput(
                new[] { "to" }, true,
                null, false,
                "2026-06-30", true)),
            MarketSampleErrorCodes.InvalidQuery, MarketSampleLimits.FieldWindow + "." + MarketSampleLimits.FieldWindowFrom);

        CheckDenied("window missing to key is rejected",
            Request(window: new MarketSampleWindowInput(
                new[] { "from" }, true,
                "2026-01-01", true,
                null, false)),
            MarketSampleErrorCodes.InvalidQuery, MarketSampleLimits.FieldWindow + "." + MarketSampleLimits.FieldWindowTo);

        CheckDenied("window unknown key is rejected",
            Request(window: Window(extra: new[] { "tz" })),
            MarketSampleErrorCodes.UnknownFieldsPresent, MarketSampleLimits.FieldSuppliedFieldNames, "tz");

        CheckDenied("asOf without milliseconds is rejected",
            Request(asOf: "2026-11-25T00:00:00Z"),
            MarketSampleErrorCodes.InvalidDate, MarketSampleLimits.FieldAsOf, "2026-11-25T00:00:00Z");

        CheckDenied("asOf without UTC designator is rejected",
            Request(asOf: "2026-11-25T00:00:00.000"),
            MarketSampleErrorCodes.InvalidDate, MarketSampleLimits.FieldAsOf, "2026-11-25T00:00:00.000");

        CheckDenied("asOf with an offset is rejected",
            Request(asOf: "2026-11-25T05:30:00.000+05:30"),
            MarketSampleErrorCodes.InvalidDate, MarketSampleLimits.FieldAsOf, "2026-11-25T05:30:00.000+05:30");

        CheckDenied("impossible asOf date is rejected",
            Request(asOf: "2026-02-30T00:00:00.000Z"),
            MarketSampleErrorCodes.InvalidDate, MarketSampleLimits.FieldAsOf, "2026-02-30T00:00:00.000Z");

        CheckDenied("missing asOf key is rejected",
            new MarketSampleRequestInput(
                new[] { "scope", "window", "documents" }, true,
                Scope(), true,
                Window(), true,
                ImmutableArray.Create(Document()), true,
                null, false,
                null, false),
            MarketSampleErrorCodes.InvalidQuery, MarketSampleLimits.FieldAsOf);

        CheckDenied("invalid locale is rejected",
            Request(locale: "hi-IN", localePresent: true),
            MarketSampleErrorCodes.InvalidQuery, MarketSampleLimits.FieldLocale, "hi-IN");

        CheckDenied("upper-case locale is rejected",
            Request(locale: "EN", localePresent: true),
            MarketSampleErrorCodes.InvalidQuery, MarketSampleLimits.FieldLocale, "EN");

        CheckDenied("present null locale is rejected",
            new MarketSampleRequestInput(
                new[] { "scope", "window", "documents", "asOf", "locale" }, true,
                Scope(), true,
                Window(), true,
                ImmutableArray.Create(Document()), true,
                "2026-11-25T00:00:00.000Z", true,
                null, true),
            MarketSampleErrorCodes.InvalidQuery, MarketSampleLimits.FieldLocale);

        // Oversized document envelope.
        var tooMany = Enumerable.Range(0, MarketSampleLimits.MaxDocuments + 1)
            .Select(index => Document(documentId: "DOC-" + index.ToString("D4"),
                documentKey: "KEY-" + index.ToString("D4"))).ToArray();
        CheckDenied("oversized document envelope is rejected",
            Request(documents: ImmutableArray.CreateRange(tooMany)),
            MarketSampleErrorCodes.InvalidQuery, MarketSampleLimits.FieldDocuments);

        CheckDenied("null document element is rejected",
            Request(documents: ImmutableArray.CreateRange<MarketSampleDocumentInput>(new MarketSampleDocumentInput[] { null! })),
            MarketSampleErrorCodes.InvalidQuery, MarketSampleLimits.FieldDocumentItem(0));

        // ---------- hostile matrix sweep: exactly one bounded error each ----------
        var hostile = new[]
        {
            (MarketSampleRequestInput?)null,
            Request(extra: new[] { "ownerPhone" }),
            Request(extra: new[] { "titleVerified" }),
            Request(extra: new[] { "sourceRights" }),
            Request(extra: new[] { "unknown" }),
            Request(scope: Scope("COMMERCIAL_PLOT")),
            Request(scope: Scope(areaBasis: "SQUARE_FEET")),
            Request(scope: Scope(geography: Geography(sro: "SRO-PUNE-UNKNOWN-99"))),
            Request(documents: ImmutableArray.Create(Document(documentId: "BAD ID!"))),
            Request(documents: ImmutableArray.Create(Document(registrationDate: "2026-02-30"))),
            Request(documents: ImmutableArray.Create(Document(amount: -5))),
            Request(documents: ImmutableArray.Create(Document(amount: double.PositiveInfinity))),
            Request(documents: ImmutableArray.Create(Document(unit: "Yard"))),
            Request(documents: ImmutableArray.Create(Document(basis: "SQUARE_FEET"))),
            Request(documents: ImmutableArray.Create(Document(unit: "Acre", basis: "CARPET_SQFT"))),
            Request(documents: ImmutableArray.Create(Document(fixtures: Array.Empty<string>()))),
            Request(documents: ImmutableArray.Create(Document(allocationStatus: "APPROVED"))),
            Request(window: Window("2026-06-30", "2026-01-01")),
            Request(asOf: "2026-11-25T00:00:00Z"),
            Request(locale: "hi-IN", localePresent: true),
        };

        var observedCodes = new HashSet<string>(StringComparer.Ordinal);
        foreach (var request in hostile)
        {
            var result = MarketSampleValidator.Validate(request);
            Check(!result.IsValid && result.Request is null && result.Errors.Length == 1,
                  "hostile request is fully denied with exactly one bounded error");
            var error = result.Errors[0];
            observedCodes.Add(error.Code);
            Check(error.ClientSafe && MarketSampleErrorCodes.All.Contains(error.Code, StringComparer.Ordinal),
                  "hostile request error uses a closed client-safe code");
            Check(error.Message == MarketSampleErrorCodes.ClientMessages[error.Code],
                  "hostile request error uses the constant message for " + error.Code);
            Check(error.Field.Length > 0, "hostile request error names a non-empty field");
        }

        Check(observedCodes.SetEquals(MarketSampleErrorCodes.All),
              "hostile matrix exercises every closed error code at least once");

        // ---------- immutability, closed result envelope and forbidden members ----------
        var accepted = Validate(Request());
        Check(accepted.Request is not null, "accepted result carries a typed request");
        Check(accepted.Errors.IsEmpty, "accepted result carries no errors");
        var changed = accepted.Request! with { Locale = "mr" };
        Check(!ReferenceEquals(accepted.Request, changed), "with-expression creates a new typed request");
        Check(accepted.Request.Locale == "en" && changed.Locale == "mr",
              "with-expression changes only the new request");
        Check(typeof(ImmutableArray<MarketSampleDocument>).IsAssignableFrom(accepted.Request.Documents.GetType()),
              "typed document collection is ImmutableArray");
        Check(accepted.Request.Scope.Geography.SroCode == "SRO-PUNE-HAVELI-01",
              "typed scope geography remains stable after a with-expression");

        Check(MarketSampleValidationResult.Denied(
                new MarketSampleError(MarketSampleErrorCodes.InvalidQuery, "request",
                    MarketSampleErrorCodes.ClientMessages[MarketSampleErrorCodes.InvalidQuery]))
            is { IsValid: false, Request: null, Errors.Length: 1 },
              "denied result envelope carries no request and exactly one bounded error");

        foreach (var type in new[]
        {
            typeof(MarketSampleRequestInput),
            typeof(MarketSampleDocumentInput),
            typeof(MarketSampleValidationResult),
            typeof(MarketSampleRequest),
            typeof(MarketSampleDocument),
            typeof(MarketSampleConsideration),
            typeof(MarketSampleError),
        })
        {
            foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                Check(new[]
                {
                    "PropertyId", "ListingId", "PropertyIdentifier", "TotalCount", "Score", "Pii",
                    "Ssn", "Phone", "Email", "TitleVerified", "VerifiedOwnership", "ClearTitle",
                    "NoLitigation", "GovernmentCertified", "LegalOpinion", "Entitlement",
                    "Permissions", "IsAdmin", "Approved", "Verified",
                }.Contains(property.Name) == false,
                    type.Name + " exposes no forbidden property member " + property.Name);
            }
        }

        Check(typeof(ImmutableArray<string>).IsAssignableFrom(
                typeof(MarketSampleDocument).GetProperty("SourceFixtureIds")!.PropertyType),
              "typed document source fixture ids are an ImmutableArray");
        Check(MarketSampleLimits.MaxDocuments == 1000
              && MarketSampleLimits.MaxFixtureIdsPerDocument == 64
              && MarketSampleLimits.MaxSuppliedFieldNames == 256,
              "validator bounds are fixed and finite");

        Console.WriteLine($"{checks} MHP-NET-102 market sample validator checks passed");
        return checks;
    }
}