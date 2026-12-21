using System.Net;
using System.Numerics;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Property.Api.Domain;

// MHP-NET-060: whole-wire web/mobile compatibility for the accepted NET056
// locale-catalog and unit-formatting preview contract. Every expectation is
// loaded from LOCALE_AND_UNITS_PREVIEW_CONTRACT.json and exercised against the
// real numeric-loopback GET /property/preview/locale/catalog and POST
// /property/preview/locale/format-units routes delivered by MHP-NET-059. This
// is a distinct compatibility pass over the NET057/058/059 suites: it reconciles
// the accepted wire shape against web locale.ts and mobile preview-locale.ts
// read-only, carries synthetic provenance through real responses, proves
// Devanagari numeral fidelity and exact Maharashtra land-unit arithmetic,
// rejects forged headers without granting a principal, walks every response key
// for extra private fields, and confirms previously accepted neighbouring
// routes are unchanged. No client, shared package, identity, entitlement grant,
// persistence, provider, external network, PII log or human gate is modified.
public static class LocaleAndUnitsPreviewCompatibilityChecks
{
    private const string CatalogRoute = "/property/preview/locale/catalog";
    private const string FormatRoute = "/property/preview/locale/format-units";
    private const string ContractRelativePath =
        "contracts/api-preview/LOCALE_AND_UNITS_PREVIEW_CONTRACT.json";
    private const string WebLocaleRelativePath = ".property-parity/apps/property/src/app/locale.ts";
    private const string WebFiltersRelativePath = ".property-parity/apps/property/src/app/search-filters.ts";
    private const string MobileLocaleRelativePath = ".property-parity/apps/property-mobile/src/preview-locale.ts";

