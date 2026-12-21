using System.Globalization;
using System.Text.Json.Nodes;
using Property.Api.Application;
using Property.Api.Domain;

// Focused MHP-NET-032 checks: exercise the real pure validator against every
// accepted NET-031 request example plus explicit positive/negative and boundary
// cases. No HTTP registration, persistence, identity or provider is exercised.
public static class IntentAndGuidanceValidatorChecks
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
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "contracts", "api-preview", "INTENT_AND_GUIDANCE_PREVIEW_CONTRACT.json")))
            {
                dir = dir.Parent;
            }
            repoRoot = dir?.FullName;
        }
        if (string.IsNullOrWhiteSpace(repoRoot))
            throw new InvalidOperationException("NET031 contract not found; set PROPERTY_REPO_ROOT");
        var contractPath = Path.Combine(repoRoot, "contracts", "api-preview",
            "INTENT_AND_GUIDANCE_PREVIEW_CONTRACT.json");
        var contract = JsonNode.Parse(await File.ReadAllTextAsync(contractPath, cancellationToken))!;
        Check(contract["contract"]?.GetValue<string>() == "property-intent-and-guidance-preview",
              "accepted NET031 intent-and-guidance contract loaded");
        Check(contract["story"]?.GetValue<string>() == "MHP-NET-031", "contract story is the accepted predecessor");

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

        static string[] UnknownKeys(JsonObject payload, string[] allowed) =>
            payload.Select(pair => pair.Key)
                   .Where(key => !allowed.Contains(key, StringComparer.Ordinal))
                   .ToArray();

        static string BudgetStateWire(IntentBudgetState state) => state switch
        {
            IntentBudgetState.Missing => IntentAndGuidanceLimits.BudgetStateMissing,
            IntentBudgetState.Zero => IntentAndGuidanceLimits.BudgetStateZero,
            IntentBudgetState.Invalid => IntentAndGuidanceLimits.BudgetStateInvalid,
            _ => IntentAndGuidanceLimits.BudgetStateValid,
        };

        var observedErrors = new List<IntentAndGuidanceError>();
        int intentExamples = 0, detailExamples = 0, listExamples = 0, transportExamples = 0;

        foreach (var entry in contract["examples"]!.AsArray())
        {
            var example = entry!.AsObject();
            if (example["direction"]?.GetValue<string>() != "request") continue;
            var id = example["id"]!.GetValue<string>();
            var op = example["op"]!.GetValue<string>();

            // Oversized/malformed examples are payloadByReference transport cases;
            // they are exercised by the HTTP slice (NET-034), not a pure validator.
            if (example["payload"] is not JsonObject payload)
            {
                transportExamples++;
                Check(Raw(example["expect"]?["errorCode"]) is "INVALID_PAYLOAD_SIZE" or "INVALID_JSON",
                      id + " is a bounded transport example");
                continue;
            }

            var expect = example["expect"]!.AsObject();
            var expectedValid = expect["valid"]!.GetValue<bool>();
            var expectedCode = Raw(expect["errorCode"]);
            var expectedResolved = Raw(expect["resolvedLocale"]);

            void CheckResolution(LocaleResolution resolution, string label)
            {
                if (expectedResolved is not null)
                    Check(resolution.Resolved == expectedResolved, label + " resolves to " + expectedResolved);
                if (expect["didFallback"] is not null)
                    Check(resolution.DidFallback == expect["didFallback"]!.GetValue<bool>(),
                          label + " fallback flag");
            }

            if (op == "intent-evaluate")
            {
                var request = new IntentEvaluateRequest(
                    Raw(payload["intentKind"]), Raw(payload["localityId"]),
                    Raw(payload["propertyType"]), Raw(payload["configuration"]), Raw(payload["timeline"]),
                    Raw(payload["budgetMin"]), Raw(payload["budgetMax"]), Raw(payload["lang"]),
                    UnknownKeys(payload, IntentAndGuidanceVocabularies.RequestFields));
                var result = IntentAndGuidanceValidator.ValidateIntent(request);
                Check(result.IsValid == expectedValid, id + " validity");
                Check(result.Error?.Code == expectedCode, id + " error code");
                if (result.Error is not null) observedErrors.Add(result.Error);
                if (result.IsValid)
                {
                    var expectedBudget = Raw(expect["budgetState"]);
                    if (expectedBudget is not null)
                        Check(BudgetStateWire(result.Value!.BudgetState) == expectedBudget,
                              id + " budget state " + expectedBudget);
                    CheckResolution(result.Value!.Locale, id);
                }
                intentExamples++;
            }
            else if (op == "locality-by-id")
            {
                var result = IntentAndGuidanceValidator.ValidateLocalityId(Raw(payload["id"]));
                Check(result.IsValid == expectedValid, id + " validity");
                Check(result.Error?.Code == expectedCode, id + " error code");
                if (result.Error is not null) observedErrors.Add(result.Error);
                CheckResolution(IntentAndGuidanceValidator.ResolveLocale(Raw(payload["lang"])), id);
                detailExamples++;
            }
            else if (op == "localities-list")
            {
                CheckResolution(IntentAndGuidanceValidator.ResolveLocale(Raw(payload["lang"])), id);
                listExamples++;
            }
        }
        Check(intentExamples == 16, "all 16 intent-evaluate request examples exercised");
        Check(detailExamples == 3, "all 3 locality-by-id request examples exercised");
        Check(listExamples == 2, "all 2 localities-list request examples exercised");
        Check(transportExamples == 2, "2 payloadByReference transport examples acknowledged");

        // App-owned constants must mirror the accepted contract, not invent values.
        void CheckArray(string[] actual, JsonNode? node, string label)
        {
            var expected = node!.AsArray().Select(item => item!.GetValue<string>()).ToArray();
            Check(actual.SequenceEqual(expected), label);
        }

        var constraints = contract["constraints"]!.AsObject();
        CheckArray(IntentAndGuidanceErrorCodes.All, constraints["errorCodes"], "exact accepted error-code set");
        var intent = constraints["intent"]!.AsObject();
        CheckArray(IntentAndGuidanceVocabularies.IntentKinds, intent["intentKind"], "intent kinds match contract");
        CheckArray(IntentAndGuidanceVocabularies.Configurations, intent["configuration"], "configurations match contract");
        CheckArray(IntentAndGuidanceVocabularies.Timelines, intent["timeline"], "timelines match contract");
        CheckArray(IntentAndGuidanceVocabularies.PropertyTypes, intent["propertyType"], "property types match contract");
        CheckArray(IntentAndGuidanceVocabularies.Localities, intent["localityId"], "approved localities match contract");
        Check(intent["rejectUnknownAsWildcard"]!.GetValue<bool>() is false, "unknown locality is never a wildcard");

        var budget = constraints["budget"]!.AsObject();
        Check(budget["integerRupees"]!.GetValue<bool>() && budget["finiteRequired"]!.GetValue<bool>(),
              "budget is integer and finite by contract");
        Check(budget["zeroIsValid"]!.GetValue<bool>() is false, "zero is invalid by contract");
        Check(IntentAndGuidanceLimits.MaxSafeBudgetInr == budget["maxSafe"]!.GetValue<long>(),
              "10^10 INR safe bound matches contract");
        Check(constraints["identifier"]!["localityIdMaxLength"]!.GetValue<int>() ==
              IntentAndGuidanceLimits.LocalityIdMaxLength, "locality id max length matches contract");
        Check(constraints["cohortPrivacy"]!["minSampleN"]!.GetValue<int>() ==
              IntentAndGuidanceLimits.MinCohortSampleN, "cohort suppression threshold matches contract");

        var localeConstraint = constraints["locale"]!.AsObject();
        CheckArray(IntentAndGuidanceVocabularies.Locales, localeConstraint["allowed"], "supported locales match contract");
        Check(localeConstraint["default"]!.GetValue<string>() == IntentAndGuidanceLimits.DefaultLocale,
              "default locale matches contract");
        var payloadConstraint = constraints["payload"]!.AsObject();
        Check(payloadConstraint["maxBytes"]!.GetValue<int>() == IntentAndGuidanceLimits.MaxPayloadBytes, "payload byte cap matches contract");
        Check(payloadConstraint["maxStringLength"]!.GetValue<int>() == IntentAndGuidanceLimits.MaxStringLength, "string cap matches contract");
        Check(payloadConstraint["maxBudgetRawLength"]!.GetValue<int>() == IntentAndGuidanceLimits.MaxBudgetRawLength,
              "budget raw cap matches contract");

        var units = contract["units"]!.AsObject();
        Check(units["currency"]!.GetValue<string>() == IntentAndGuidanceLimits.Currency, "INR currency matches contract");
        Check(units["budgetUnit"]!.GetValue<string>() == IntentAndGuidanceLimits.BudgetUnit, "budget unit matches contract");
        Check(units["medianUnit"]!.GetValue<string>() == IntentAndGuidanceLimits.MedianUnit, "median unit matches contract");
        Check(units["sampleNUnit"]!.GetValue<string>() == IntentAndGuidanceLimits.SampleNUnit, "sample unit matches contract");

        var redaction = contract["redaction"]!.AsObject();
        Check(redaction["marker"]!.GetValue<string>() == IntentAndGuidanceLimits.RedactionMarker,
              "redaction marker matches contract");
        var forbidden = redaction["forbiddenRequestFields"]!.AsObject();
        CheckArray(IntentAndGuidanceVocabularies.ForbiddenContactFields, forbidden["contact"], "contact fields match contract");
        CheckArray(IntentAndGuidanceVocabularies.ForbiddenDocumentFields, forbidden["document"], "document fields match contract");
        CheckArray(IntentAndGuidanceVocabularies.DisallowedExtraFields, forbidden["extra"], "extra fields match contract");
        var provenance = contract["provenance"]!.AsObject();
        Check(provenance["kind"]!.GetValue<string>() == IntentAndGuidanceLimits.SyntheticProvenanceKind,
              "synthetic provenance kind matches contract");
        Check(provenance["notLive"]!.GetValue<bool>() && provenance["noSourceRightsClaim"]!.GetValue<bool>()
              && provenance["noPersistence"]!.GetValue<bool>() && provenance["noContactCollection"]!.GetValue<bool>(),
              "provenance truth flags match contract");

        static IntentEvaluateRequest ValidBuy(string? min = null, string? max = null, string? lang = "en",
            IReadOnlyList<string>? unknown = null) =>
            new("buy", "pune", "apartment", "2-bhk", "0-3-months", min, max, lang, unknown);

        void IntentCase(string label, IntentEvaluateRequest? request, string? expectedCode,
            IntentBudgetState? expectedState = null)
        {
            var result = IntentAndGuidanceValidator.ValidateIntent(request);
            if (expectedCode is null)
            {
                Check(result.IsValid, label + " accepted");
                Check(result.Error is null, label + " has no error envelope");
                if (expectedState is not null)
                    Check(result.Value!.BudgetState == expectedState, label + " budget state");
            }
            else
            {
                Check(!result.IsValid && result.Error?.Code == expectedCode, label + " rejected as " + expectedCode);
                Check(result.Value is null, label + " yields no normalized preview");
                if (result.Error is not null) observedErrors.Add(result.Error);
            }
        }

        IntentCase("valid bounded buy", ValidBuy("2500000", "6000000"), null, IntentBudgetState.Valid);
        IntentCase("omitted budget", ValidBuy(), null, IntentBudgetState.Missing);
        IntentCase("partial budget stays valid", ValidBuy("2500000", null), null, IntentBudgetState.Valid);
        IntentCase("max safe budget boundary", ValidBuy("10000000000", "10000000000"), null, IntentBudgetState.Valid);
        IntentCase("zero minimum", ValidBuy("0", "6000000"), IntentAndGuidanceErrorCodes.InvalidBudgetZero);
        IntentCase("zero maximum", ValidBuy("2500000", "0"), IntentAndGuidanceErrorCodes.InvalidBudgetZero);
        IntentCase("negative minimum", ValidBuy("-1"), IntentAndGuidanceErrorCodes.InvalidBudgetNegative);
        IntentCase("overflow minimum", ValidBuy("10000000001"), IntentAndGuidanceErrorCodes.InvalidBudgetTooLarge);
        IntentCase("exponent overflow", ValidBuy("1e30"), IntentAndGuidanceErrorCodes.InvalidBudgetTooLarge);
        IntentCase("NaN minimum", ValidBuy("NaN"), IntentAndGuidanceErrorCodes.InvalidBudgetNonFinite);
        IntentCase("Infinity maximum", ValidBuy(null, "Infinity"), IntentAndGuidanceErrorCodes.InvalidBudgetNonFinite);
        IntentCase("fractional rupees", ValidBuy("1.5"), IntentAndGuidanceErrorCodes.InvalidBudgetNonFinite);
        IntentCase("reversed bounds", ValidBuy("6000000", "2500000"), IntentAndGuidanceErrorCodes.InvalidBudgetRange);
        IntentCase("unknown intent kind", new("invest", "pune", null, null, null, null, null, "en"),
            IntentAndGuidanceErrorCodes.InvalidIntentKind);
        IntentCase("unknown property type", new("buy", "pune", "penthouse", null, null, null, null, "en"),
            IntentAndGuidanceErrorCodes.InvalidPropertyType);
        IntentCase("unknown configuration", new("buy", "pune", null, "5-bhk", null, null, null, "en"),
            IntentAndGuidanceErrorCodes.InvalidConfiguration);
        IntentCase("unknown timeline", new("buy", "pune", null, null, "soon", null, null, "en"),
            IntentAndGuidanceErrorCodes.InvalidTimeline);
        IntentCase("unknown intent locality", new("buy", "mumbai", null, null, null, null, null, "en"),
            IntentAndGuidanceErrorCodes.InvalidLocality);
        IntentCase("hostile intent locality", new("buy", "../../etc/passwd", null, null, null, null, null, "en"),
            IntentAndGuidanceErrorCodes.InvalidLocalityId);
        IntentCase("overlong locality id", new("buy", new string('a', 65), null, null, null, null, null, "en"),
            IntentAndGuidanceErrorCodes.InvalidLocalityId);
        IntentCase("case-mismatched locality id", new("buy", "Pune", null, null, null, null, null, "en"),
            IntentAndGuidanceErrorCodes.InvalidLocalityId);
        IntentCase("null request", null, IntentAndGuidanceErrorCodes.InvalidIntentKind);

        foreach (var field in IntentAndGuidanceVocabularies.ForbiddenContactFields)
            IntentCase("private contact field " + field, ValidBuy(unknown: [field]),
                IntentAndGuidanceErrorCodes.PrivateFieldsPresent);
        foreach (var field in IntentAndGuidanceVocabularies.ForbiddenDocumentFields)
            IntentCase("private document field " + field, ValidBuy(unknown: [field]),
                IntentAndGuidanceErrorCodes.PrivateFieldsPresent);
        foreach (var field in IntentAndGuidanceVocabularies.DisallowedExtraFields)
            IntentCase("extra field " + field, ValidBuy(unknown: [field]), IntentAndGuidanceErrorCodes.UnknownField);
        IntentCase("arbitrary unknown field", ValidBuy(unknown: ["x-custom"]), IntentAndGuidanceErrorCodes.UnknownField);
        IntentCase("private field wins over unknown field", ValidBuy(unknown: ["ownerPhone", "x-custom"]),
            IntentAndGuidanceErrorCodes.PrivateFieldsPresent);

        var hostileLocale = IntentAndGuidanceValidator.ResolveLocale("../../etc/passwd");
        Check(hostileLocale.DidFallback && hostileLocale.Resolved == IntentAndGuidanceLimits.DefaultLocale,
              "hostile locale falls back to en");
        Check(hostileLocale.Requested == IntentAndGuidanceLimits.RedactionMarker,
              "hostile locale requested tag is redacted");
        Check(hostileLocale.FallbackReason == IntentAndGuidanceLimits.FallbackReason,
              "hostile locale fallback reason is bounded and client-safe");
        Check(IntentAndGuidanceValidator.ResolveLocale("hi").DidFallback, "unsupported locale falls back to en");
        Check(IntentAndGuidanceValidator.ResolveLocale("  ").Resolved == IntentAndGuidanceLimits.DefaultLocale
              && !IntentAndGuidanceValidator.ResolveLocale("  ").DidFallback,
              "missing locale uses en default without fallback");
        Check(IntentAndGuidanceValidator.ResolveLocale("en-IN").Resolved == "en"
              && !IntentAndGuidanceValidator.ResolveLocale("en-IN").DidFallback,
              "BCP-47 en primary tag resolves to en");
        Check(IntentAndGuidanceValidator.ResolveLocale("mr-IN").Resolved == "mr"
              && !IntentAndGuidanceValidator.ResolveLocale("mr-IN").DidFallback,
              "BCP-47 mr primary tag resolves to mr");
        Check(IntentAndGuidanceValidator.ResolveLocale("mr").CatalogReviewStatus ==
              IntentAndGuidanceLimits.MarathiCatalogReviewStatus, "Marathi catalog stays draft-pending review");
        Check(IntentAndGuidanceValidator.ResolveLocale("en\u0001").Requested ==
              IntentAndGuidanceLimits.RedactionMarker, "control-character locale tag is redacted");

        foreach (var sampleN in new int?[] { null, -1, 0, 4, 9, 10, 12, int.MaxValue })
        {
            var guidance = MarketGuidance.FromSampleN(sampleN);
            Check(guidance.MedianInr is null, "median never leaks a raw figure for sampleN=" + sampleN);
            Check(guidance.Unit == IntentAndGuidanceLimits.MedianUnit, "guidance unit is explicit for sampleN=" + sampleN);
            if (sampleN is null || sampleN < 0)
            {
                Check(guidance.State == MarketGuidance.Unavailable && guidance.SampleN is null,
                      "absent/invalid sampleN is UNAVAILABLE with null sampleN");
            }
            else if (sampleN < IntentAndGuidanceLimits.MinCohortSampleN)
            {
                Check(guidance.State == MarketGuidance.Suppressed && guidance.SampleN == sampleN,
                      "sampleN below 10 is SUPPRESSED without a median");
            }
            else
            {
                Check(guidance.State == MarketGuidance.Unavailable && guidance.SampleN == sampleN,
                      "sampleN at or above 10 stays UNAVAILABLE without source rights");
            }
        }

        var supplied = IntentPreviewProvenance.Synthetic("pune", "pcmc");
        Check(supplied.Kind == IntentAndGuidanceLimits.SyntheticProvenanceKind && supplied.NotLive
              && supplied.NoSourceRightsClaim && supplied.NoPersistence && supplied.NoContactCollection
              && supplied.SourceFixtureIds.SequenceEqual(new[] { "pune", "pcmc" }),
              "synthetic provenance is explicit and carries bounded fixture ids");
        var boundary = IntentPreviewBoundary.Synthetic();
        Check(boundary.Mode == IntentAndGuidanceLimits.BoundaryMode
              && boundary.PersistenceState == IntentAndGuidanceLimits.PersistenceState
              && !boundary.SavedSearchPersisted && !boundary.ContactConsentCollected && !boundary.ContactRequired
              && !boundary.DocumentRequired && !boundary.StorageWritesAllowed && !boundary.PaidEnabled,
              "boundary flags deny saved search, contact, storage and paid behavior");

        // Non-vacuity: the checks must discriminate valid from invalid, suppressed
        // from available, and private from generic unknown fields.
        Check(IntentAndGuidanceValidator.ValidateIntent(ValidBuy()).IsValid
              != IntentAndGuidanceValidator.ValidateIntent(ValidBuy("0")).IsValid,
              "non-vacuity: zero budget is distinguishable from missing budget");
        Check(MarketGuidance.FromSampleN(4).State != MarketGuidance.FromSampleN(12).State,
              "non-vacuity: suppressed and unavailable guidance differ");
        Check(IntentAndGuidanceValidator.ResolveLocale("hi").DidFallback
              != IntentAndGuidanceValidator.ResolveLocale("en").DidFallback,
              "non-vacuity: locale fallback is distinguishable");
        Check(IntentAndGuidanceValidator.ValidateIntent(ValidBuy(unknown: ["ownerPhone"])).Error!.Code
              != IntentAndGuidanceValidator.ValidateIntent(ValidBuy(unknown: ["x-custom"])).Error!.Code,
              "non-vacuity: private and unknown field outcomes differ");

        foreach (var error in observedErrors)
        {
            Check(error.ClientSafe && IntentAndGuidanceErrorCodes.All.Contains(error.Code),
                  "error " + error.Code + " is client-safe and in the accepted set");
            Check(!error.Message.Contains("Exception", StringComparison.OrdinalIgnoreCase)
                  && !error.Message.Contains("StackTrace", StringComparison.OrdinalIgnoreCase)
                  && !error.Message.Contains("property-api", StringComparison.OrdinalIgnoreCase)
                  && !error.Message.Contains('/') && !error.Message.Contains('\\') && !error.Message.Contains('@'),
                  "error " + error.Code + " message has no diagnostic or private detail");
        }

        return checks;
    }
}
