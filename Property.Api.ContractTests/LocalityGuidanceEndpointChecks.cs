using System.Net;
using System.Text.Json.Nodes;
using Microsoft.Extensions.DependencyInjection;
using Property.Api.Application;
using Property.Api.Domain;
using Property.Api.Infrastructure;

// MHP-NET-033: focused checks for the two new locality endpoints against the
// SAME numeric loopback host used by the accepted contract suite. Expectations
// are read from the accepted NET-031 contract; no live source, provider,
// identity, persistence or client is involved.
public static class LocalityGuidanceEndpointChecks
{
    public static async Task<int> RunAsync(
        HttpClient client, IServiceProvider services, CancellationToken cancellationToken = default)
    {
        int checks = 0;
        void Check(bool condition, string label)
        {
            if (!condition) throw new InvalidOperationException(label);
            checks++;
            Console.WriteLine($"PASS {label}");
        }

        var contract = await LoadContractAsync(cancellationToken);
        Check(contract["story"]?.GetValue<string>() == "MHP-NET-031",
              "accepted NET031 locality contract loaded for HTTP checks");

        var identifier = contract["constraints"]!["identifier"]!;
        var cohort = contract["constraints"]!["cohortPrivacy"]!;
        var localeRules = contract["constraints"]!["locale"]!;
        var units = contract["units"]!;
        var unknownCode = identifier["unknownLocalityIdOutcome"]!.GetValue<string>();
        var hostileCode = identifier["hostileLocalityIdOutcome"]!.GetValue<string>();
        var minSampleN = cohort["minSampleN"]!.GetValue<int>();
        var suppressedState = cohort["suppressedState"]!.GetValue<string>();
        var unavailableState = cohort["unavailableState"]!.GetValue<string>();
        var currency = units["currency"]!.GetValue<string>();
        var medianUnit = units["medianUnit"]!.GetValue<string>();
        var sampleNUnit = units["sampleNUnit"]!.GetValue<string>();
        var defaultLocale = localeRules["default"]!.GetValue<string>();
        var marathiStatus = localeRules["marathiCatalogStatus"]!.GetValue<string>();

        var listPayload = Example(contract, "localities-resp")["payload"]!.AsObject();
        var detailPayload = Example(contract, "locality-detail-resp-suppressed")["payload"]!.AsObject();
        var unknownReq = Example(contract, "locality-detail-req-unknown");
        var hostileReq = Example(contract, "locality-detail-req-hostile");
        var expectedIds = listPayload["items"]!.AsArray()
            .Select(item => item!["id"]!.GetValue<string>()).ToArray();
        var expectedPuneSampleN = listPayload["items"]!.AsArray()
            .First(item => item!["id"]!.GetValue<string>() == "pune")!["marketGuidance"]!["sampleN"]!.GetValue<int>();
        var unknownId = unknownReq["payload"]!["id"]!.GetValue<string>();
        var hostileId = hostileReq["payload"]!["id"]!.GetValue<string>();
        Check(unknownReq["expect"]!["errorCode"]!.GetValue<string>() == unknownCode
              && hostileReq["expect"]!["errorCode"]!.GetValue<string>() == hostileCode,
              "contract request examples agree with identifier error outcomes");

        // ---- Actual host DI wiring: app-owned port and service, no source adapter. ----
        using (var scope = services.CreateScope())
        {
            var reader = scope.ServiceProvider.GetRequiredService<ILocalityGuidanceRead>();
            Check(reader is SyntheticLocalityGuidanceRead,
                  "host DI resolves the app-owned immutable synthetic locality reader");
            var service = scope.ServiceProvider.GetRequiredService<LocalityGuidanceService>();
            Check(service is not null, "host DI resolves the scoped locality guidance service");
        }

        // ---- GET /property/preview/localities (default locale). ----
        JsonObject list;
        using (var response = await client.GetAsync("/property/preview/localities", cancellationToken))
        {
            Check(response.StatusCode == HttpStatusCode.OK,
                  "GET /property/preview/localities succeeds over numeric loopback");
            list = JsonNode.Parse(await response.Content.ReadAsStringAsync(cancellationToken))!.AsObject();
        }
        Check(list["provenance"]?["kind"]?.GetValue<string>() == "SYNTHETIC_LOCAL_PREVIEW",
              "list provenance kind is explicitly synthetic");
        Check(list["provenance"]?["notLive"]?.GetValue<bool>() == true
              && list["provenance"]?["noSourceRightsClaim"]?.GetValue<bool>() == true
              && list["provenance"]?["noPersistence"]?.GetValue<bool>() == true
              && list["provenance"]?["noContactCollection"]?.GetValue<bool>() == true,
              "list provenance denies live source, rights, persistence and contact collection");
        var listFixtureIds = list["provenance"]?["sourceFixtureIds"]?.AsArray()
            .Select(id => id!.GetValue<string>()).ToArray();
        Check(listFixtureIds is not null && listFixtureIds.SequenceEqual(expectedIds),
              "list provenance fixture ids match the accepted contract example");
        Check(list["currency"]?.GetValue<string>() == currency, "list currency is the contract INR value");
        Check(list["units"]?["money"]?.GetValue<string>() == LocalityGuidanceService.MoneyUnit,
              "list money unit is explicit INTEGER_RUPEES");
        Check(list["units"]?["sampleN"]?.GetValue<string>() == sampleNUnit,
              "list sampleN unit is the contract count unit");
        Check(list["localeResolution"]?["resolved"]?.GetValue<string>() == defaultLocale
              && list["localeResolution"]?["didFallback"]?.GetValue<bool>() == false,
              "missing lang resolves to the en default without fallback");
        Check(list["localeResolution"]?["catalogReviewStatus"]?.GetValue<string>() != marathiStatus,
              "en locale keeps the canonical catalog review status");
        Check(list["vocabulary"]?.GetValue<string>() == "web", "list vocabulary is the accepted web value");

        var items = list["items"]!.AsArray();
        Check(items.Count == expectedIds.Length, "list exposes exactly the accepted locality ids");
        Check(items.Select(item => item!["id"]!.GetValue<string>()).SequenceEqual(expectedIds),
              "list ids and order match the accepted contract example");
        JsonObject? pune = null, pcmc = null;
        foreach (var node in items)
        {
            var item = node!.AsObject();
            var id = item["id"]!.GetValue<string>();
            Check(item["coverage"]?.GetValue<string>() == "unavailable",
                  id + " coverage is unavailable, never coerced to available");
            var guidance = item["marketGuidance"]!.AsObject();
            Check(guidance["unit"]?.GetValue<string>() == medianUnit,
                  id + " guidance declares the contract median unit");
            Check(IsExplicitNull(guidance, "medianInr"), id + " emits an explicit null median");
            Check(guidance["reason"]?.GetValue<string>() is { Length: > 0 },
                  id + " guidance carries a bounded client-safe reason");
            if (id == "pune") pune = guidance;
            if (id == "pcmc") pcmc = guidance;
        }
        Check(pune is not null && pune["state"]?.GetValue<string>() == suppressedState
              && pune["sampleN"]?.GetValue<int>() == expectedPuneSampleN
              && expectedPuneSampleN < minSampleN,
              "sampleN below threshold is SUPPRESSED from the contract example");
        Check(pcmc is not null && pcmc["state"]?.GetValue<string>() == unavailableState
              && IsExplicitNull(pcmc, "sampleN"),
              "absent cohort is UNAVAILABLE with an explicitly null sampleN, never zero");
        Check(!HasZeroNumber(list), "list body contains no numeric zero money or cohort value");

        // ---- lang=mr and hostile lang over the real endpoint. ----
        using (var mrResponse = await client.GetAsync("/property/preview/localities?lang=mr", cancellationToken))
        {
            Check(mrResponse.StatusCode == HttpStatusCode.OK, "mr list request succeeds");
            var mr = JsonNode.Parse(await mrResponse.Content.ReadAsStringAsync(cancellationToken))!.AsObject();
            Check(mr["localeResolution"]?["resolved"]?.GetValue<string>() == "mr"
                  && mr["localeResolution"]?["didFallback"]?.GetValue<bool>() == false,
                  "mr resolves without fallback");
            Check(mr["localeResolution"]?["catalogReviewStatus"]?.GetValue<string>() == marathiStatus,
                  "mr keeps the draft-pending catalog review status from the contract");
            var mrPune = mr["items"]!.AsArray().First(i => i!["id"]!.GetValue<string>() == "pune")!["marketGuidance"]!;
            Check(mrPune["sampleN"]?.GetValue<int>() == expectedPuneSampleN,
                  "locale selection never changes numeric cohort values");
        }
        const string hostileLang = "../../etc/passwd";
        using (var fallbackResponse = await client.GetAsync(
                   "/property/preview/localities?lang=" + Uri.EscapeDataString(hostileLang), cancellationToken))
        {
            Check(fallbackResponse.StatusCode == HttpStatusCode.OK, "hostile lang does not fail the list route");
            var fallbackBody = await fallbackResponse.Content.ReadAsStringAsync(cancellationToken);
            var fallback = JsonNode.Parse(fallbackBody)!.AsObject();
            Check(fallback["localeResolution"]?["resolved"]?.GetValue<string>() == defaultLocale
                  && fallback["localeResolution"]?["didFallback"]?.GetValue<bool>() == true,
                  "hostile lang falls back to en with an explicit fallback flag");
            Check(fallback["localeResolution"]?["fallbackReason"]?.GetValue<string>() is { Length: > 0 },
                  "hostile lang provides a bounded fallback reason");
            Check(!fallbackBody.Contains(hostileLang, StringComparison.Ordinal),
                  "hostile lang value is not echoed into the response");
        }

        // ---- GET /property/preview/localities/{id}: suppressed detail. ----
        JsonObject detail;
        using (var response = await client.GetAsync("/property/preview/localities/pune", cancellationToken))
        {
            Check(response.StatusCode == HttpStatusCode.OK, "known locality detail succeeds over loopback");
            detail = JsonNode.Parse(await response.Content.ReadAsStringAsync(cancellationToken))!.AsObject();
        }
        Check(detail["provenance"]?["kind"]?.GetValue<string>() == "SYNTHETIC_LOCAL_PREVIEW"
              && detail["provenance"]?["sourceFixtureIds"]?.AsArray().Single()!.GetValue<string>() == "pune",
              "detail provenance is synthetic and scoped to the requested fixture");
        Check(detail["currency"]?.GetValue<string>() == currency
              && detail["units"]?["sampleN"]?.GetValue<string>() == sampleNUnit,
              "detail carries explicit currency and units");
        var locality = detail["locality"]!.AsObject();
        Check(locality["id"]?.GetValue<string>() == "pune" && locality["label"]?.GetValue<string>() == "Pune",
              "detail locality identity matches the accepted example");
        Check(locality["coverage"]?.GetValue<string>() == "unavailable", "detail coverage is unavailable");
        var detailGuidance = locality["marketGuidance"]!.AsObject();
        Check(detailGuidance["state"]?.GetValue<string>() == suppressedState
              && detailGuidance["sampleN"]?.GetValue<int>() == expectedPuneSampleN
              && expectedPuneSampleN < minSampleN,
              "detail sampleN below threshold is SUPPRESSED");
        Check(IsExplicitNull(detailGuidance, "medianInr") && detailGuidance["unit"]?.GetValue<string>() == medianUnit,
              "detail median is explicitly null with the declared unit");
        var expectedLocality = detailPayload["locality"]!.AsObject();
        foreach (var stateField in new[]
                 { "askingPriceState", "registeredConsiderationState", "asrGuidanceState" })
        {
            Check(expectedLocality.ContainsKey(stateField),
                  "accepted example discloses " + stateField);
            Check(locality[stateField]?.GetValue<string>() == unavailableState,
                  "detail " + stateField + " is independently UNAVAILABLE");
        }
        Check(locality["evidenceLimitations"]?.AsArray().Count > 0,
              "detail states bounded evidence limitations");
        Check(!HasZeroNumber(detail), "detail body contains no numeric zero money or cohort value");
        Check(!detail.ContainsKey("error"), "successful detail carries no error envelope");

        // Absent cohort detail.
        using (var response = await client.GetAsync("/property/preview/localities/pcmc", cancellationToken))
        {
            Check(response.StatusCode == HttpStatusCode.OK, "absent-cohort locality detail succeeds");
            var absent = JsonNode.Parse(await response.Content.ReadAsStringAsync(cancellationToken))!.AsObject();
            var absentLocality = absent["locality"]!.AsObject();
            var absentGuidance = absentLocality["marketGuidance"]!.AsObject();
            Check(absentGuidance["state"]?.GetValue<string>() == unavailableState
                  && IsExplicitNull(absentGuidance, "sampleN")
                  && IsExplicitNull(absentGuidance, "medianInr"),
                  "absent cohort detail is UNAVAILABLE with null sampleN and median");
            Check(absentLocality["askingPriceState"]?.GetValue<string>() == unavailableState
                  && absentLocality["registeredConsiderationState"]?.GetValue<string>() == unavailableState
                  && absentLocality["asrGuidanceState"]?.GetValue<string>() == unavailableState,
                  "absent-cohort money disclosures stay independently UNAVAILABLE");
            Check(!HasZeroNumber(absent), "absent-cohort detail contains no numeric zero");
        }

        // ---- Safe unknown/hostile id outcomes. ----
        using (var response = await client.GetAsync(
                   "/property/preview/localities/" + unknownId, cancellationToken))
        {
            Check(response.StatusCode == HttpStatusCode.NotFound,
                  unknownId + " well-formed unknown id returns 404");
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            var error = JsonNode.Parse(body)!["error"]!.AsObject();
            Check(error["code"]?.GetValue<string>() == unknownCode, "404 uses the contract unknown-id code");
            Check(error["clientSafe"]?.GetValue<bool>() == true, "404 error is marked client-safe");
            Check(!body.Contains("\"locality\"", StringComparison.Ordinal)
                  && !body.Contains("Pune", StringComparison.Ordinal)
                  && !body.Contains("PCMC", StringComparison.Ordinal),
                  "404 carries no locality fixture data");
            AssertNoLeak(body, "404 unknown id", unknownId, Check);
        }
        // Single-segment hostile id proves the validator is actually wired.
        using (var response = await client.GetAsync(
                   "/property/preview/localities/%3Cscript%3E", cancellationToken))
        {
            Check(response.StatusCode == HttpStatusCode.BadRequest,
                  "hostile single-segment id returns 400");
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            Check(JsonNode.Parse(body)!["error"]!["code"]?.GetValue<string>() == hostileCode,
                  "400 uses the contract hostile-id code");
            AssertNoLeak(body, "400 hostile id", "<script>", Check);
        }
        // The accepted example path uses encoded separators: routing may reject it
        // before the endpoint, but must still be a safe 400/404 with no fixture fallback.
        using (var response = await client.GetAsync(
                   "/property/preview/localities/..%2Fetc%2Fpasswd", cancellationToken))
        {
            Check(response.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.NotFound,
                  "encoded hostile path is safely rejected (400/404)");
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            Check(!body.Contains("Pune", StringComparison.Ordinal)
                  && !body.Contains("PCMC", StringComparison.Ordinal),
                  "encoded hostile path never falls back to another fixture");
            AssertNoLeak(body, "encoded hostile path", hostileId, Check);
        }

        // ---- Previously accepted routes are unchanged. ----
        foreach (var path in new[]
                 { "/property/foundation", "/property/preview/search", "/property/preview/listings/listing-1" })
        {
            using var response = await client.GetAsync(path, cancellationToken);
            Check(response.StatusCode == HttpStatusCode.OK, "previously accepted route unchanged: " + path);
        }

        // ---- Service-level cohort boundaries through the real service/port. ----
        var u = unavailableState;
        var suppressed = await new LocalityGuidanceService(
            new StubLocalityRead(new LocalityGuidanceRow("pune", "Pune", 4, u, u, u)))
            .GetAsync("pune", null, cancellationToken);
        Check(suppressed.Error is null && suppressed.Response is not null,
              "stubbed suppressed service call succeeds");
        var suppressedMedian = suppressed.Response!.Locality.MarketGuidance;
        Check(suppressedMedian.State == suppressedState
              && suppressedMedian.SampleN == 4 && suppressedMedian.MedianInr is null,
              "service suppresses a below-threshold cohort with a null median");
        Check((suppressedMedian with { MedianInr = 1 }).MedianInr is not null,
              "non-vacuity: a leaked median is distinguishable from the emitted null");

        var atThreshold = await new LocalityGuidanceService(
            new StubLocalityRead(new LocalityGuidanceRow("pune", "Pune", minSampleN + 2, u, u, u)))
            .GetAsync("pune", null, cancellationToken);
        var thresholdGuidance = atThreshold.Response!.Locality.MarketGuidance;
        Check(thresholdGuidance.State == unavailableState
              && thresholdGuidance.SampleN == minSampleN + 2
              && thresholdGuidance.MedianInr is null,
              "threshold cohort without live source rights is UNAVAILABLE with a null median");

        var invalidSample = await new LocalityGuidanceService(
            new StubLocalityRead(new LocalityGuidanceRow("pcmc", "PCMC", -1, u, u, u)))
            .GetAsync("pcmc", null, cancellationToken);
        var invalidGuidance = invalidSample.Response!.Locality.MarketGuidance;
        Check(invalidGuidance.State == unavailableState
              && invalidGuidance.SampleN is null && invalidGuidance.MedianInr is null,
              "invalid sampleN is UNAVAILABLE with null sampleN, never zero");

        return checks;
    }

