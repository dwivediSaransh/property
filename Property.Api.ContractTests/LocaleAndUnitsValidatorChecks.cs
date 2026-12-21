using System.Globalization;
using System.Text.Json.Nodes;
using Property.Api.Application;
using Property.Api.Domain;

// Focused MHP-NET-057 checks: exercise the real pure domain types and validator
// against every accepted NET056 example plus explicit positive, negative,
// hostile-payload, closed-envelope and non-coercion cases. No HTTP endpoint,
// identity, persistence, provider or client cutover is exercised here
// (NET-058 service, NET-059 route and NET-060 parity are later slices).
public static class LocaleAndUnitsValidatorChecks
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

        var repoRoot = Environment.GetEnvironmentVariable("PROPERTY_REPO_ROOT");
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
        static decimal? RawNumber(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<decimal>(out var number) ? number : null;
        static string[] UnknownKeys(JsonObject payload, string[] allowed) =>
            payload.Select(pair => pair.Key)
                   .Where(key => !allowed.Contains(key, StringComparer.Ordinal))
                   .ToArray();
        static string[] Strings(JsonNode? node) =>
            node!.AsArray().Select(item => item!.GetValue<string>()).ToArray();

        var catalogAllowed = new[] { "lang" };
        var formatAllowed = new[] { "locale", "value", "fromUnit", "toUnit", "numeralSystem" };
        var observedCodes = new HashSet<string>(StringComparer.Ordinal);

        void CheckErrorShape(string label, LocaleAndUnitsValidationResult result)
        {
            Check(!result.Valid && result.Errors.Count > 0 && result.CatalogQuery is null && result.FormatQuery is null,
                  label + " returns only a denied envelope with no projection");
            foreach (var error in result.Errors)
            {
                observedCodes.Add(error.Code);
                Check(error.ClientSafe && LocaleAndUnitsErrorCodes.All.Contains(error.Code, StringComparer.Ordinal),
                      label + " uses a closed client-safe error code " + error.Code);
                Check(error.Message == LocaleAndUnitsErrorCodes.ClientMessages[error.Code],
                      label + " uses bounded client-safe message for " + error.Code);
                Check(new[] { LocaleAndUnitsLimits.FieldRequest, LocaleAndUnitsLimits.FieldLang,
                              LocaleAndUnitsLimits.FieldLocale, LocaleAndUnitsLimits.FieldValue,
                              LocaleAndUnitsLimits.FieldFromUnit, LocaleAndUnitsLimits.FieldToUnit,
                              LocaleAndUnitsLimits.FieldNumeralSystem }.Contains(error.Field, StringComparer.Ordinal),
                      label + " field label comes from the closed set");
                Check(!error.Message.Contains("Exception", StringComparison.OrdinalIgnoreCase)
                      && !error.Message.Contains("StackTrace", StringComparison.OrdinalIgnoreCase)
                      && !error.Message.Contains("property-api", StringComparison.OrdinalIgnoreCase)
                      && !error.Message.Contains('/') && !error.Message.Contains('\\')
                      && !error.Message.Contains('@') && !error.Message.Contains('<')
                      && !error.Message.Contains('>') && !error.Message.Contains('\''),
                      label + " error message has no diagnostic, echo or private detail");
            }
        }

        LocaleAndUnitsValidationResult Catalog(string? lang, bool present = true, params string[] unknown) =>
            LocaleAndUnitsValidator.ValidateCatalog(new LocaleCatalogQueryRequest(lang, present, unknown));

        LocaleAndUnitsValidationResult Format(
            string? locale = "en", decimal? value = null, string? text = null, bool valuePresent = true,
            string? from = "Guntha", string? to = "SqFt", string? numerals = null, params string[] unknown) =>
            LocaleAndUnitsValidator.ValidateFormat(new FormatUnitsRequest(
                locale, value, text, valuePresent, from, to, numerals, unknown));

        // Contract identity, boundary and closed vocabulary parity.
        Check(contract["contract"]?.GetValue<string>() == LocaleAndUnitsLimits.Contract,
              "NET056 contract identity matches domain constant");
        Check(contract["story"]?.GetValue<string>() == LocaleAndUnitsLimits.ContractStory,
              "contract story is the accepted predecessor MHP-NET-056");
        Check(contract["languageNeutral"]?.GetValue<bool>() is true
              && contract["boundary"]?["runtimeEndpointInThisSlice"]?.GetValue<bool>() is false
              && contract["boundary"]?["provenanceOnly"]?.GetValue<bool>() is true,
              "contract is language-neutral, reserves no endpoint and stays provenance only");
        Check(contract["locales"]!["supported"]!.AsArray().Select(item => item!.GetValue<string>())
                .SequenceEqual(LocaleAndUnitsLimits.SupportedLocales),
              "supported locale set matches accepted contract");
        var contractCodes = contract["validation"]!["errorCodes"]!.AsArray()
            .Select(item => item!.GetValue<string>()).OrderBy(code => code, StringComparer.Ordinal).ToArray();
        Check(LocaleAndUnitsErrorCodes.All.OrderBy(code => code, StringComparer.Ordinal)
                .SequenceEqual(contractCodes), "closed error code set matches contract");
        Check(LocaleAndUnitsErrorCodes.ClientMessages.Keys.OrderBy(key => key, StringComparer.Ordinal)
                .SequenceEqual(contractCodes), "every closed code has bounded client-safe copy");
        Check(contract["validation"]!["errorEnvelope"]!["error"]!["clientSafe"]?.GetValue<bool>() is true
              && RawString(contract["validation"]!["errorEnvelope"]!["error"]!["code"]!) == "string from errorCodes",
              "client-safe error envelope shape matches contract");

        // Source-verified catalog dictionaries and review semantics.
        var english = contract["catalogDictionaries"]!["englishCanonical"]!.AsObject();
        var marathi = contract["catalogDictionaries"]!["marathiDraft"]!.AsObject();
        Check(english.Count == 23 && marathi.Count == 23
              && LocaleCatalogDictionaries.EnglishCanonical.Count == 23
              && LocaleCatalogDictionaries.MarathiDraft.Count == 23,
              "both 23-key source-verified dictionaries are present");
        foreach (var pair in english)
            Check(LocaleCatalogDictionaries.EnglishCanonical.TryGetValue(pair.Key, out var text)
                  && text == pair.Value!.GetValue<string>(), "English key " + pair.Key + " is verbatim");
        foreach (var pair in marathi)
            Check(LocaleCatalogDictionaries.MarathiDraft.TryGetValue(pair.Key, out var text)
                  && text == pair.Value!.GetValue<string>(), "Marathi draft key " + pair.Key + " is verbatim");
        Check(LocaleCatalogDictionaries.ReviewStatus("en") == contract["locales"]!["reviewStatusByLocale"]!["en"]!.GetValue<string>()
              && LocaleCatalogDictionaries.ReviewStatus("mr") == contract["locales"]!["reviewStatusByLocale"]!["mr"]!.GetValue<string>(),
              "review statuses match canonical English and draft Marathi contract values");
        Check(Strings(contract["examples"]![6]!["payload"]!["pendingHumanGates"])
                .SequenceEqual(LocaleAndUnitsLimits.PendingHumanGatesMarathi),
              "draft Marathi response pending human gates match contract");
        Check(LocaleCatalogDictionaries.ForLocale("mr")["discovery.heading"]
                  == marathi["discovery.heading"]!.GetValue<string>()
              && LocaleCatalogDictionaries.ForLocale("en")["discovery.heading"]
                  == english["discovery.heading"]!.GetValue<string>(),
              "closed dictionary lookup is locale-specific with no invented string");

        // Devanagari one-to-one digit mapping and bidirectional round trip.
        var digitMap = contract["numerals"]!["marathiDevanagariDigits"]!.AsObject();
        for (var digit = 0; digit <= 9; digit++)
        {
            var glyph = ((char)('\u0966' + digit)).ToString();
            Check(RawString(digitMap[glyph]) == digit.ToString(CultureInfo.InvariantCulture)
                  && DevanagariNumerals.TryToLatin(glyph, out var value) && value == digit
                  && DevanagariNumerals.ToDevanagari(digit.ToString(CultureInfo.InvariantCulture)) == glyph,
                  "digit " + digit + " maps one-to-one with U+0966..U+096F");
        }
        foreach (var example in contract["numerals"]!["conversionExamples"]!.AsArray())
        {
            var latin = example!["latin"]!.GetValue<string>();
            var devanagari = example["devanagari"]!.GetValue<string>();
            Check(DevanagariNumerals.ToDevanagari(latin) == devanagari
                  && DevanagariNumerals.TryToLatin(devanagari, out var parsed)
                  && parsed.ToString(CultureInfo.InvariantCulture) == latin,
                  "numeral round trip " + latin + " <-> " + devanagari);
        }
        Check(!DevanagariNumerals.TryToLatin("१२x", out _)
              && !DevanagariNumerals.TryToLatin("१.२.३", out _)
              && !DevanagariNumerals.TryToLatin("", out _)
              && !DevanagariNumerals.TryToLatin("1२", out _),
              "malformed, mixed-script and empty numeral strings fail closed");

        // Exact land-unit ratios, including the SI-derived Hectare rational.
        var ratios = contract["landUnits"]!["exactIntegerConversions"]!.AsObject();
        Check(ratios["Guntha_to_SqFt"]!.GetValue<long>() == 1089
              && ratios["Acre_to_Guntha"]!.GetValue<long>() == 40
              && ratios["Acre_to_SqFt"]!.GetValue<long>() == 43560,
              "exact integer conversion ratios match accepted contract");
        Check(MaharashtraLandUnits.SqFtPerUnit(LandUnit.Guntha).Numerator == 1089
              && MaharashtraLandUnits.SqFtPerUnit(LandUnit.Acre).Numerator == 43560
              && MaharashtraLandUnits.SqFtPerUnit(LandUnit.SqFt).Numerator.IsOne,
              "domain ratios use integer numerators for Guntha/SqFt/Acre");
        var hectare = contract["landUnits"]!["hectare"]!["sqFtPerHectare"]!.AsObject();
        Check(MaharashtraLandUnits.SqFtPerUnit(LandUnit.Hectare).Numerator
                == hectare["numerator"]!.GetValue<long>()
              && MaharashtraLandUnits.SqFtPerUnit(LandUnit.Hectare).Denominator
                == hectare["denominator"]!.GetValue<long>(),
              "Hectare uses the exact SI-derived rational, not a binary float");
        Check(MaharashtraLandUnits.Convert(2m, LandUnit.Guntha, LandUnit.SqFt) == new LandUnitQuantity(2178, 1)
              && MaharashtraLandUnits.Convert(40m, LandUnit.Guntha, LandUnit.Acre) == new LandUnitQuantity(1, 1)
              && MaharashtraLandUnits.Convert(1m, LandUnit.Acre, LandUnit.SqFt) == new LandUnitQuantity(43560, 1)
              && MaharashtraLandUnits.Convert(0m, LandUnit.Guntha, LandUnit.SqFt) == new LandUnitQuantity(0, 1),
              "Guntha/SqFt/Acre conversion is exact, including exact zero");
        Check(MaharashtraLandUnits.Convert(1m, LandUnit.Hectare, LandUnit.SqFt).ToDecimal(6) == 107639.104167m,
              "Hectare decimal display derives from the rational at 6-decimal half-up scale");
        Check(MaharashtraLandUnits.Convert(12.5m, LandUnit.Guntha, LandUnit.SqFt)
                == new LandUnitQuantity(27225, 2),
              "fractional Guntha conversion stays an exact rational");
        Check(MaharashtraLandUnits.Label(LandUnit.Acre, "mr") == "\u090f\u0915\u0930"
              && MaharashtraLandUnits.Label(LandUnit.SqFt, "en") == "SqFt"
              && !MaharashtraLandUnits.TryParse("guntha", out _)
              && !MaharashtraLandUnits.TryParse("sqft", out _),
              "unit labels are locale-specific and unit parsing is case-sensitive");

        // Every accepted request/response example against real domain behavior.
        foreach (var example in contract["examples"]!.AsArray())
        {
            var node = example!.AsObject();
            var id = node["id"]!.GetValue<string>();
            var operation = node["op"]!.GetValue<string>();
            var payload = node["payload"]!.AsObject();
            var expect = node["expect"]!.AsObject();
            var shouldBeValid = expect["valid"]!.GetValue<bool>();
            var expectedCode = RawString(expect["errorCode"]);

            if (node["direction"]!.GetValue<string>() == "request")
            {
                var result = operation == "GET_LOCALE_CATALOG"
                    ? LocaleAndUnitsValidator.ValidateCatalog(new LocaleCatalogQueryRequest(
                        RawString(payload["lang"]), payload.ContainsKey("lang"), UnknownKeys(payload, catalogAllowed)))
                    : LocaleAndUnitsValidator.ValidateFormat(new FormatUnitsRequest(
                        RawString(payload["locale"]), RawNumber(payload["value"]), RawString(payload["value"]),
                        payload.ContainsKey("value"), RawString(payload["fromUnit"]), RawString(payload["toUnit"]),
                        RawString(payload["numeralSystem"]), UnknownKeys(payload, formatAllowed)));
                Check(result.Valid == shouldBeValid, id + " validity matches contract example");
                if (expectedCode is null)
                    Check(result.Valid && result.Errors.Count == 0, id + " accepted example has no errors");
                else
                {
                    Check(result.Errors.Count == 1 && result.Errors[0].Code == expectedCode,
                          id + " rejection code matches contract example");
                    CheckErrorShape(id, result);
                }
            }
            else if (operation == "GET_LOCALE_CATALOG")
            {
                var locale = payload["locale"]!.GetValue<string>();
                var query = LocaleCatalogQueries.For(locale);
                Check(query.Locale == locale && query.ResolvedLocale == payload["resolvedLocale"]!.GetValue<string>()
                      && query.ReviewStatus == payload["reviewStatus"]!.GetValue<string>(),
                      id + " catalog query locale/resolution/review status match golden");
                Check(query.UsedEnglishFallback == payload["usedEnglishFallback"]!.GetValue<bool>(),
                      id + " English fallback flag matches golden");
                var messages = payload["messages"]!.AsObject();
                Check(messages.All(pair => LocaleCatalogDictionaries.ForLocale(locale)
                          .TryGetValue(pair.Key, out var text) && text == pair.Value!.GetValue<string>()),
                      id + " response messages are verbatim closed catalog values");
            }
            else if (expectedCode is not null)
            {
                var code = payload["error"]!["code"]!.GetValue<string>();
                var message = payload["error"]!["message"]!.GetValue<string>();
                var clientSafe = payload["error"]!["clientSafe"]!.GetValue<bool>();
                Check(code == expectedCode && message == LocaleAndUnitsErrorCodes.ClientMessages[code] && clientSafe,
                      id + " golden error envelope is closed, bounded and client-safe");
            }
            else
            {
                var locale = payload["locale"]!.GetValue<string>();
                var from = payload["fromUnit"]!.GetValue<string>();
                var to = payload["toUnit"]!.GetValue<string>();
                // Response goldens carry normalizedValue, not the original value.
                var valueNode = payload["value"] ?? payload["normalizedValue"];
                var rawResult = RawNumber(payload["result"]) ?? decimal.Parse(payload["result"]!.GetValue<string>(), CultureInfo.InvariantCulture);
                var parsed = valueNode is null ? 0m : (RawNumber(valueNode) ?? 0m);
                if (RawString(valueNode) is { } numeralText)
                    DevanagariNumerals.TryToLatin(numeralText, out parsed);
                var query = LocaleAndUnitsValidator.ValidateFormat(new FormatUnitsRequest(
                    locale, valueNode is JsonValue number && number.TryGetValue<decimal>(out _) ? parsed : null,
                    RawString(valueNode), valueNode is not null, from, to, null)).FormatQuery!;
                Check(query.Value == parsed && query.Locale == locale && query.FromUnit.ToString() == from
                      && query.ToUnit.ToString() == to, id + " accepted format query preserves locale and unit pair");
                Check(MaharashtraLandUnits.Convert(parsed, query.FromUnit, query.ToUnit).ToDecimal(6) == rawResult,
                      id + " golden conversion result is exact");
                var digits = rawResult.ToString(CultureInfo.InvariantCulture);
                var display = payload["display"]!.GetValue<string>();
                var rendered = display.Any(character => character is >= '\u0966' and <= '\u096F')
                    ? DevanagariNumerals.ToDevanagari(digits)
                    : digits;
                Check(display == rendered + " " + MaharashtraLandUnits.Label(query.ToUnit, locale),
                      id + " display uses the closed locale unit label and numeral system");
            }
        }

        // Strict locale behavior: shared-shape normalization, no silent fallback.
        Check(Catalog("en").FormatQuery is null && Catalog("en").CatalogQuery!.Locale == "en"
              && Catalog("mr").CatalogQuery!.Locale == "mr"
              && Catalog("mr-IN").CatalogQuery!.Locale == "mr"
              && Catalog("mr_IN").CatalogQuery!.Locale == "mr"
              && Catalog("mr_IN_XYZ").CatalogQuery!.Locale == "mr"
              && Catalog("EN").CatalogQuery!.Locale == "en",
              "supported, regional and case-variant tags normalize to their primary locale");
        Check(Catalog(null, present: false).CatalogQuery!.Locale == "en",
              "absent lang defaults to English on the catalog query only");
        foreach (var bad in new[] { "hi", "en-!!", "  ", "e", "english", "mr-", "12", "mr_IN_XYZ_TOO_LONG_SUFFIX" })
        {
            var result = Catalog(bad);
            Check(!result.Valid && result.Errors[0].Code == LocaleAndUnitsErrorCodes.InvalidLocale,
                  "unsupported or malformed lang is strictly rejected: " + bad);
            CheckErrorShape("lang " + bad, result);
        }
        Check(!Format(locale: null).Valid && Format(locale: null).Errors[0].Code == LocaleAndUnitsErrorCodes.InvalidLocale,
              "POST locale is required and never defaults");

        // Numeric non-coercion and exact negative/non-numeric classification.
        Check(Format(value: -1m).Errors[0].Code == LocaleAndUnitsErrorCodes.InvalidNegativeValue,
              "negative numeric value is INVALID_NEGATIVE_VALUE");
        Check(Format(value: 0m).Valid && Format(value: 0m).FormatQuery!.Value == 0m,
              "zero is a finite exact value, not missing or unavailable");
        foreach (var bad in new[] { "twelve", "-1", "+1", "1e5", " 12", "12 ", "1,2", "1..2", ".5", "1/2" })
        {
            var result = Format(text: bad);
            Check(!result.Valid && result.Errors[0].Code == LocaleAndUnitsErrorCodes.InvalidNumericValue,
                  "non-numeric or unsafe string rejected: " + bad);
            CheckErrorShape("value " + bad, result);
        }
        foreach (var bad in new[] { "NaN", "Infinity", "-Infinity", "१२x", "१.२.३", "1२" })
        {
            var result = Format(text: bad);
            Check(!result.Valid && result.Errors[0].Code == LocaleAndUnitsErrorCodes.InvalidNumericValue,
                  "non-finite or mixed-script string rejected: " + bad);
        }
        Check(Format(valuePresent: false).Errors[0].Code == LocaleAndUnitsErrorCodes.InvalidNumericValue
              && Format(value: null, text: null).Errors[0].Code == LocaleAndUnitsErrorCodes.InvalidNumericValue,
              "missing or null value is never coerced to zero");
        Check(Format(value: 1_000_000_000_001m).Errors[0].Code == LocaleAndUnitsErrorCodes.InvalidNumericValue
              && Format(value: 1_000_000_000_000m).Valid,
              "numeric value is bounded at 1e12 inclusive");
        Check(Format(text: "१२५०").Valid && Format(text: "१२५०").FormatQuery!.Value == 1250m,
              "Devanagari numeral input normalizes to the canonical finite value");

        // Unit and numeral-system closed vocabulary.
        Check(Format(value: 1m, from: "guntha").Errors[0].Code == LocaleAndUnitsErrorCodes.InvalidUnit
              && Format(value: 1m, to: "sqft").Errors[0].Code == LocaleAndUnitsErrorCodes.InvalidUnit
              && Format(value: 1m, from: "Bigha").Errors[0].Code == LocaleAndUnitsErrorCodes.InvalidUnit,
              "unknown and case-variant units are rejected");
        Check(Format(value: 1m, from: null).Errors[0].Code == LocaleAndUnitsErrorCodes.InvalidUnitPair
              && Format(value: 1m, to: "").Errors[0].Code == LocaleAndUnitsErrorCodes.InvalidUnitPair,
              "missing source or target unit is INVALID_UNIT_PAIR");
        Check(Format(value: 1m, numerals: null).FormatQuery!.NumeralSystem == LocaleAndUnitsLimits.NumeralLatin
              && Format(value: 1m, numerals: "devanagari").FormatQuery!.NumeralSystem == LocaleAndUnitsLimits.NumeralDevanagari,
              "numeral system defaults to latin and accepts the closed devanagari value");
        Check(Format(value: 1m, numerals: "DEVANAGARI").Errors[0].Code == LocaleAndUnitsErrorCodes.MalformedRequest,
              "unknown numeral system is rejected with a bounded envelope");

        // Hostile payloads, private fields and bounded size: no echo, no leak.
        var hostile = new[]
        {
            "<script>alert(1)</script>", "javascript:alert(1)", "${jndi:ldap://x}", "{{7*7}}",
            "%3cscript%3e", "onerror=alert", "'; DROP TABLE properties;--", "../secrets",
            "..\\secrets", "union select", "@@version", ((char)0).ToString() + "x",
        };
        foreach (var marker in hostile)
        {
            var catalogResult = Catalog(marker);
            Check(!catalogResult.Valid && (catalogResult.Errors[0].Code == LocaleAndUnitsErrorCodes.MalformedRequest
                  || catalogResult.Errors[0].Code == LocaleAndUnitsErrorCodes.InvalidLocale),
                  "hostile lang payload fails closed");
            Check(catalogResult.Errors.All(error => !error.Message.Contains(marker, StringComparison.Ordinal)
                  && !error.Field.Contains(marker, StringComparison.Ordinal)),
                  "hostile lang payload is never echoed through the catalog envelope");

            var formatResult = Format(text: marker).Errors[0].Code == LocaleAndUnitsErrorCodes.InvalidNumericValue
                ? Format(value: 1m, from: marker)
                : Format(text: marker);
            Check(!formatResult.Valid && (formatResult.Errors[0].Code == LocaleAndUnitsErrorCodes.MalformedRequest
                  || formatResult.Errors[0].Code == LocaleAndUnitsErrorCodes.InvalidNumericValue),
                  "hostile format payload fails closed");
            Check(formatResult.Errors.All(error => !error.Message.Contains(marker, StringComparison.Ordinal)
                  && !error.Field.Contains(marker, StringComparison.Ordinal)),
                  "hostile format payload is never echoed through the format envelope");
        }
        foreach (var privateField in new[] { "ownerPhone", "aadhaar", "grantEntitlement", "isAdmin", "randomKey" })
        {
            var result = Format(value: 1m, unknown: new[] { privateField });
            Check(!result.Valid && result.Errors[0].Code == LocaleAndUnitsErrorCodes.MalformedRequest
                  && !result.Errors[0].Message.Contains(privateField, StringComparison.Ordinal),
                  "unknown/private field is rejected without echo: " + privateField);
        }
        Check(Catalog("en", true, Enumerable.Repeat("x", 33).ToArray()).Errors[0].Code
                == LocaleAndUnitsErrorCodes.OversizedRequest,
              "too many unknown fields yield OVERSIZED_REQUEST");
        Check(Catalog(new string('a', 200)).Errors[0].Code == LocaleAndUnitsErrorCodes.OversizedRequest,
              "oversized lang string yields OVERSIZED_REQUEST");
        Check(Format(text: new string('9', 200)).Errors[0].Code == LocaleAndUnitsErrorCodes.OversizedRequest,
              "oversized numeric string yields OVERSIZED_REQUEST");

        // Non-vacuity and closed-code reachability. Each representative denial
        // is re-checked through the same envelope validator so the observed set
        // comes from real outcomes, not asserted constants.
        CheckErrorShape("reachable invalid locale", Catalog("hi"));
        CheckErrorShape("reachable negative value", Format(value: -1m));
        CheckErrorShape("reachable invalid numeric", Format(text: "twelve"));
        CheckErrorShape("reachable invalid unit", Format(value: 1m, from: "Bigha"));
        CheckErrorShape("reachable invalid unit pair", Format(value: 1m, from: null));
        CheckErrorShape("reachable malformed request", Format(value: 1m, numerals: "DEVANAGARI"));
        CheckErrorShape("reachable oversized request", Catalog(new string('a', 200)));
        Check(observedCodes.SetEquals(LocaleAndUnitsErrorCodes.All),
              "all seven declared error codes were actually exercised by real validator outcomes");
        Check(LocaleAndUnitsValidator.ValidateCatalog(null).Valid is false
              && LocaleAndUnitsValidator.ValidateFormat(null).Valid is false,
              "null requests fail closed instead of throwing or defaulting");
        Check(MaharashtraLandUnits.Convert(2m, LandUnit.Guntha, LandUnit.SqFt)
              != MaharashtraLandUnits.Convert(3m, LandUnit.Guntha, LandUnit.SqFt)
              && LocaleCatalogDictionaries.EnglishCanonical["discovery.heading"]
                 != LocaleCatalogDictionaries.MarathiDraft["discovery.heading"],
              "golden-data assertions are sensitive to changed domain values");

        Console.WriteLine($"MHP-NET-057 focused validator checks passed: {checks}");
        return checks;
    }
}
