using System.Globalization;
using System.Text.Json.Nodes;
using Property.Api.Application;
using Property.Api.Domain;
using Property.Api.Infrastructure;

// Focused MHP-NET-058 checks: drive the real application service through the
// accepted NET056 examples using the real synthetic catalogue adapter. They
// prove the structured en/mr catalog, exact Devanagari/Latin numeral conversion,
// exact Guntha/SqFt/Acre arithmetic with no floating-point drift, closed key
// sets, reader integration and bounded client-safe errors. No HTTP route,
// identity, entitlement, provider, persistence or client cutover is exercised
// here (NET-059/060).
public static class LocaleAndUnitsPreviewServiceChecks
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
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "contracts", "api-preview", "LOCALE_AND_UNITS_PREVIEW_CONTRACT.json")))
                dir = dir.Parent;
            repoRoot = dir?.FullName;
        }
        if (string.IsNullOrWhiteSpace(repoRoot))
            throw new InvalidOperationException("NET056 contract not found; set PROPERTY_REPO_ROOT");
        var contractPath = Path.Combine(repoRoot, "contracts", "api-preview",
            "LOCALE_AND_UNITS_PREVIEW_CONTRACT.json");
        var contract = JsonNode.Parse(await File.ReadAllTextAsync(contractPath, cancellationToken))!.AsObject();

        static string? RawString(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;
        static decimal? Decimal(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<decimal>(out var number) ? number : null;
        static bool? Bool(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<bool>(out var flag) ? flag : null;
        static string[] UnknownKeys(JsonObject payload, string[] allowed) =>
            payload.Select(pair => pair.Key)
                   .Where(key => !allowed.Contains(key, StringComparer.Ordinal))
                   .ToArray();

        JsonObject? Example(string id)
        {
            foreach (var entry in contract["examples"]!.AsArray())
            {
                var example = entry!.AsObject();
                if (example["id"]?.GetValue<string>() == id) return example;
            }
            return null;
        }

        LocaleCatalogQueryRequest BuildCatalog(JsonObject payload) => new(
            RawString(payload["lang"]), payload.ContainsKey("lang"), UnknownKeys(payload, ["lang"]));

        FormatUnitsRequest BuildFormat(JsonObject payload) => new(
            RawString(payload["locale"]),
            Decimal(payload["value"]),
            RawString(payload["value"]),
            payload.ContainsKey("value"),
            RawString(payload["fromUnit"]),
            RawString(payload["toUnit"]),
            RawString(payload["numeralSystem"]),
            UnknownKeys(payload, ["locale", "value", "fromUnit", "toUnit", "numeralSystem"]));

        void CheckBoundary(LocaleAndUnitsBoundary boundary, string label) =>
            Check(boundary == LocaleAndUnitsBoundary.Synthetic()
                  && boundary.Stateless && !boundary.Persisted && !boundary.RuntimeEndpointInThisSlice
                  && !boundary.ProviderCall && !boundary.PiiLogged && !boundary.ExternalNetworkCall,
                  label + " keeps the stateless/no-provider/no-persistence boundary disclosure");

        void CheckProvenance(LocaleAndUnitsPreviewProvenance? provenance, string label) =>
            Check(provenance is not null
                  && provenance.Kind == LocaleAndUnitsLimits.SyntheticProvenanceKind
                  && provenance.NotLive && provenance.NoSourceRightsClaim
                  && provenance.NoLitigationClearanceClaim
                  && provenance.Statement == LocaleAndUnitsLimits.ProvenanceStatement,
                  label + " carries full synthetic provenance");

        void CheckSafeError(
            bool valid, string? outcome, IReadOnlyList<LocaleAndUnitsError> errors,
            string? expectedCode, string label)
        {
            Check(!valid && outcome == LocaleAndUnitsPreviewService.OutcomeRejected
                  && errors.Count == 1 && errors[0].ClientSafe
                  && errors[0].Code == expectedCode
                  && errors[0].Message == LocaleAndUnitsErrorCodes.ClientMessages[errors[0].Code],
                  label + " bounded client-safe error with no projection");
            Check(!errors[0].Message.Any(char.IsDigit)
                  && !errors[0].Message.Contains("Exception", StringComparison.OrdinalIgnoreCase)
                  && !errors[0].Message.Contains("StackTrace", StringComparison.OrdinalIgnoreCase)
                  && !errors[0].Message.Contains('/') && !errors[0].Message.Contains('\\')
                  && !errors[0].Message.Contains('@'),
                  label + " error message echoes no value, path or diagnostic detail");
        }

        Check(contract["contract"]?.GetValue<string>() == LocaleAndUnitsLimits.Contract
              && contract["story"]?.GetValue<string>() == LocaleAndUnitsLimits.ContractStory,
              "service is bounded to the accepted predecessor NET056 contract");

        var service = new LocaleAndUnitsPreviewService(new SyntheticLocaleAndUnitsPreviewRead());

        // Every accepted request example flows through the real service and the
        // real synthetic adapter, not a hand-built result.
        int requestExamples = 0, acceptedExamples = 0, rejectedExamples = 0;
        foreach (var entry in contract["examples"]!.AsArray())
        {
            var example = entry!.AsObject();
            if (example["direction"]?.GetValue<string>() != "request") continue;
            var id = example["id"]!.GetValue<string>();
            var op = example["op"]!.GetValue<string>();
            var payload = example["payload"]!.AsObject();
            var expect = example["expect"]!.AsObject();
            var valid = expect["valid"]!.GetValue<bool>();
            var expectedCode = RawString(expect["errorCode"]);

            if (op == "GET_LOCALE_CATALOG")
            {
                var result = await service.GetCatalogAsync(BuildCatalog(payload), cancellationToken);
                Check(result.Valid == valid, id + " catalog validity matches example");
                Check(result.Error?.Code == expectedCode, id + " catalog error code matches example");
                CheckBoundary(result.Boundary, id);
                if (valid)
                {
                    Check(result.Locale is not null && result.ResolvedLocale is not null
                          && result.Messages.Count == LocaleCatalogDictionaries.EnglishCanonical.Count
                          && result.SourceFixtureId is not null && result.Provenance is not null,
                          id + " accepted catalog carries only its bounded projection");
                    CheckProvenance(result.Provenance, id);
                    acceptedExamples++;
                }
                else
                {
                    CheckSafeError(result.Valid, result.Outcome, result.Errors, expectedCode, id);
                    Check(result.Messages.Count == 0 && result.SourceFixtureId is null,
                          id + " rejected catalog carries no messages or fixture id");
                    rejectedExamples++;
                }
            }
            else
            {
                var result = await service.FormatAsync(BuildFormat(payload), cancellationToken);
                Check(result.Valid == valid, id + " format validity matches example");
                Check(result.Error?.Code == expectedCode, id + " format error code matches example");
                CheckBoundary(result.Boundary, id);
                if (valid)
                {
                    Check(result.Locale is not null && result.FromUnit is not null && result.ToUnit is not null
                          && !string.IsNullOrWhiteSpace(result.Display) && result.SourceFixtureId is not null,
                          id + " accepted format carries only its bounded projection");
                    CheckProvenance(result.Provenance, id);
                    acceptedExamples++;
                }
                else
                {
                    CheckSafeError(result.Valid, result.Outcome, result.Errors, expectedCode, id);
                    Check(result.Display is null && result.SourceFixtureId is null,
                          id + " rejected format carries no display or fixture id");
                    rejectedExamples++;
                }
            }
            requestExamples++;
        }
        Check(requestExamples == 13 && acceptedExamples == 6 && rejectedExamples == 7,
              "all 13 request examples exercised through the service (6 accepted, 7 rejected)");

        // Full closed-key parity with the accepted NET056 web catalog dictionaries.
        var catalogs = contract["catalogDictionaries"]!.AsObject();
        foreach (var (dictionaryKey, locale, reviewStatus) in new[]
        {
            ("englishCanonical", LocaleAndUnitsLimits.LocaleEn, LocaleAndUnitsLimits.ReviewStatusEnglish),
            ("marathiDraft", LocaleAndUnitsLimits.LocaleMr, LocaleAndUnitsLimits.ReviewStatusMarathi),
        })
        {
            var expected = catalogs[dictionaryKey]!.AsObject();
            var result = await service.GetCatalogAsync(new LocaleCatalogQueryRequest(locale, true), cancellationToken);
            Check(result.Valid && result.Messages.Count == expected.Count
                  && result.ReviewStatus == reviewStatus
                  && result.UsedEnglishFallback == false
                  && result.SourceFixtureId is not null,
                  dictionaryKey + " catalog count, review status and fixture id match contract");
            foreach (var pair in expected)
            {
                Check(result.Messages.TryGetValue(pair.Key, out var value)
                      && value == pair.Value!.GetValue<string>(),
                      dictionaryKey + " exact source string for key " + pair.Key);
            }
        }
        var mrGates = await service.GetCatalogAsync(
            new LocaleCatalogQueryRequest(LocaleAndUnitsLimits.LocaleMr, true), cancellationToken);
        Check(mrGates.PendingHumanGates.SequenceEqual(LocaleAndUnitsLimits.PendingHumanGatesMarathi),
              "draft Marathi catalog keeps both pending human gates in contract order");

        // Golden response examples compared field by field against real results.
        void CheckCatalogGolden(string id, JsonObject golden, LocaleCatalogResult result)
        {
            var expected = golden["payload"]!.AsObject();
            Check(result.Locale == RawString(expected["locale"])
                  && result.ResolvedLocale == RawString(expected["resolvedLocale"])
                  && result.UsedEnglishFallback == Bool(expected["usedEnglishFallback"])
                  && result.ReviewStatus == RawString(expected["reviewStatus"]),
                  id + " locale, resolution, fallback and review status match golden");
            foreach (var pair in expected["messages"]!.AsObject())
            {
                Check(result.Messages.TryGetValue(pair.Key, out var value)
                      && value == pair.Value!.GetValue<string>(),
                      id + " golden message key " + pair.Key);
            }
            var provenance = expected["provenance"]!.AsObject();
            Check(result.Provenance is not null
                  && result.Provenance.Kind == RawString(provenance["kind"])
                  && result.Provenance.NotLive == Bool(provenance["notLive"])
                  && result.Provenance.NoSourceRightsClaim == Bool(provenance["noSourceRightsClaim"]),
                  id + " golden synthetic provenance markers match");
        }

        void CheckFormatGolden(string id, JsonObject golden, LocaleFormatResult result)
        {
            var expected = golden["payload"]!.AsObject();
            var representation = expected["resultRepresentation"];
            Check(result.Valid
                  && result.Locale == RawString(expected["locale"])
                  && result.NormalizedValue == Decimal(expected["normalizedValue"])
                  && result.Result == Decimal(expected["result"])
                  && result.IsExactInteger
                  && Decimal(representation) == result.Result
                  && result.Display == RawString(expected["display"]),
                  id + " exact result, representation and display match golden");
            var provenance = expected["provenance"]!.AsObject();
            Check(result.Provenance is not null
                  && result.Provenance.Kind == RawString(provenance["kind"])
                  && result.Provenance.NotLive == Bool(provenance["notLive"]),
                  id + " golden synthetic provenance markers match");
        }

        var catalogGoldenPairs = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["catalog-resp-en"] = "catalog-req-en",
            ["catalog-resp-mr"] = "catalog-req-mr",
        };
        foreach (var (goldenId, requestId) in catalogGoldenPairs)
        {
            var golden = Example(goldenId);
            var requestExample = Example(requestId);
            Check(golden is not null && requestExample is not null, goldenId + " paired examples present");
            var result = await service.GetCatalogAsync(
                BuildCatalog(requestExample!["payload"]!.AsObject()), cancellationToken);
            Check(result.Valid, goldenId + " service accepts the paired request");
            CheckCatalogGolden(goldenId, golden!, result);
            CheckBoundary(result.Boundary, goldenId);
        }

        var formatGoldenPairs = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["format-resp-guntha-sqft"] = "format-req-guntha-sqft",
            ["format-resp-guntha-acre"] = "format-req-guntha-acre",
            ["format-resp-devanagari-normalize"] = "format-req-devanagari-normalize",
        };
        foreach (var (goldenId, requestId) in formatGoldenPairs)
        {
            var golden = Example(goldenId);
            var requestExample = Example(requestId);
            Check(golden is not null && requestExample is not null, goldenId + " paired examples present");
            var result = await service.FormatAsync(
                BuildFormat(requestExample!["payload"]!.AsObject()), cancellationToken);
            Check(result.Valid, goldenId + " service accepts the paired request");
            CheckFormatGolden(goldenId, golden!, result);
            CheckBoundary(result.Boundary, goldenId);
        }

        var errorGolden = Example("format-resp-error");
        Check(errorGolden is not null, "format-resp-error golden present");
        var expectedError = errorGolden!["payload"]!["error"]!.AsObject();
        var negativeResult = await service.FormatAsync(
            BuildFormat(Example("format-req-negative")!["payload"]!.AsObject()), cancellationToken);
        CheckSafeError(negativeResult.Valid, negativeResult.Outcome, negativeResult.Errors,
            RawString(expectedError["code"]), "format-resp-error");
        Check(negativeResult.Error!.Message == RawString(expectedError["message"])
              && negativeResult.Error.ClientSafe == Bool(expectedError["clientSafe"]),
              "format-resp-error exact bounded client-safe envelope matches golden");

        // Contract goldens as explicit deterministic assertions.
        Check(contract["goldens"]!.AsArray().Count == 4, "four contract goldens present");
        foreach (var (value, expected) in new[] { (2m, 2178m), (1m, 1089m), (0m, 0m) })
        {
            var result = await service.FormatAsync(
                new FormatUnitsRequest("en", value, null, true, "Guntha", "SqFt", null), cancellationToken);
            Check(result.Valid && result.Result == expected && result.IsExactInteger
                  && result.Display == expected.ToString(CultureInfo.InvariantCulture) + " SqFt",
                  "exact-guntha-sqft: " + value + " Guntha -> " + expected + " SqFt with no drift");
        }
        foreach (var (request, expectedResult, expectedDisplay) in new[]
        {
            (new FormatUnitsRequest("en", 40m, null, true, "Guntha", "Acre", null), 1m, "1 Acre"),
            (new FormatUnitsRequest("en", 1m, null, true, "Acre", "Guntha", null), 40m, "40 Guntha"),
            (new FormatUnitsRequest("en", 1m, null, true, "Acre", "SqFt", null), 43560m, "43560 SqFt"),
        })
        {
            var result = await service.FormatAsync(request, cancellationToken);
            Check(result.Valid && result.Result == expectedResult && result.IsExactInteger
                  && result.Display == expectedDisplay,
                  "exact-acre-guntha: " + request.FromUnit + " -> " + request.ToUnit + " exact integer");
        }
        foreach (var (latin, devanagari) in new[]
        {
            ("1250", "१२५०"), ("0", "०"), ("40", "४०"), ("1089", "१०८९"),
        })
        {
            var roundTrip = DevanagariNumerals.TryToLatin(devanagari, out var parsed);
            Check(DevanagariNumerals.ToDevanagari(latin) == devanagari
                  && roundTrip && parsed == decimal.Parse(latin, CultureInfo.InvariantCulture),
                  "exact-numeral: " + latin + " <-> " + devanagari + " round trip is identity");
        }
        var devanagariInput = await service.FormatAsync(
            new FormatUnitsRequest("mr", null, "१२५०", true, "SqFt", "SqFt", "devanagari"), cancellationToken);
        Check(devanagariInput.Valid && devanagariInput.NormalizedValue == 1250m
              && devanagariInput.Result == 1250m && devanagariInput.Display == "१२५० चौरस फूट",
              "exact-numeral: Devanagari input normalized then rendered back in Marathi numerals");

        // Unknown/private keys are rejected before analysis and never echoed.
        var unknownFormat = await service.FormatAsync(
            new FormatUnitsRequest("en", 1m, null, true, "Guntha", "SqFt", null, ["governmentId"]),
            cancellationToken);
        CheckSafeError(unknownFormat.Valid, unknownFormat.Outcome, unknownFormat.Errors,
            LocaleAndUnitsErrorCodes.MalformedRequest, "unknown private key on format");
        var unknownCatalog = await service.GetCatalogAsync(
            new LocaleCatalogQueryRequest("en", true, ["aadhaarNumber"]), cancellationToken);
        CheckSafeError(unknownCatalog.Valid, unknownCatalog.Outcome, unknownCatalog.Errors,
            LocaleAndUnitsErrorCodes.MalformedRequest, "unknown private key on catalog");
        Check(!unknownFormat.Errors[0].Message.Contains("governmentId", StringComparison.Ordinal)
              && !unknownCatalog.Errors[0].Message.Contains("aadhaarNumber", StringComparison.Ordinal),
              "unknown keys are never echoed in an error envelope");

        // A reader gap must not invent a locale, widen to English or emit a projection.
        var noFixture = new LocaleAndUnitsPreviewService(new NoFixtureRead());
        var gapCatalog = await noFixture.GetCatalogAsync(
            new LocaleCatalogQueryRequest("en", true), cancellationToken);
        var gapFormat = await noFixture.FormatAsync(
            new FormatUnitsRequest("en", 2m, null, true, "Guntha", "SqFt", null), cancellationToken);
        CheckSafeError(gapCatalog.Valid, gapCatalog.Outcome, gapCatalog.Errors,
            LocaleAndUnitsErrorCodes.InvalidLocale, "reader-gap catalog");
        CheckSafeError(gapFormat.Valid, gapFormat.Outcome, gapFormat.Errors,
            LocaleAndUnitsErrorCodes.InvalidLocale, "reader-gap format");
        Check(gapCatalog.Messages.Count == 0 && gapFormat.Display is null,
              "reader gap emits no catalog messages and no display");

        // Reader integration is observable: identical validated evidence against
        // different fixture ids keeps the projection but changes the fixture id.
        var reader = new SyntheticLocaleAndUnitsPreviewRead();
        var enFixture = await reader.GetAsync("en", cancellationToken);
        var mrFixture = await reader.GetAsync("mr", cancellationToken);
        Check(enFixture is not null && mrFixture is not null
              && enFixture.SourceFixtureId != mrFixture.SourceFixtureId
              && enFixture.ReviewStatus != mrFixture.ReviewStatus,
              "reader returns distinct bounded en/mr fixture snapshots");
        Check(await reader.GetAsync("hi", cancellationToken) is null,
              "reader never fabricates a fixture for an unsupported locale");

        // Defensive guards, cancellation and non-vacuity.
        try { _ = new LocaleAndUnitsPreviewService(null!); throw new InvalidOperationException("null reader accepted"); }
        catch (ArgumentNullException) { Check(true, "null read port is rejected at construction"); }
        using (var cancelled = new CancellationTokenSource())
        {
            cancelled.Cancel();
            try
            {
                await service.GetCatalogAsync(new LocaleCatalogQueryRequest("en", true), cancelled.Token);
                throw new InvalidOperationException("pre-cancelled token ignored on catalog");
            }
            catch (OperationCanceledException) { Check(true, "pre-cancelled token stops catalog projection"); }
            try
            {
                await service.FormatAsync(
                    new FormatUnitsRequest("en", 1m, null, true, "Guntha", "SqFt", null), cancelled.Token);
                throw new InvalidOperationException("pre-cancelled token ignored on format");
            }
            catch (OperationCanceledException) { Check(true, "pre-cancelled token stops format projection"); }
        }
        Check(mrFixture!.Messages.Count == LocaleCatalogDictionaries.EnglishCanonical.Count
              && !ReferenceEquals(mrFixture.Messages, LocaleCatalogDictionaries.MarathiDraft),
              "adapter returns a bounded snapshot, not the shared domain dictionary");
        Check(unknownFormat.Valid != devanagariInput.Valid
              && gapFormat.Valid != devanagariInput.Valid
              && enFixture!.ReviewStatus != mrFixture!.ReviewStatus,
              "non-vacuity: accepted, rejected and reader-gap outcomes are distinguishable");

        return checks;
    }

    // No-fixture port for the reader-gap negative proof: a validated locale with
    // no catalogue snapshot behaves exactly like an unsupported locale.
    private sealed class NoFixtureRead : ILocaleAndUnitsPreviewRead
    {
        public ValueTask<LocalePreviewFixture?> GetAsync(
            string locale, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return ValueTask.FromResult<LocalePreviewFixture?>(null);
        }
    }
}