    public static async Task<int> RunAsync(
        HttpClient client,
        Func<Task<bool>>? hasPrincipalAsync = null,
        CancellationToken cancellationToken = default)
    {
        int checks = 0;
        void Check(bool condition, string label)
        {
            if (!condition) throw new InvalidOperationException(label);
            checks++;
            Console.WriteLine($"PASS {label}");
        }

        var repoRoot = ResolveRepoRoot(ContractRelativePath);
        var contract = JsonNode.Parse(
            await File.ReadAllTextAsync(Path.Combine(repoRoot, ContractRelativePath), cancellationToken))!.AsObject();

        // ---- Accepted contract identity, boundary and closed vocabulary. ----
        Check(contract["contract"]?.GetValue<string>() == LocaleAndUnitsLimits.Contract
              && contract["story"]?.GetValue<string>() == LocaleAndUnitsLimits.ContractStory
              && contract["languageNeutral"]?.GetValue<bool>() == true
              && contract["version"]?.GetValue<int>() == 1,
              "accepted NET056 locale/unit contract loaded for compatibility checks");
        var boundary = contract["boundary"]!.AsObject();
        Check(boundary["runtimeEndpointInThisSlice"]?.GetValue<bool>() == false
              && boundary["provenanceOnly"]?.GetValue<bool>() == true
              && !string.IsNullOrWhiteSpace(boundary["gatesUnwaived"]?.GetValue<string>()),
              "accepted contract keeps the synthetic stateless, provenance-only, gates-unwaived boundary");
        var provenance = contract["provenance"]!.AsObject();
        Check(provenance["kind"]?.GetValue<string>() == LocaleAndUnitsLimits.SyntheticProvenanceKind
              && provenance["notLive"]?.GetValue<bool>() == true
              && provenance["noSourceRightsClaim"]?.GetValue<bool>() == true
              && provenance["noTitleOrOwnershipClaim"]?.GetValue<bool>() == true
              && provenance["noLitigationClearanceClaim"]?.GetValue<bool>() == true
              && provenance["noGateWaiver"]?.GetValue<bool>() == true
              && provenance["statement"]?.GetValue<string>() is string statement
              && statement.Contains("explicit synthetic provenance", StringComparison.Ordinal)
              && statement.Contains("never presented as human-approved translations", StringComparison.Ordinal),
              "accepted contract provenance equals the implemented synthetic non-claim set");
        var validation = contract["validation"]!.AsObject();
        var closedCodes = validation["errorCodes"]!.AsArray()
            .Select(node => node!.GetValue<string>()).ToHashSet(StringComparer.Ordinal);
        Check(validation["httpStatus"]?.GetValue<int>() == 400
              && validation["errorEnvelope"]!["error"]!["clientSafe"]?.GetValue<bool>() == true
              && closedCodes.SetEquals(LocaleAndUnitsErrorCodes.All),
              "bounded HTTP 400, client-safe envelope and closed error-code set match the validator vocabulary");
        Check(LocaleAndUnitsErrorCodes.All.All(code =>
                  LocaleAndUnitsErrorCodes.ClientMessages.TryGetValue(code, out var message)
                  && !string.IsNullOrWhiteSpace(message)
                  && !message.Any(char.IsDigit)),
              "every closed error code has constant client-safe copy with no echoed value");

        var operations = contract["operations"]!.AsArray().Select(node => node!.AsObject()).ToArray();
        var catalog = operations.Single(operation => operation["id"]?.GetValue<string>() == "GET_LOCALE_CATALOG");
        var format = operations.Single(operation => operation["id"]?.GetValue<string>() == "POST_FORMAT_UNITS");
        Check(catalog["method"]?.GetValue<string>() == HttpMethod.Get.Method
              && catalog["path"]?.GetValue<string>() == CatalogRoute
              && format["method"]?.GetValue<string>() == HttpMethod.Post.Method
              && format["path"]?.GetValue<string>() == FormatRoute,
              "accepted contract names the exact GET catalog and POST format routes");
        var langParam = catalog["queryParameters"]!["lang"]!.AsObject();
        Check(langParam["default"]?.GetValue<string>() == LocaleAndUnitsLimits.LocaleEn
              && langParam["allowedAfterNormalization"]!.AsArray()
                     .Select(node => node!.GetValue<string>()).ToArray()
                     .SequenceEqual(LocaleAndUnitsLimits.SupportedLocales),
              "catalog lang default and normalized allow-list equal the supported .NET locales");
        Check(contract["locales"]!["supported"]!.AsArray()
                  .Select(node => node!.GetValue<string>()).ToArray()
                  .SequenceEqual(LocaleAndUnitsLimits.SupportedLocales)
              && contract["locales"]!["reviewStatusByLocale"]![LocaleAndUnitsLimits.LocaleEn]?.GetValue<string>()
                 == LocaleAndUnitsLimits.ReviewStatusEnglish
              && contract["locales"]!["reviewStatusByLocale"]![LocaleAndUnitsLimits.LocaleMr]?.GetValue<string>()
                 == LocaleAndUnitsLimits.ReviewStatusMarathi,
              "accepted locales and per-locale review statuses equal the .NET vocabulary");

        // ---- Catalog dictionaries: exact 23-key en/mr source subset. ----
        var dictionaries = contract["catalogDictionaries"]!.AsObject();
        foreach (var (contractKey, expected) in new[]
        {
            ("englishCanonical", LocaleCatalogDictionaries.EnglishCanonical),
            ("marathiDraft", LocaleCatalogDictionaries.MarathiDraft),
        })
        {
            var embedded = dictionaries[contractKey]!.AsObject();
            Check(embedded.Count == expected.Count
                  && embedded.All(pair => expected.TryGetValue(pair.Key, out var value)
                                          && pair.Value!.GetValue<string>() == value),
                  contractKey + " contract dictionary equals the exact .NET source-verified subset");
        }

        // ---- Numeral fidelity and land-unit arithmetic in the accepted contract. ----
        var digits = contract["numerals"]!["marathiDevanagariDigits"]!.AsObject();
        Check(digits.Count == 10 && Enumerable.Range(0, 10).All(n =>
                  digits["०१२३४५६७८९"[n].ToString()]?.GetValue<string>() ==
                  n.ToString(System.Globalization.CultureInfo.InvariantCulture)),
              "contract Devanagari digit map is the one-to-one U+0966..U+096F set");
        var conversionExamples = contract["numerals"]!["conversionExamples"]!.AsArray();
        Check(conversionExamples.Count == 4 && conversionExamples.All(node =>
              {
                  var pair = node!.AsObject();
                  var latin = pair["latin"]!.GetValue<string>();
                  return DevanagariNumerals.ToDevanagari(latin) == pair["devanagari"]!.GetValue<string>()
                         && DevanagariNumerals.TryToLatin(pair["devanagari"]!.GetValue<string>(), out var parsed)
                         && parsed.ToString(System.Globalization.CultureInfo.InvariantCulture) == latin;
              }),
              "every contract numeral example round-trips through the .NET converter");
        var landUnits = contract["landUnits"]!.AsObject();
        Check(landUnits["supported"]!.AsArray().Select(node => node!.GetValue<string>()).ToArray()
                  .SequenceEqual(LocaleAndUnitsLimits.SupportedUnits),
              "accepted land units equal the four .NET-supported units");
        var exact = landUnits["exactIntegerConversions"]!.AsObject();
        Check(exact["Guntha_to_SqFt"]!.GetValue<int>() == 1089
              && exact["Acre_to_Guntha"]!.GetValue<int>() == 40
              && exact["Acre_to_SqFt"]!.GetValue<int>() == 43560,
              "contract exact integer ratios match the Maharashtra land-unit constants");
        var hectare = landUnits["hectare"]!["sqFtPerHectare"]!.AsObject();
        var (hectareNum, hectareDen) = MaharashtraLandUnits.SqFtPerUnit(LandUnit.Hectare);
        Check(hectare["numerator"]!.GetValue<long>() == (long)hectareNum
              && hectare["denominator"]!.GetValue<long>() == (long)hectareDen,
              "contract Hectare SI-derived rational equals the .NET exact base-unit ratio");

        var consumerDifferences = contract["consumerDifferences"]!.AsArray()
            .Select(node => node!.AsObject()).ToDictionary(node => node["field"]!.GetValue<string>(), StringComparer.Ordinal);
        Check(consumerDifferences.Count == 3
              && new[] { "unsupported lang", "Marathi completeness", "land units" }
                  .All(field => consumerDifferences.TryGetValue(field, out var entry)
                                && !string.IsNullOrWhiteSpace(entry["web"]?.GetValue<string>())
                                && !string.IsNullOrWhiteSpace(entry["mobile"]?.GetValue<string>())
                                && !string.IsNullOrWhiteSpace(entry["reconciliation"]?.GetValue<string>())),
              "three web/mobile consumer differences are documented with reconciliation");

        // ---- Web locale.ts reconciled against the accepted wire. ----
        var webPath = Path.Combine(repoRoot, WebLocaleRelativePath.Replace('/', Path.DirectorySeparatorChar));
        var filtersPath = Path.Combine(repoRoot, WebFiltersRelativePath.Replace('/', Path.DirectorySeparatorChar));
        var mobilePath = Path.Combine(repoRoot, MobileLocaleRelativePath.Replace('/', Path.DirectorySeparatorChar));
        foreach (var path in new[] { webPath, filtersPath, mobilePath })
            if (!File.Exists(path))
                throw new InvalidOperationException("web/mobile inspection source not found; set PROPERTY_REPO_ROOT: " + path);
        var web = await File.ReadAllTextAsync(webPath, cancellationToken);
        var filters = await File.ReadAllTextAsync(filtersPath, cancellationToken);
        var mobile = await File.ReadAllTextAsync(mobilePath, cancellationToken);

        string[] Union(string source, string pattern)
        {
            var match = Regex.Match(source, pattern);
            if (!match.Success) return [];
            return match.Groups[1].Value.Split('|')
                .Select(part => part.Trim().Trim('\'', '"', ' '))
                .Where(part => part.Length > 0).ToArray();
        }

        Check(Union(web, @"export type SupportedDiscoveryLocale\s*=\s*([^;]+);")
                  .SequenceEqual(LocaleAndUnitsLimits.SupportedLocales)
              && web.Contains("SUPPORTED_DISCOVERY_LOCALES: readonly SupportedDiscoveryLocale[] = ['en', 'mr'] as const", StringComparison.Ordinal),
              "web SupportedDiscoveryLocale and the declared array are exactly en|mr");
        Check(web.Contains("MARATHI_CATALOG_REVIEW_STATUS = '" + LocaleAndUnitsLimits.ReviewStatusMarathi + "' as const", StringComparison.Ordinal)
              && web.Contains("DISCOVERY_LANG_PARAM = 'lang' as const", StringComparison.Ordinal)
              && filters.Contains("DISCOVERY_LANG_PARAM", StringComparison.Ordinal)
              && filters.Contains("resolveDiscoveryLocale", StringComparison.Ordinal),
              "web review status and canonical lang param agree with the contract and filter serializer");

        var keyBlock = Regex.Match(web, @"export const DISCOVERY_MESSAGE_KEYS\s*:\s*readonly DiscoveryMessageKey\[\]\s*=\s*\[([\s\S]*?)\]\s*as const;");
        var registeredKeys = keyBlock.Success
            ? Regex.Matches(keyBlock.Groups[1].Value, @"'([^']+)'").Select(m => m.Groups[1].Value).ToArray()
            : [];
        var webKeys = registeredKeys.ToHashSet(StringComparer.Ordinal);
        var declaredKeys = Union(web, @"export type DiscoveryMessageKey\s*=\s*([^;]+);");
        Check(keyBlock.Success && registeredKeys.Length == webKeys.Count
              && declaredKeys.Length == webKeys.Count && webKeys.SetEquals(declaredKeys)
              && webKeys.Count >= 147
              && LocaleCatalogDictionaries.EnglishCanonical.Keys.All(webKeys.Contains),
              "web registers every declared catalog key once, retaining the historical minimum and the 23 embedded wire keys");
        string ObjectBody(string source, string marker)
        {
            var start = source.IndexOf(marker, StringComparison.Ordinal);
            if (start < 0) return string.Empty;
            var brace = source.IndexOf('{', start);
            var end = source.IndexOf("\n};", brace, StringComparison.Ordinal);
            return end < 0 ? string.Empty : source[brace..end];
        }
        var englishBody = ObjectBody(web, "export const ENGLISH_DISCOVERY_MESSAGES");
        var marathiBody = ObjectBody(web, "export const DRAFT_MARATHI_DISCOVERY_MESSAGES");
        Check(LocaleCatalogDictionaries.EnglishCanonical.All(pair =>
                  englishBody.Contains("'" + pair.Key + "': '" + pair.Value + "'", StringComparison.Ordinal))
              && LocaleCatalogDictionaries.MarathiDraft.All(pair =>
                  marathiBody.Contains("'" + pair.Key + "': '" + pair.Value + "'", StringComparison.Ordinal)),
              "all 23 en/mr wire strings are verbatim source-verified web locale.ts literals");
        Check(web.Contains("if (!bcp47) return 'en';", StringComparison.Ordinal)
              && web.Contains("return primary === 'mr' ? 'mr' : 'en';", StringComparison.Ordinal)
              && consumerDifferences["unsupported lang"]["reconciliation"]!.GetValue<string>()
                  .Contains("INVALID_LOCALE", StringComparison.Ordinal),
              "web defaults unsupported lang to en while the contract documents strict API rejection");

        // ---- Mobile preview models reconciled without widening the wire. ----
        Check(mobile.Contains("SUPPORTED_PREVIEW_LOCALES = ['en-IN', 'hi-IN', 'mr-IN'] as const", StringComparison.Ordinal)
              && mobile.Contains(LocaleAndUnitsLimits.ReviewStatusMarathi, StringComparison.Ordinal),
              "mobile preview supports regional en-IN/hi-IN/mr-IN tags with the same draft review status");
        Check(mobile.Contains("lowered === 'en-in' || lowered === 'en'", StringComparison.Ordinal)
              && mobile.Contains("lowered === 'hi-in' || lowered === 'hi'", StringComparison.Ordinal)
              && mobile.Contains("lowered === 'mr-in' || lowered === 'mr'", StringComparison.Ordinal),
              "mobile alias mapping folds 'en'/'mr' primary tags into en-IN/mr-IN regional models");
        Check(mobile.Contains("releaseApproved: false as const", StringComparison.Ordinal)
              && mobile.Contains("persistedGlobally: false as const", StringComparison.Ordinal)
              && consumerDifferences["land units"]["reconciliation"]!.GetValue<string>()
                  .Contains("synthetic preview", StringComparison.Ordinal),
              "mobile keeps release/persistence unapproved and land units stay a synthetic preview");

        // ---- Contract-driven example helpers and JSON predicates. ----
        var examples = contract["examples"]!.AsArray().Select(node => node!.AsObject())
            .ToDictionary(node => node["id"]!.GetValue<string>(), StringComparer.Ordinal);
        JsonObject Example(string id) => examples[id];
        JsonObject Payload(string id) => Example(id)["payload"]!.AsObject();
        bool IsRequest(string id) => Example(id)["direction"]?.GetValue<string>() == "request";

        // A null golden value asserts presence and explicit null, not a default.
        // Comparison is recursive at every JSON depth.
        bool Subset(JsonNode? actual, JsonNode? expected)
        {
            if (expected is null) return actual is null;
            if (expected is JsonObject expectedObject)
            {
                if (actual is not JsonObject actualObject) return false;
                foreach (var pair in expectedObject)
                    if (!actualObject.TryGetPropertyValue(pair.Key, out var value)
                        || !Subset(value, pair.Value)) return false;
                return true;
            }
            if (expected is JsonArray expectedArray)
            {
                if (actual is not JsonArray actualArray) return false;
                return expectedArray.Count == actualArray.Count
                       && expectedArray.Zip(actualArray).All(pair => Subset(pair.Second, pair.First));
            }
            return actual is not null && JsonNode.DeepEquals(actual.DeepClone(), expected.DeepClone());
        }

        bool SameKeys(JsonNode? real, JsonNode? expected) =>
            real is JsonObject ro && expected is JsonObject eo &&
            ro.Select(pair => pair.Key).OrderBy(key => key, StringComparer.Ordinal)
                .SequenceEqual(eo.Select(pair => pair.Key).OrderBy(key => key, StringComparer.Ordinal));

        var forbiddenResponse = LocaleAndUnitsLimits.PrivateFields
            .Concat(LocaleAndUnitsLimits.MutationFields).ToHashSet(StringComparer.Ordinal);
        string[] ForbiddenKeys(JsonNode? node)
        {
            var found = new SortedSet<string>(StringComparer.Ordinal);
            void Walk(JsonNode? current)
            {
                if (current is JsonObject obj)
                    foreach (var pair in obj)
                    {
                        if (forbiddenResponse.Contains(pair.Key)) found.Add(pair.Key);
                        Walk(pair.Value);
                    }
                else if (current is JsonArray array)
                    foreach (var value in array) Walk(value);
            }
            Walk(node);
            return found.ToArray();
        }

        async Task<(HttpStatusCode Status, JsonObject? Json, string Body)> GetCatalogAsync(
            string? lang, Action<HttpRequestMessage>? decorate = null)
        {
            var path = CatalogRoute + (lang is null ? string.Empty : "?lang=" + Uri.EscapeDataString(lang));
            using var request = new HttpRequestMessage(HttpMethod.Get, path);
            decorate?.Invoke(request);
            using var response = await client.SendAsync(request, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            JsonObject? parsed = null;
            try { parsed = JsonNode.Parse(body)?.AsObject(); }
            catch (JsonException) { /* bounded non-JSON failure asserted by the caller */ }
            return (response.StatusCode, parsed, body);
        }

        async Task<(HttpStatusCode Status, JsonObject? Json, string Body)> PostFormatAsync(
            string json, Action<HttpRequestMessage>? decorate = null)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, FormatRoute)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json"),
            };
            decorate?.Invoke(request);
            using var response = await client.SendAsync(request, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            JsonObject? parsed = null;
            try { parsed = JsonNode.Parse(body)?.AsObject(); }
            catch (JsonException) { /* bounded non-JSON failure asserted by the caller */ }
            return (response.StatusCode, parsed, body);
        }