    private static async Task<JsonNode> LoadContractAsync(CancellationToken cancellationToken)
    {
        string? repoRoot = Environment.GetEnvironmentVariable("PROPERTY_REPO_ROOT");
        if (string.IsNullOrWhiteSpace(repoRoot))
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "contracts", "api-preview", "INTENT_AND_GUIDANCE_PREVIEW_CONTRACT.json")))
                dir = dir.Parent;
            repoRoot = dir?.FullName;
        }
        if (string.IsNullOrWhiteSpace(repoRoot))
            throw new InvalidOperationException("NET031 contract not found; set PROPERTY_REPO_ROOT");
        var path = Path.Combine(repoRoot, "contracts", "api-preview",
            "INTENT_AND_GUIDANCE_PREVIEW_CONTRACT.json");
        return JsonNode.Parse(await File.ReadAllTextAsync(path, cancellationToken))!;
    }

    private static JsonObject Example(JsonNode contract, string id) =>
        contract["examples"]!.AsArray().Select(entry => entry!.AsObject())
            .Single(example => example["id"]?.GetValue<string>() == id);

    private static bool IsExplicitNull(JsonObject obj, string key) =>
        obj.ContainsKey(key) && obj[key] is null;

    private static bool HasZeroNumber(JsonNode? node)
    {
        if (node is JsonValue value && value.TryGetValue<long>(out var number) && number == 0) return true;
        if (node is JsonObject obj) return obj.Any(pair => HasZeroNumber(pair.Value));
        if (node is JsonArray arr) return arr.Any(HasZeroNumber);
        return false;
    }

    private static void AssertNoLeak(
        string body, string label, string rawValue, Action<bool, string> check)
    {
        foreach (var marker in new[]
                 { "Exception", "StackTrace", "services/property-api", "Microsoft.AspNetCore" })
            check(!body.Contains(marker, StringComparison.OrdinalIgnoreCase), label + " hides " + marker);
        check(!body.Contains(rawValue, StringComparison.Ordinal), label + " does not echo the hostile id");
    }
}

// Test-only reader for cohort boundary checks; no production registration.
internal sealed class StubLocalityRead : ILocalityGuidanceRead
{
    private readonly LocalityGuidanceRow[] rows;

    public StubLocalityRead(params LocalityGuidanceRow[] rows) => this.rows = rows;

    public ValueTask<IReadOnlyList<LocalityGuidanceRow>> ListAsync(CancellationToken cancellationToken) =>
        ValueTask.FromResult<IReadOnlyList<LocalityGuidanceRow>>(rows);

    public ValueTask<LocalityGuidanceRow?> GetAsync(string id, CancellationToken cancellationToken) =>
        ValueTask.FromResult(rows.FirstOrDefault(row =>
            string.Equals(row.Id, id, StringComparison.Ordinal)));
}
