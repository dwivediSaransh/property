using System.Globalization;
using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

// MHP-NET-030: web/mobile preview compatibility checks. Every assertion is driven
// by the accepted NET026 contract and exercised against the real numeric-loopback
// search/detail endpoints. The response validator walks JSON keys and string
// values (the same semantics as the NET026 parity harness); it is not a relabel
// of the NET028/029 suites and no client or shared package is modified.
public static class DiscoveryPreviewCompatibilityChecks
{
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

        // Locate the accepted contract independently of the caller's working directory.
        string? repoRoot = Environment.GetEnvironmentVariable("PROPERTY_REPO_ROOT");
        if (string.IsNullOrWhiteSpace(repoRoot))
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "contracts", "api-preview", "DISCOVERY_PREVIEW_CONTRACT.json")))
                dir = dir.Parent;
            repoRoot = dir?.FullName;
        }
        if (string.IsNullOrWhiteSpace(repoRoot))
            throw new InvalidOperationException("NET026 contract not found; set PROPERTY_REPO_ROOT");
        var contractPath = Path.Combine(repoRoot, "contracts", "api-preview",
            "DISCOVERY_PREVIEW_CONTRACT.json");
        var contract = JsonNode.Parse(await File.ReadAllTextAsync(contractPath, cancellationToken))!.AsObject();

        var examples = contract["examples"]!.AsArray().Select(node => node!.AsObject())
            .ToDictionary(entry => entry["id"]!.GetValue<string>());
        var constraints = contract["constraints"]!.AsObject();
        var redaction = contract["redaction"]!.AsObject();
        var forbidden = redaction["forbiddenFields"]!.AsArray()
            .Select(node => node!.GetValue<string>()).ToArray();
        // Contract forbidden fields plus the web-only reserved sections the detail
        // projection must never leak (already established by the NET029 suite).
        var privateLike = forbidden.Concat(new[] { "courtCheck", "rorExtract" }).ToArray();
        var marker = redaction["marker"]!.GetValue<string>();
        var errorCodes = constraints["errorCodes"]!.AsArray()
            .Select(node => node!.GetValue<string>()).ToArray();
        var asrUnits = contract["units"]!["asrUnits"]!.AsArray()
            .Select(node => node!.GetValue<string>()).ToArray();
        var coverageStates = constraints["coverage"]!["states"]!.AsArray()
            .Select(node => node!.GetValue<string>()).ToArray();
        var provenanceKind = contract["provenance"]!["kind"]!.GetValue<string>();
        var maxMoney = constraints["money"]!["maxAbsolute"]!.GetValue<long>();

        var emailRe = new Regex(@"[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);
        var mobileRe = new Regex(@"\b(?:\+?91[-\s]?)?[6-9]\d{9}\b",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);
        var govIdRe = new Regex(@"\b\d{4}[-\s]?\d{4}[-\s]?\d{4}\b",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        string[] ForbiddenKeys(JsonNode? node)
        {
            var found = new SortedSet<string>(StringComparer.Ordinal);
            void Walk(JsonNode? current)
            {
                if (current is JsonObject obj)
                {
                    foreach (var pair in obj)
                    {
                        if (privateLike.Contains(pair.Key, StringComparer.Ordinal)) found.Add(pair.Key);
                        Walk(pair.Value);
                    }
                }
                else if (current is JsonArray arr)
                {
                    foreach (var value in arr) Walk(value);
                }
            }
            Walk(node);
            return found.ToArray();
        }

        IEnumerable<string> Strings(JsonNode? node)
        {
            if (node is JsonObject obj)
            {
                foreach (var pair in obj)
                    foreach (var text in Strings(pair.Value)) yield return text;
            }
            else if (node is JsonArray arr)
            {
                foreach (var value in arr)
                    foreach (var text in Strings(value)) yield return text;
            }
            else if (node is JsonValue scalar && scalar.GetValueKind() == JsonValueKind.String
                     && scalar.TryGetValue<string>(out var text) && text is not null)
            {
                yield return text;
            }
        }

        string? ValidateRecord(JsonNode record)
        {
            if (record is not JsonObject) return "INVALID_RECORD";
            var provenance = record["provenance"] as JsonObject;
            if (provenance is null) return "MISSING_PROVENANCE";
            if (provenance["kind"]?.GetValue<string>() != provenanceKind
                || provenance["notLive"]?.GetValue<bool>() != true
                || provenance["noSourceRightsClaim"]?.GetValue<bool>() != true
                || string.IsNullOrEmpty(provenance["sourceFixtureId"]?.GetValue<string>()))
                return "BAD_PROVENANCE";

            foreach (var field in new[] { "askingPrice", "registrationConsideration" })
            {
                if (!record.AsObject().ContainsKey(field) || record[field] is null) continue;
                if (record[field] is not JsonValue value || !value.TryGetValue<long>(out var amount)
                    || amount < 0 || amount > maxMoney) return "BAD_MONEY";
            }

            var asr = record["asrGuidance"] as JsonObject;
            if (asr is not null)
            {
                var state = asr["state"]?.GetValue<string>();
                if (state == "AVAILABLE")
                {
                    if (!asrUnits.Contains(asr["unit"]?.GetValue<string>() ?? string.Empty, StringComparer.Ordinal)
                        || asr["amountInr"] is not JsonValue asrValue
                        || !asrValue.TryGetValue<long>(out var asrAmount) || asrAmount <= 0)
                        return "BAD_ASR";
                }
                else if (state is "UNAVAILABLE" or "SUPPRESSED")
                {
                    if (asr["amountInr"] is not null || asr["unit"] is not null) return "BAD_ASR";
                }
                else return "BAD_ASR";
            }

            var coverage = record["coverage"]?.GetValue<string>();
            if (coverage is not null && !coverageStates.Contains(coverage, StringComparer.Ordinal))
                return "BAD_COVERAGE";
            var registry = record["registryTransactions"] as JsonObject;
            if (registry is not null && registry["state"]?.GetValue<string>() == "UNAVAILABLE"
                && registry.ContainsKey("recordedTransactions") && registry["recordedTransactions"] is not null)
                return "UNAVAILABLE_NOT_ZERO";
            return null;
        }

        // Contract-driven structural validator: the same outcomes as the NET026
        // parity harness, applied to real HTTP response bodies and to forged
        // variants. No source-string grep is used as the primary evidence.
        string? ValidateResponse(JsonNode body, string op)
        {
            if (ForbiddenKeys(body).Length > 0) return "PRIVATE_FIELDS_PRESENT";
            foreach (var text in Strings(body))
            {
                var cleaned = text.Replace(marker, string.Empty, StringComparison.Ordinal);
                if (emailRe.IsMatch(cleaned) || mobileRe.IsMatch(cleaned) || govIdRe.IsMatch(cleaned))
                    return "PII_PRESENT";
            }
            if (body is JsonObject obj && obj.ContainsKey("error"))
            {
                if (body["error"] is not JsonObject error) return "BAD_ERROR";
                var code = error["code"]?.GetValue<string>();
                if (code is null || !errorCodes.Contains(code, StringComparer.Ordinal)) return "BAD_ERROR_CODE";
                if (error["clientSafe"]?.GetValue<bool>() != true) return "UNSAFE_ERROR";
                return null;
            }
            if (op == "search")
            {
                if (body["items"] is not JsonArray items) return "INVALID_ITEMS";
                var page = body["pagination"]?["page"]?.GetValue<int>() ?? 1;
                var pageSize = body["pagination"]?["pageSize"]?.GetValue<int>() ?? 12;
                if (page < 1) return "INVALID_PAGE";
                if (pageSize < 1 || pageSize > constraints["pagination"]!["pageSizeMax"]!.GetValue<int>())
                    return "INVALID_PAGE_SIZE";
                if (items.Count > pageSize) return "PAGE_OVERFLOW";
                foreach (var item in items)
                {
                    var outcome = ValidateRecord(item!);
                    if (outcome is not null) return outcome;
                }
                var market = body["marketComparison"] as JsonObject;
                var state = market?["state"]?.GetValue<string>();
                if (state is "UNAVAILABLE" or "SUPPRESSED" && market!["value"] is not null)
                    return "UNAVAILABLE_VALUE_NOT_NULL";
                return null;
            }
            return ValidateRecord(body);
        }

        async Task<(HttpStatusCode Status, JsonNode Body, string Text)> GetAsync(
            string path, Action<HttpRequestMessage>? decorate = null)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, path);
            decorate?.Invoke(request);
            using var response = await client.SendAsync(request, cancellationToken);
            var text = await response.Content.ReadAsStringAsync(cancellationToken);
            var body = JsonNode.Parse(text) ?? throw new InvalidOperationException("response was not JSON: " + path);
            return (response.StatusCode, body, text);
        }

        // Reuse the shared parity reader (NET020) as the web/mobile metadata anchor:
        // the live foundation body must still equal the committed shared export.
        var shared = JsonNode.Parse(await ParityArtifactChecks.ReadSharedParityAsync(repoRoot!))!;
        foreach (var platform in new[] { "web", "mobile_app" })
        {
            var foundation = await GetAsync("/property/foundation", request =>
            {
                request.Headers.Add("x-client-platform", platform);
                request.Headers.Add("x-app-slug", "property");
                request.Headers.Add("x-permissions", "property:research:read");
            });
            Check(foundation.Status == HttpStatusCode.OK && JsonNode.DeepEquals(foundation.Body, shared),
                platform + " live metadata matches the shared parity export");
        }

        // --- Accepted-example compatibility over the real search endpoint. ---
        var defaultSearch = await GetAsync("/property/preview/search");
        Check(defaultSearch.Status == HttpStatusCode.OK, "default search succeeds over the loopback host");
        Check(ValidateResponse(defaultSearch.Body, "search") is null,
            "real search response passes contract-driven structural validation");
        var acceptedSearchItem = examples["search-resp-available"]!["payload"]!["items"]![0]!;
        var realListing = defaultSearch.Body["items"]!.AsArray()
            .Select(node => node!).FirstOrDefault(node => node["id"]?.GetValue<string>() == "listing-1")
            ?? throw new InvalidOperationException("listing-1 missing from the real search page");
        Check(JsonNode.DeepEquals(realListing, acceptedSearchItem),
            "real search listing-1 matches the accepted search-resp-available example field for field");
        var searchFields = realListing.AsObject().Select(pair => pair.Key)
            .OrderBy(key => key, StringComparer.Ordinal).ToArray();
        var acceptedSearchFields = acceptedSearchItem.AsObject().Select(pair => pair.Key)
            .OrderBy(key => key, StringComparer.Ordinal).ToArray();
        Check(searchFields.SequenceEqual(acceptedSearchFields),
            "search wire field set is exactly the accepted web/mobile superset (no extra, no missing)");

        var asking = realListing["askingPrice"]!.GetValue<long>();
        var recorded = realListing["registrationConsideration"]!.GetValue<long>();
        Check(asking > 0 && recorded > 0 && asking != recorded,
            "asking price and recorded consideration are independent non-zero rupee values");
        var asr = realListing["asrGuidance"]!.AsObject();
        Check(asrUnits.Contains(asr["unit"]!.GetValue<string>(), StringComparer.Ordinal)
              && asr["amountInr"]!.GetValue<long>() > 0
              && DateTimeOffset.TryParseExact(asr["effectiveDate"]!.GetValue<string>(),
                  "yyyy-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture, DateTimeStyles.None, out _),
            "ASR wire object carries amount, legal unit and ISO-8601 date for web scalar and mobile union views");

        var acceptedUnavailable = examples["search-resp-unavailable-not-zero"]!["payload"]!["items"]![0]!;
        var realOffice = defaultSearch.Body["items"]!.AsArray().Select(node => node!)
            .FirstOrDefault(node => node["id"]?.GetValue<string>() == "fixture-pune-office-02")
            ?? throw new InvalidOperationException("office fixture missing from the real search page");
        Check(JsonNode.DeepEquals(realOffice, acceptedUnavailable),
            "real office item matches the accepted search-resp-unavailable-not-zero example");
        foreach (var moneyField in new[] { "askingPrice", "registrationConsideration", "asrGuidance" })
            Check(realOffice.AsObject().ContainsKey(moneyField) && realOffice[moneyField] is null,
                "unavailable " + moneyField + " is explicit JSON null, not absent and not zero");
        var market = defaultSearch.Body["marketComparison"]!;
        Check(market["state"]?.GetValue<string>() == "UNAVAILABLE" && market["value"] is null,
            "live-source market comparison is explicitly unavailable with a null value, never zero");

        // --- Accepted-example compatibility over the real detail endpoint. ---
        var acceptedDetail = examples["detail-resp-available"]!["payload"]!;
        var detail = await GetAsync("/property/preview/listings/listing-1");
        Check(detail.Status == HttpStatusCode.OK, "known detail succeeds over the loopback host");
        Check(JsonNode.DeepEquals(detail.Body, acceptedDetail),
            "real detail matches the accepted detail-resp-available example field for field");
        Check(ValidateResponse(detail.Body, "details") is null,
            "real detail response passes contract-driven structural validation");
        var detailFields = detail.Body.AsObject().Select(pair => pair.Key)
            .OrderBy(key => key, StringComparer.Ordinal).ToArray();
        var acceptedDetailFields = acceptedDetail.AsObject().Select(pair => pair.Key)
            .OrderBy(key => key, StringComparer.Ordinal).ToArray();
        Check(detailFields.SequenceEqual(acceptedDetailFields),
            "detail wire field set is exactly the accepted projection (no extra private field)");

        // --- Synthetic provenance on every record, both routes. ---
        foreach (var item in defaultSearch.Body["items"]!.AsArray())
        {
            var id = item!["id"]!.GetValue<string>();
            var provenance = item["provenance"]!.AsObject();
            Check(provenance["kind"]?.GetValue<string>() == provenanceKind
                  && provenance["notLive"]?.GetValue<bool>() == true
                  && provenance["noSourceRightsClaim"]?.GetValue<bool>() == true
                  && provenance["sourceFixtureId"]?.GetValue<string>() == id,
                  "search record " + id + " carries synthetic provenance bound to its own fixture id");
        }
        foreach (var id in new[]
                 {
                     "listing-1", "fixture-pune-flat-01", "fixture-pune-office-02", "fixture-pune-plot-03"
                 })
        {
            var projected = await GetAsync("/property/preview/listings/" + id);
            var scope = projected.Body["staffResearchScope"]?.GetValue<string>() ?? string.Empty;
            var evidenceAvailable = projected.Body["state"]?.GetValue<string>() == "available";
            var scopeIsRedactedOrExplicitlyUnavailable = evidenceAvailable
                ? scope.Contains(marker, StringComparison.Ordinal)
                : scope.Contains("unavailable", StringComparison.OrdinalIgnoreCase);
            Check(projected.Status == HttpStatusCode.OK
                  && projected.Body["provenance"]?["sourceFixtureId"]?.GetValue<string>() == id
                  && ValidateResponse(projected.Body, "details") is null
                  && scopeIsRedactedOrExplicitlyUnavailable,
                  "detail " + id + " carries synthetic provenance, a safe research scope and a clean wire shape");
        }

        // --- Real negative response/serialization checks. ---
        var forgedExample = examples["detail-resp-forged-privates"]!;
        Check(ValidateResponse(forgedExample["payload"]!, "details") == "PRIVATE_FIELDS_PRESENT"
              && forgedExample["expect"]!["errorCode"]!.GetValue<string>() == "PRIVATE_FIELDS_PRESENT",
              "accepted forged-private example is rejected as PRIVATE_FIELDS_PRESENT by the structural validator");
        foreach (var field in privateLike)
        {
            var forged = (JsonObject)detail.Body.DeepClone();
            forged[field] = field.Contains("Phone", StringComparison.OrdinalIgnoreCase)
                || field.Contains("Mobile", StringComparison.OrdinalIgnoreCase)
                ? "9876543210"
                : "forged-" + field;
            Check(ValidateResponse(forged, "details") == "PRIVATE_FIELDS_PRESENT"
                  && ForbiddenKeys(forged).Contains(field, StringComparer.Ordinal),
                  "extra private field '" + field + "' is rejected by recursive serialization validation");
        }
        var nested = (JsonObject)detail.Body.DeepClone();
        ((JsonObject)nested["provenance"]!)["ownerPhone"] = "9876543210";
        Check(ValidateResponse(nested, "details") == "PRIVATE_FIELDS_PRESENT",
            "private field nested inside provenance is still caught by the key walk");
        var searchForged = (JsonObject)defaultSearch.Body.DeepClone();
        ((JsonObject)searchForged["items"]![0]!)["ownerEmail"] = "owner@example.invalid";
        Check(ValidateResponse(searchForged, "search") == "PRIVATE_FIELDS_PRESENT",
            "private field inside a search item is still caught by the key walk");

        // --- Forged principal/app headers cannot widen data or authorize research. ---
        void Forge(HttpRequestMessage request)
        {
            request.Headers.Add("x-client-platform", "ios");
            request.Headers.Add("x-app-slug", "debt-free");
            request.Headers.Add("x-permissions", "property:research:read");
            request.Headers.Add("x-device-id", "forged-device");
            request.Headers.Add("x-device-name", "forged-device");
            request.Headers.Add("x-app-version", "9.9.9");
            request.Headers.Add("x-user-id", "admin");
            request.Headers.Add("x-principal", "admin");
            request.Headers.Add("x-role", "property:admin");
        }
        foreach (var (path, baseline, op) in new[]
                 {
                     ("/property/preview/search", defaultSearch.Body, "search"),
                     ("/property/preview/listings/listing-1", detail.Body, "details")
                 })
        {
            var forgedResponse = await GetAsync(path, Forge);
            Check(forgedResponse.Status == HttpStatusCode.OK
                  && JsonNode.DeepEquals(forgedResponse.Body, baseline)
                  && ValidateResponse(forgedResponse.Body, op) is null,
                  "forged principal/app headers do not widen or alter " + path);
            if (hasPrincipalAsync is not null)
                Check(!await hasPrincipalAsync(),
                    "default access adapter still denies a principal after forged headers on " + path);
        }
        var forgedInvalid = await GetAsync("/property/preview/search?page=0", Forge);
        Check(forgedInvalid.Status == HttpStatusCode.BadRequest
              && forgedInvalid.Body["error"]?["code"]?.GetValue<string>() == "INVALID_PAGE",
            "forged admin headers do not bypass bounded query validation");

        // Default-denied research: no raw route, no private projection, no principal.
        using (var research = await client.SendAsync(
                   new HttpRequestMessage(HttpMethod.Get, "/property/research"), cancellationToken))
        {
            var researchText = await research.Content.ReadAsStringAsync(cancellationToken);
            Check(research.StatusCode == HttpStatusCode.NotFound
                  && !researchText.Contains("askingPrice", StringComparison.OrdinalIgnoreCase),
                "no raw research route is exposed without a trusted principal");
            foreach (var field in privateLike)
                Check(!researchText.Contains(field, StringComparison.OrdinalIgnoreCase),
                    "research route response carries no private field: " + field);
        }
        if (hasPrincipalAsync is not null)
            Check(!await hasPrincipalAsync(), "default research authorization is denied on the live host");

        var repeated = await GetAsync("/property/preview/search");
        Check(JsonNode.DeepEquals(repeated.Body, defaultSearch.Body),
            "synthetic fixtures remain immutable after compatibility and forged-header traffic");

        return checks;
    }
}