        var catalogSuccessKeys = new[]
        {
            "locale", "resolvedLocale", "usedEnglishFallback", "reviewStatus",
            "messages", "pendingHumanGates", "provenance",
        }.ToHashSet(StringComparer.Ordinal);
        var formatSuccessKeys = new[]
        {
            "locale", "normalizedValue", "fromUnit", "toUnit",
            "result", "resultRepresentation", "display", "provenance",
        }.ToHashSet(StringComparer.Ordinal);

        // ---- Every accepted NET056 request example over the real host. ----
        var outcomes = new Dictionary<string, (HttpStatusCode Status, JsonObject Json, string Body)>(StringComparer.Ordinal);
        foreach (var id in examples.Keys.Where(IsRequest).OrderBy(key => key, StringComparer.Ordinal))
        {
            var example = Example(id);
            var expect = example["expect"]!.AsObject();
            var valid = expect["valid"]!.GetValue<bool>();
            var code = expect["errorCode"]?.GetValue<string>();
            var payload = example["payload"]!.AsObject();
            var op = example["op"]!.GetValue<string>();
            var result = op == "GET_LOCALE_CATALOG"
                ? await GetCatalogAsync(RawString(payload["lang"]))
                : await PostFormatAsync(payload.ToJsonString());
            if (result.Json is null) throw new InvalidOperationException(id + " returned a non-JSON body");
            outcomes[id] = (result.Status, result.Json, result.Body);
            AssertNoLeak(result.Body, id, Check);
            var expectedStatus = valid ? HttpStatusCode.OK : HttpStatusCode.BadRequest;
            Check(result.Status == expectedStatus, id + " returns the bounded HTTP status for its accepted outcome");
            Check(ForbiddenKeys(result.Json).Length == 0, id + " carries no forbidden private or mutation response key");
            Check(!result.Json.ContainsKey("boundary") && !result.Json.ContainsKey("fixture"),
                  id + " does not expose an internal transport boundary or fixture id");
            var nonNull = result.Json.Where(pair => pair.Value is not null)
                .Select(pair => pair.Key).ToHashSet(StringComparer.Ordinal);
            Check(nonNull.SetEquals(valid
                      ? (op == "GET_LOCALE_CATALOG" ? catalogSuccessKeys : formatSuccessKeys)
                      : new HashSet<string>(["error"], StringComparer.Ordinal)),
                  id + " exposes exactly the accepted non-null response envelope keys");

            if (!valid)
            {
                var error = result.Json["error"]!.AsObject();
                Check(result.Json.Count == 1 && error.Count == 3,
                      id + " rejected response is only a three-field error envelope");
                Check(error["code"]?.GetValue<string>() == code && closedCodes.Contains(code ?? string.Empty),
                      id + " reports the accepted closed-set code " + code);
                Check(error["clientSafe"]?.GetValue<bool>() == true
                      && error["message"]?.GetValue<string>() == LocaleAndUnitsErrorCodes.ClientMessages[code!],
                      id + " uses the bounded client-safe message without echo");
                foreach (var (key, value) in payload)
                {
                    if (value is not JsonValue scalar || !scalar.TryGetValue<string>(out var text)
                        || string.IsNullOrEmpty(text) || text.Length < 4) continue;
                    Check(!result.Body.Contains(key, StringComparison.Ordinal)
                          && !result.Body.Contains(text, StringComparison.Ordinal),
                          id + " never echoes rejected " + key + " or its supplied value");
                }
            }
            else if (op == "GET_LOCALE_CATALOG")
            {
                var messages = result.Json["messages"]!.AsObject();
                Check(result.Json["reviewStatus"]?.GetValue<string>() is string status
                      && (status == LocaleAndUnitsLimits.ReviewStatusEnglish
                          || status == LocaleAndUnitsLimits.ReviewStatusMarathi),
                      id + " carries only the accepted review status vocabulary");
                Check(messages.Count == LocaleCatalogDictionaries.EnglishCanonical.Count,
                      id + " catalog carries the full source-verified 23-key message subset");
                var prov = result.Json["provenance"]!.AsObject();
                Check(prov["kind"]?.GetValue<string>() == LocaleAndUnitsLimits.SyntheticProvenanceKind
                      && prov["notLive"]?.GetValue<bool>() == true
                      && prov["noSourceRightsClaim"]?.GetValue<bool>() == true,
                      id + " carries synthetic non-claim provenance re-anchored to the preview");
            }
            else
            {
                var prov = result.Json["provenance"]!.AsObject();
                Check(prov["kind"]?.GetValue<string>() == LocaleAndUnitsLimits.SyntheticProvenanceKind
                      && prov["notLive"]?.GetValue<bool>() == true,
                      id + " format result carries synthetic non-live provenance");
            }
        }
        static string? RawString(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;

        // ---- Golden response schema compatibility field-for-field. ----
        foreach (var (requestId, goldenId) in new[]
        {
            ("catalog-req-en", "catalog-resp-en"),
            ("catalog-req-mr", "catalog-resp-mr"),
            ("format-req-guntha-sqft", "format-resp-guntha-sqft"),
            ("format-req-guntha-acre", "format-resp-guntha-acre"),
            ("format-req-devanagari-normalize", "format-resp-devanagari-normalize"),
            ("format-req-negative", "format-resp-error"),
        })
        {
            var golden = Payload(goldenId);
            Check(Subset(outcomes[requestId].Json, golden),
                  goldenId + " response JSON contains every accepted NET056 golden field and value");
            Check(SameKeys(outcomes[requestId].Json, golden),
                  goldenId + " response key set equals the accepted golden key set");
        }

        // ---- Devanagari numeral fidelity and exact land-unit arithmetic over HTTP. ----
        Check(outcomes["format-req-guntha-acre"].Json["display"]?.GetValue<string>() == "१ एकर",
              "forty Guntha renders as exactly '१ एकर' in Marathi Devanagari numerals over HTTP");
        Check(outcomes["format-req-devanagari-normalize"].Json["normalizedValue"]?.GetValue<decimal>() == 1250m
              && outcomes["format-req-devanagari-normalize"].Json["display"]?.GetValue<string>() == "१२५० चौरस फूट",
              "Devanagari '१२५०' input normalizes to 1250 and renders back in Marathi numerals over HTTP");
        Check(outcomes["format-req-guntha-sqft"].Json["result"]?.GetValue<decimal>() == 2178m
              && outcomes["format-req-guntha-sqft"].Json["resultRepresentation"]?.GetValue<decimal>() == 2178m,
              "two Guntha convert to exactly 2178 SqFt with an integer representation over HTTP");
        foreach (var (from, to, value, expected) in new[]
        {
            ("Acre", "Guntha", 1m, 40m), ("Acre", "SqFt", 1m, 43560m), ("Guntha", "SqFt", 0m, 0m),
        })
        {
            var response = await PostFormatAsync(
                "{\"locale\":\"en\",\"value\":" + value.ToString(System.Globalization.CultureInfo.InvariantCulture)
                + ",\"fromUnit\":\"" + from + "\",\"toUnit\":\"" + to + "\"}");
            Check(response.Status == HttpStatusCode.OK
                  && response.Json?["result"]?.GetValue<decimal>() == expected,
                  value + " " + from + " -> " + to + " is exactly " + expected + " over HTTP");
        }
        {
            var hectareResponse = await PostFormatAsync(
                "{\"locale\":\"en\",\"value\":1,\"fromUnit\":\"Guntha\",\"toUnit\":\"Hectare\"}");
            var representation = hectareResponse.Json?["resultRepresentation"]?.AsObject();
            var (gunthaNum, gunthaDen) = MaharashtraLandUnits.SqFtPerUnit(LandUnit.Guntha);
            var expectedNum = gunthaNum * hectareDen;
            var expectedDen = gunthaDen * hectareNum;
            var gcd = BigInteger.GreatestCommonDivisor(expectedNum, expectedDen);
            expectedNum /= gcd;
            expectedDen /= gcd;
            // System.Text.Json emits BigInteger as a JSON string, so accept the
            // canonical string form (and a numeric form) without coercion.
            bool RationalEquals(JsonNode? node, BigInteger expected)
            {
                if (node is not JsonValue value) return false;
                if (value.TryGetValue<string>(out var text))
                    return BigInteger.TryParse(text, System.Globalization.NumberStyles.Integer,
                               System.Globalization.CultureInfo.InvariantCulture, out var parsed)
                           && parsed == expected;
                if (value.TryGetValue<long>(out var number)) return new BigInteger(number) == expected;
                return false;
            }
            Check(hectareResponse.Status == HttpStatusCode.OK
                  && representation is not null && representation.Count == 3
                  && RationalEquals(representation["numerator"], expectedNum)
                  && RationalEquals(representation["denominator"], expectedDen)
                  && representation["decimalAt6Scale"] is JsonValue scaled
                  && scaled.TryGetValue<decimal>(out var decimalValue)
                  && decimalValue == hectareResponse.Json!["result"]!.GetValue<decimal>(),
                  "one Guntha -> Hectare uses the exact reduced rational with a consistent decimal-at-6 view");
        }

        // ---- Forged headers cannot widen data or grant a principal. ----
        void Forge(HttpRequestMessage request)
        {
            request.Headers.Add("x-client-platform", "android");
            request.Headers.Add("x-app-slug", "debt-free");
            request.Headers.Add("x-permissions", "property:listing:publish");
            request.Headers.Add("x-device-id", "forged-device");
            request.Headers.Add("x-user-id", "admin");
            request.Headers.Add("x-principal", "admin");
            request.Headers.Add("x-role", "property:admin");
            request.Headers.Add("x-entitlement", "granted");
            request.Headers.TryAddWithoutValidation("Authorization", "Bearer forged");
        }
        var forgedCatalog = await GetCatalogAsync(LocaleAndUnitsLimits.LocaleEn, Forge);
        Check(forgedCatalog.Status == HttpStatusCode.OK
              && JsonNode.DeepEquals(JsonNode.Parse(forgedCatalog.Body), JsonNode.Parse(outcomes["catalog-req-en"].Body)),
              "forged principal/app/entitlement headers do not alter a valid catalog");
        var forgedFormat = await PostFormatAsync(Payload("format-req-guntha-sqft").ToJsonString(), Forge);
        Check(forgedFormat.Status == HttpStatusCode.OK
              && JsonNode.DeepEquals(JsonNode.Parse(forgedFormat.Body), JsonNode.Parse(outcomes["format-req-guntha-sqft"].Body)),
              "forged headers do not alter a valid unit conversion");
        if (hasPrincipalAsync is not null)
            Check(!await hasPrincipalAsync(),
                  "default access adapter still denies a principal after forged locale headers");
        const string privateProbe =
            "{\"locale\":\"en\",\"value\":1,\"fromUnit\":\"Guntha\",\"toUnit\":\"SqFt\",\"aadhaarNumber\":\"forged-id\"}";
        var forgedPrivate = await PostFormatAsync(privateProbe, Forge);
        Check(forgedPrivate.Status == HttpStatusCode.BadRequest
              && !forgedPrivate.Body.Contains("aadhaarNumber", StringComparison.Ordinal)
              && !forgedPrivate.Body.Contains("forged-id", StringComparison.Ordinal)
              && ForbiddenKeys(forgedPrivate.Json).Length == 0,
              "forged headers cannot bypass private-field rejection and never echo the private value");
        using (var research = await client.GetAsync("/property/research", cancellationToken))
            Check(research.StatusCode == HttpStatusCode.NotFound,
                  "no raw research route is exposed under forged or default headers");

        // ---- Extra private field absence: recursive response key walk. ----
        foreach (var (id, result) in outcomes)
            Check(ForbiddenKeys(result.Json).Length == 0, id + " carries no forbidden private field at any depth");
        Check(ForbiddenKeys(forgedCatalog.Json!).Length == 0
              && ForbiddenKeys(forgedFormat.Json!).Length == 0,
              "forged-header responses carry no forbidden private field");
        var planted = (JsonObject)outcomes["catalog-req-en"].Json.DeepClone();
        ((JsonObject)planted["provenance"]!)["aadhaarNumber"] = "forged-identity";
        Check(ForbiddenKeys(planted).Contains("aadhaarNumber", StringComparer.Ordinal),
              "non-vacuity: a private key nested in provenance is detected by the recursive walk");

        // ---- Previously accepted routes remain unchanged and immutable. ----
        foreach (var path in new[] { "/property/foundation", "/property/preview/search",
                                     "/property/preview/localities", "/property/preview/listings/listing-1" })
        {
            using var response = await client.GetAsync(path, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            JsonObject? parsed = null;
            try { parsed = JsonNode.Parse(body)?.AsObject(); }
            catch (JsonException) { /* asserted by the caller */ }
            Check(parsed is not null && parsed.Count > 0,
                  "previously accepted route unchanged and JSON: " + path);
        }
        foreach (var neighbour in new[] { "/property/preview/inquiries/validate",
                                          "/property/preview/seller-draft/validate" })
        {
            using var content = new StringContent("{}", Encoding.UTF8, "application/json");
            using var neighbourResponse = await client.PostAsync(neighbour, content, cancellationToken);
            Check(neighbourResponse.StatusCode == HttpStatusCode.BadRequest,
                  "previously accepted POST route unchanged: " + neighbour);
        }
        using (var getOnPost = await client.GetAsync(FormatRoute, cancellationToken))
            Check(getOnPost.StatusCode != HttpStatusCode.OK,
                  "GET is not a successful format on the accepted POST route");
        using (var postOnGet = new HttpRequestMessage(HttpMethod.Post, CatalogRoute)
               {
                   Content = new StringContent("{}", Encoding.UTF8, "application/json"),
               })
        using (var postResponse = await client.SendAsync(postOnGet, cancellationToken))
            Check(postResponse.StatusCode != HttpStatusCode.OK,
                  "POST is not a successful catalog read on the accepted GET route");
        var repeat = await PostFormatAsync(Payload("format-req-guntha-sqft").ToJsonString());
        Check(repeat.Status == HttpStatusCode.OK
              && JsonNode.DeepEquals(JsonNode.Parse(repeat.Body), JsonNode.Parse(outcomes["format-req-guntha-sqft"].Body)),
              "an identical repeat request yields an identical stateless conversion");

        // ---- Non-vacuity: the schema predicates can actually fail. ----
        var tampered = (JsonObject)outcomes["catalog-req-en"].Json.DeepClone();
        tampered["reviewStatus"] = "TAMPERED";
        Check(!Subset(tampered, Payload("catalog-resp-en")),
              "non-vacuity: schema comparison detects a tampered review status");
        var extra = (JsonObject)outcomes["format-req-guntha-sqft"].Json.DeepClone();
        extra["surprisePrivateField"] = true;
        Check(!SameKeys(extra, outcomes["format-req-guntha-sqft"].Json),
              "non-vacuity: key comparison detects an added field");
        var tamperedDisplay = (JsonObject)outcomes["format-req-guntha-acre"].Json.DeepClone();
        tamperedDisplay["display"] = "१ एकर TAMPERED";
        Check(tamperedDisplay["display"]!.GetValue<string>() != "१ एकर",
              "non-vacuity: Devanagari fidelity assertion detects a tampered display");

        return checks;
    }

    private static void AssertNoLeak(string body, string label, Action<bool, string> check)
    {
        foreach (var marker in new[]
                 { "Exception", "StackTrace", "services/property-api", "Microsoft.AspNetCore", "ConnectionString" })
            check(!body.Contains(marker, StringComparison.OrdinalIgnoreCase), label + " hides " + marker);
    }

    private static string ResolveRepoRoot(string markerRelativePath)
    {
        string? repoRoot = Environment.GetEnvironmentVariable("PROPERTY_REPO_ROOT");
        if (!string.IsNullOrWhiteSpace(repoRoot)) return repoRoot!;
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(
                   dir.FullName, markerRelativePath.Replace('/', Path.DirectorySeparatorChar))))
            dir = dir.Parent;
        return dir?.FullName
               ?? throw new InvalidOperationException("NET056 locale contract not found; set PROPERTY_REPO_ROOT");
    }
}
