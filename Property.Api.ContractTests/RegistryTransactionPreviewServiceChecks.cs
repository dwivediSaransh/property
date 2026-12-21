using System.Text.Json;
using System.Text.Json.Nodes;
using Property.Api.Application;
using Property.Api.Domain;
using Property.Api.Infrastructure;

// Focused MHP-NET-063 checks: drive the real application service through the
// real synthetic catalogue adapter and the accepted NET061 exact examples.
// They prove structured Index II transactions (SRO office name, document
// number, registration date, anonymized party roles), the encumbrance status
// with a non-color indicator, unavailable-vs-zero non-coercion and a bounded
// client-safe 404 for unknown listings. No HTTP route, identity, entitlement,
// provider, persistence or client cutover is exercised here (NET064/065).
public static class RegistryTransactionPreviewServiceChecks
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
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "contracts", "api-preview", "REGISTRY_TRANSACTION_PREVIEW_CONTRACT.json")))
                dir = dir.Parent;
            repoRoot = dir?.FullName;
        }
        if (string.IsNullOrWhiteSpace(repoRoot))
            throw new InvalidOperationException("NET061 contract not found; set PROPERTY_REPO_ROOT");
        var contractPath = Path.Combine(repoRoot, "contracts", "api-preview",
            "REGISTRY_TRANSACTION_PREVIEW_CONTRACT.json");
        var contract = JsonNode.Parse(await File.ReadAllTextAsync(contractPath, cancellationToken))!.AsObject();

        static string? RawString(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;
        static long? Long(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<long>(out var number) ? number : null;
        static string[] Strings(JsonArray array) =>
            array.Select(node => node?.GetValue<string>() ?? string.Empty).ToArray();

        JsonObject? Example(string id)
        {
            foreach (var entry in contract["exactExamples"]!.AsArray())
            {
                var example = entry!.AsObject();
                if (RawString(example["id"]) == id) return example;
            }
            return null;
        }
        JsonObject Payload(string id) =>
            Example(id)?["payload"]!.AsObject() ?? throw new InvalidOperationException("Missing example " + id);

        // Canonical copy lives in legalBoundaryDisclosures. A few exactExamples
        // abbreviate noTitleGuarantee/syntheticOnlyNotice; the verbatim legal
        // copy is authoritative here ( NET062 aligned domain constants to it).
        var legal = contract["legalBoundaryDisclosures"]!.AsObject();
        var catalog = contract["encumbranceStatusCatalog"]!.AsArray();
        var matrix = contract["fixtureMatrix"]!.AsArray();

        var service = new RegistryTransactionPreviewService(new SyntheticRegistryTransactionPreviewRead());
        var recordingReader = new RecordingReader(new SyntheticRegistryTransactionPreviewRead());
        var recordingService = new RegistryTransactionPreviewService(recordingReader);
        var nullReader = new NullReader();
        var nullService = new RegistryTransactionPreviewService(nullReader);

        static RegistryTransactionQueryRequest FromQuery(JsonObject query) => new(
            RawString(query["listingId"]), query.ContainsKey("listingId"),
            RawString(query["lang"]), query.ContainsKey("lang"));

        void CheckProvenance(RegistryTransactionProvenance p, string fixtureId, string label)
        {
            var expected = Payload(label)["provenance"]!.AsObject();
            Check(p.Kind == RawString(expected["kind"])
                  && p.NotLive == expected["notLive"]!.GetValue<bool>()
                  && p.SourceRightsApproved == expected["sourceRightsApproved"]!.GetValue<bool>(),
                  label + " synthetic provenance marker matches contract");
            Check(p.Statement.Contains(fixtureId, StringComparison.Ordinal),
                  label + " re-anchors provenance to the consulted fixture");
        }

        void CheckDisclosures(RegistryTransactionDisclosures d, bool unavailable, string label)
        {
            Check(d.MaharashtraIgrESearchNotice == RawString(legal["maharashtraIgrESearchNotice"])
                  && d.NoTitleGuarantee == RawString(legal["noTitleGuarantee"])
                  && d.NoResultIsNotNoEncumbrance == RawString(legal["noResultIsNotNoEncumbrance"])
                  && d.SyntheticOnlyNotice == RawString(legal["syntheticOnlyNotice"]),
                  label + " keeps verbatim legal boundary disclosures");
            Check((d.UnavailableNotice is not null) == unavailable
                  && (!unavailable || d.UnavailableNotice == RawString(legal["unavailableNotice"])),
                  label + " emits unavailable notice only when required");
        }

        void CheckNoForbidden(RegistryTransactionServiceResult result, string label)
        {
            var json = JsonSerializer.Serialize(result);
            Check(RegistryTransactionLimits.ForbiddenResponseFields.All(
                    field => !json.Contains(field, StringComparison.OrdinalIgnoreCase)),
                  label + " serializes no forbidden/PII response field");
        }

        async Task CheckTransactions(string exampleId)
        {
            var payload = Payload(exampleId);
            var result = await service.GetTransactionsAsync(
                new RegistryTransactionQueryRequest(RawString(payload["listingId"]), true,
                    RawString(payload["locale"]), true), cancellationToken);
            Check(result.Valid && result.Status == RegistryTransactionPreviewService.StatusOk
                  && result.Transactions is not null && result.Encumbrance is null
                  && result.Outcome == RegistryTransactionPreviewService.OutcomeTransactions,
                  exampleId + " returns a bounded transactions envelope");
            var transactions = result.Transactions!;
            Check(transactions.ListingId == RawString(payload["listingId"])
                  && transactions.Locale == RawString(payload["locale"]),
                  exampleId + " echoes only the validated listing id and locale");
            CheckProvenance(transactions.Provenance, transactions.ListingId, exampleId);

            var coverage = payload["coverage"]!.AsObject();
            Check(transactions.Coverage.State == RawString(coverage["state"])
                  && transactions.Coverage.RecordedTransactions == Long(coverage["recordedTransactions"])
                  && transactions.Coverage.CountLabel == RawString(coverage["countLabel"])
                  && transactions.Coverage.Notice == RawString(coverage["notice"]),
                  exampleId + " coverage state/count/label/notice match contract");

            var sro = payload["sroJurisdiction"]!.AsObject();
            Check(transactions.SroJurisdiction.SroCode == RawString(sro["sroCode"])
                  && transactions.SroJurisdiction.SroOfficeName == RawString(sro["sroOfficeName"])
                  && transactions.SroJurisdiction.District == RawString(sro["district"])
                  && transactions.SroJurisdiction.Taluka == RawString(sro["taluka"])
                  && transactions.SroJurisdiction.State == RawString(sro["state"])
                  && transactions.SroJurisdiction.Book == RawString(sro["book"])
                  && transactions.SroJurisdiction.JurisdictionNotice == RawString(sro["jurisdictionNotice"])
                  && transactions.SroJurisdiction.SourceRightsStatus == RawString(sro["sourceRightsStatus"]),
                  exampleId + " SRO jurisdiction including office name matches contract");

            var expected = payload["transactions"]!.AsArray();
            Check(transactions.Transactions.Count == expected.Count,
                  exampleId + " deed entry count matches contract");
            for (var i = 0; i < expected.Count; i++)
            {
                var exp = expected[i]!.AsObject();
                var deed = transactions.Transactions[i];
                Check(deed.DeedId == RawString(exp["deedId"])
                      && deed.DocumentNumber == RawString(exp["documentNumber"])
                      && deed.RegistrationDate == RawString(exp["registrationDate"])
                      && deed.DeedType == RawString(exp["deedType"]),
                      $"{exampleId} deed[{i}] id/document number/registration date/type");
                Check(RegistryTransactionLimits.DeedTypes.Contains(deed.DeedType, StringComparer.Ordinal),
                      $"{exampleId} deed[{i}] deed type is in the closed vocabulary");

                var consideration = exp["consideration"]!.AsObject();
                Check(deed.Consideration.Amount == Long(consideration["amount"])
                      && deed.Consideration.Currency == RawString(consideration["currency"])
                      && deed.Consideration.Purpose == RawString(consideration["purpose"])
                      && deed.Consideration.Availability == RawString(consideration["availability"])
                      && deed.Consideration.Notice == RawString(consideration["notice"]),
                      $"{exampleId} deed[{i}] registered consideration (null never zero)");

                var parties = exp["parties"]!.AsArray();
                Check(deed.Parties.Count == parties.Count, $"{exampleId} deed[{i}] party count");
                for (var p = 0; p < parties.Count; p++)
                {
                    var party = deed.Parties[p];
                    var expectedParty = parties[p]!.AsObject();
                    Check(party.Role == RawString(expectedParty["role"])
                          && party.DisplayName == RawString(expectedParty["displayName"])
                          && RegistryTransactionLimits.PartyRoles.Contains(party.Role, StringComparer.Ordinal)
                          && party.DisplayName.Contains("(redacted)", StringComparison.Ordinal),
                          $"{exampleId} deed[{i}] party[{p}] is an anonymized closed role");
                }

                Check(deed.PropertyReference == RawString(exp["propertyReference"])
                      && deed.SroCode == RawString(exp["sroCode"])
                      && deed.SourceLabel == RawString(exp["sourceLabel"]),
                      $"{exampleId} deed[{i}] property reference/SRO/source label");
            }

            CheckDisclosures(transactions.Disclosures,
                RawString(coverage["state"]) == RegistryTransactionLimits.CoverageUnavailable, exampleId);
            Check(transactions.PendingHumanGates.SequenceEqual(
                    Strings(payload["pendingHumanGates"]!.AsArray())),
                  exampleId + " pending human gates match contract");
            Check(result.Boundary == RegistryTransactionBoundary.Synthetic(),
                  exampleId + " keeps the stateless/no-provider/no-persistence boundary");
            CheckNoForbidden(result, exampleId);
        }

        async Task CheckEncumbrance(string exampleId)
        {
            var payload = Payload(exampleId);
            var result = await service.GetEncumbranceAsync(
                new RegistryTransactionQueryRequest(RawString(payload["listingId"]), true,
                    RawString(payload["locale"]), true), cancellationToken);
            Check(result.Valid && result.Status == RegistryTransactionPreviewService.StatusOk
                  && result.Encumbrance is not null && result.Transactions is null
                  && result.Outcome == RegistryTransactionPreviewService.OutcomeEncumbrance,
                  exampleId + " returns a bounded encumbrance envelope");
            var encumbrance = result.Encumbrance!;
            Check(encumbrance.ListingId == RawString(payload["listingId"])
                  && encumbrance.Locale == RawString(payload["locale"]),
                  exampleId + " echoes only validated listing id and locale");
            CheckProvenance(encumbrance.Provenance, encumbrance.ListingId, exampleId);

            var expectedStatus = payload["encumbrance"]!.AsObject();
            var indicator = expectedStatus["indicator"]!.AsObject();
            Check(encumbrance.Encumbrance.Status == RawString(expectedStatus["status"])
                  && encumbrance.Encumbrance.Explanation == RawString(expectedStatus["explanation"]),
                  exampleId + " encumbrance status and scoped explanation match contract");
            Check(encumbrance.Encumbrance.Indicator.Symbol == RawString(indicator["symbol"])
                  && encumbrance.Encumbrance.Indicator.Shape == RawString(indicator["shape"])
                  && encumbrance.Encumbrance.Indicator.TextLabel == RawString(indicator["textLabel"])
                  && encumbrance.Encumbrance.Indicator.AriaLabel == RawString(indicator["ariaLabel"])
                  && encumbrance.Encumbrance.Indicator.ColorAlone == indicator["colorAlone"]!.GetValue<bool>()
                  && encumbrance.Encumbrance.Indicator.IsClientSafe,
                  exampleId + " non-color symbol/shape/text/aria indicator matches contract");

            var certificate = payload["ecCertificate"]!.AsObject();
            Check(encumbrance.EcCertificate.CertificateNumber == RawString(certificate["certificateNumber"])
                  && encumbrance.EcCertificate.PeriodFrom == RawString(certificate["periodFrom"])
                  && encumbrance.EcCertificate.PeriodTo == RawString(certificate["periodTo"])
                  && encumbrance.EcCertificate.Coverage == RawString(certificate["coverage"]),
                  exampleId + " EC certificate number/period/coverage match contract");
            var certificateSro = certificate["sroJurisdiction"]!.AsObject();
            Check(encumbrance.EcCertificate.SroJurisdiction.SroCode == RawString(certificateSro["sroCode"])
                  && encumbrance.EcCertificate.SroJurisdiction.SroOfficeName == RawString(certificateSro["sroOfficeName"]),
                  exampleId + " EC certificate carries SRO jurisdiction and office name");

            var amounts = payload["considerationAmounts"]!.AsArray();
            Check(encumbrance.ConsiderationAmounts.Count == amounts.Count,
                  exampleId + " consideration amount count matches contract");
            for (var i = 0; i < amounts.Count; i++)
            {
                var exp = amounts[i]!.AsObject();
                var amount = encumbrance.ConsiderationAmounts[i];
                Check(amount.DeedId == RawString(exp["deedId"])
                      && amount.Amount == Long(exp["amount"])
                      && amount.Currency == RawString(exp["currency"])
                      && amount.Purpose == RawString(exp["purpose"])
                      && amount.Availability == RawString(exp["availability"])
                      && amount.Notice == RawString(exp["notice"]),
                      $"{exampleId} amount[{i}] matches (missing amount is null, never zero)");
                Check(amount.Purpose == RegistryTransactionLimits.ConsiderationPurpose
                      && amount.Currency == RegistryTransactionLimits.ConsiderationCurrency,
                      $"{exampleId} amount[{i}] keeps the registered-consideration purpose boundary");
            }

            var reviewStatus = RawString(payload["reviewStatus"]);
            if (reviewStatus is not null)
                Check(encumbrance.ReviewStatus == reviewStatus,
                      exampleId + " locale review status matches contract");
            CheckDisclosures(encumbrance.Disclosures,
                RawString(certificate["coverage"]) == RegistryTransactionLimits.EcNotAvailable
                || RawString(payload["listingId"]) == "listing-2", exampleId);
            Check(encumbrance.PendingHumanGates.SequenceEqual(
                    Strings(payload["pendingHumanGates"]!.AsArray())),
                  exampleId + " pending human gates match contract");
            Check(result.Boundary == RegistryTransactionBoundary.Synthetic(),
                  exampleId + " keeps the stateless/no-provider/no-persistence boundary");
            CheckNoForbidden(result, exampleId);
        }

        async Task CheckReject(string exampleId, bool useEncumbrance)
        {
            var example = Example(exampleId)!;
            var expect = example["expect"]!.AsObject();
            var query = example["payload"]!["query"]!.AsObject();
            var request = FromQuery(query);
            var result = useEncumbrance
                ? await service.GetEncumbranceAsync(request, cancellationToken)
                : await service.GetTransactionsAsync(request, cancellationToken);
            Check(!result.Valid
                  && result.Status == expect["status"]!.GetValue<int>()
                  && result.Error!.Code == RawString(expect["errorCode"])
                  && result.Transactions is null && result.Encumbrance is null,
                  exampleId + " bounded rejection with client-safe error");
            Check(result.Errors.All(error => error.ClientSafe && !string.IsNullOrEmpty(error.Message)),
                  exampleId + " never emits diagnostic detail in an error envelope");
            var serialized = JsonSerializer.Serialize(result);
            var listing = RawString(query["listingId"]);
            if (listing is { Length: > 3 })
                Check(!serialized.Contains(listing, StringComparison.OrdinalIgnoreCase),
                      exampleId + " never echoes the rejected listing id");
            var lang = RawString(query["lang"]);
            if (lang is { Length: > 3 })
                Check(!serialized.Contains(lang, StringComparison.OrdinalIgnoreCase),
                      exampleId + " never echoes the rejected locale");
        }

        // Contract-driven success paths for both operations, all four listings.
        await CheckTransactions("transactions-response-recorded");
        await CheckTransactions("transactions-response-zero");
        await CheckTransactions("transactions-response-unavailable");
        await CheckEncumbrance("encumbrance-response-active");
        await CheckEncumbrance("encumbrance-response-unavailable");

        // Request examples exercise normalization (mr-IN -> mr, absent lang -> en).
        var activeRequest = FromQuery(Payload("encumbrance-request-active")["query"]!.AsObject());
        var normalized = await service.GetEncumbranceAsync(activeRequest, cancellationToken);
        Check(normalized.Valid && normalized.Encumbrance!.Locale == RegistryTransactionLimits.LocaleMarathi,
              "mr-IN normalizes to the supported mr locale");
        var zeroRequest = FromQuery(Payload("transactions-request-zero")["query"]!.AsObject());
        var defaultLocale = await service.GetTransactionsAsync(zeroRequest, cancellationToken);
        Check(defaultLocale.Valid && defaultLocale.Transactions!.Locale == RegistryTransactionLimits.LocaleEnglish,
              "absent lang defaults to en for a well-formed listing id");

        // Bounded rejections: traversal, encoded traversal, SQLi, unknown id, unsupported locale.
        await CheckReject("reject-traversal-listing-id", false);
        await CheckReject("reject-encoded-traversal-listing-id", true);
        await CheckReject("reject-metacharacter-listing-id", false);
        await CheckReject("reject-unknown-listing-id", true);
        await CheckReject("reject-unsupported-locale", false);

        var errorEnvelope = Payload("reject-error-envelope")["error"]!.AsObject();
        var rejected = await service.GetTransactionsAsync(
            new RegistryTransactionQueryRequest("../../etc/passwd", true, null, false), cancellationToken);
        Check(rejected.Error!.Code == RawString(errorEnvelope["code"])
              && rejected.Error.Message == RawString(errorEnvelope["message"])
              && rejected.Error.ClientSafe == errorEnvelope["clientSafe"]!.GetValue<bool>(),
              "client-safe error envelope matches the contract exactly");

        // Reader integration: the service consults the port exactly once with
        // the validated id (no unused helper, no widening, no fallback).
        var recordingResult = await recordingService.GetTransactionsAsync(
            new RegistryTransactionQueryRequest("fixture-pune-flat-01", true, null, false), cancellationToken);
        Check(recordingResult.Valid && recordingReader.Ids.Count == 1
              && recordingReader.Ids[0] == "fixture-pune-flat-01",
              "service consults the read port once with the validated listing id");

        var missingResult = await nullService.GetEncumbranceAsync(
            new RegistryTransactionQueryRequest("listing-1", true, null, false), cancellationToken);
        Check(!missingResult.Valid && missingResult.Status == RegistryTransactionPreviewService.StatusNotFound
              && missingResult.Error!.Code == RegistryTransactionErrorCodes.UnknownListingId
              && missingResult.Encumbrance is null && missingResult.Transactions is null,
              "reader gap fails closed to a client-safe 404 with no projection");
        Check(nullReader.Calls == 1 && nullReader.Ids[0] == "listing-1",
              "reader gap does not retry or fall back to another fixture");

        // Matrix parity: recorded count, deed-entry count, encumbrance status,
        // EC coverage and SRO code agree with the accepted fixture matrix.
        foreach (var row in matrix)
        {
            var rowObject = row!.AsObject();
            var id = RawString(rowObject["listingId"])!;
            var request = new RegistryTransactionQueryRequest(id, true, null, false);
            var tx = (await service.GetTransactionsAsync(request, cancellationToken)).Transactions!;
            var enc = (await service.GetEncumbranceAsync(request, cancellationToken)).Encumbrance!;
            Check(tx.Coverage.State == RawString(rowObject["coverageState"])
                  && tx.Coverage.RecordedTransactions == Long(rowObject["recordedTransactions"])
                  && tx.Transactions.Count == rowObject["transactions"]!.AsArray().Count,
                  id + " coverage and deed count match fixture matrix");
            Check(enc.Encumbrance.Status == RawString(rowObject["encumbranceStatus"])
                  && enc.EcCertificate.Coverage == RawString(rowObject["ecCoverage"])
                  && enc.EcCertificate.SroJurisdiction.SroCode == RawString(rowObject["sroCode"]),
                  id + " encumbrance status, EC coverage and SRO code match fixture matrix");
            Check(enc.Encumbrance.Indicator.IsClientSafe
                  && !enc.Encumbrance.Indicator.ColorAlone
                  && RegistryTransactionLimits.IndicatorShapes.Contains(
                      enc.Encumbrance.Indicator.Shape, StringComparer.Ordinal),
                  id + " indicator carries a non-color closed shape");
            Check(tx.Transactions.All(deed => deed.Parties.All(party =>
                      RegistryTransactionLimits.PartyRoles.Contains(party.Role, StringComparer.Ordinal)
                      && party.DisplayName.Contains("(redacted)", StringComparison.Ordinal))),
                  id + " all party roles are anonymized");
        }

        // Every catalog status is reachable and its symbol/shape/text/aria copy
        // is verbatim, with the coverage fail-closed rule respected.
        foreach (var entry in catalog)
        {
            var entryObject = entry!.AsObject();
            var status = RawString(entryObject["status"])!;
            var listing = status switch
            {
                "NIL_ENCUMBRANCE" => "listing-1",
                "ACTIVE_MORTGAGE" => "fixture-pune-flat-01",
                "CHARGE_REGISTERED" => "fixture-pune-office-02",
                "RECORD_UNAVAILABLE" => "listing-2",
                _ => throw new InvalidOperationException("Unexpected catalog status " + status),
            };
            var enc = (await service.GetEncumbranceAsync(
                new RegistryTransactionQueryRequest(listing, true, null, false), cancellationToken)).Encumbrance!;
            // The accepted catalog stores indicator fields flat on each entry.
            var indicator = entryObject;
            Check(enc.Encumbrance.Status == status
                  && enc.Encumbrance.Indicator.Symbol == RawString(indicator["symbol"])
                  && enc.Encumbrance.Indicator.Shape == RawString(indicator["shape"])
                  && enc.Encumbrance.Indicator.TextLabel == RawString(indicator["textLabel"])
                  && enc.Encumbrance.Indicator.AriaLabel == RawString(indicator["ariaLabel"])
                  && enc.Encumbrance.Indicator.ColorAlone == indicator["colorAlone"]!.GetValue<bool>()
                  && enc.Encumbrance.Explanation == RawString(entryObject["explanation"]),
                  status + " indicator and explanation match the catalog verbatim");
            var allowed = Strings(entryObject["allowedCoverage"]!.AsArray());
            Check(allowed.Contains(enc.EcCertificate.Coverage, StringComparer.Ordinal),
                  status + " resolved only on allowed coverage");
        }
        Check(RegistryTransactionLimits.ReviewStatus(RegistryTransactionLimits.LocaleEnglish)
              == "canonical-english"
              && RegistryTransactionLimits.ReviewStatus(RegistryTransactionLimits.LocaleMarathi)
                  == "draft-pending-human-linguistic-and-legal-review",
              "review status discriminates canonical English from draft Marathi");

        // Cancellation is observed before the port is consulted.
        using (var cts = new CancellationTokenSource())
        {
            cts.Cancel();
            try
            {
                await service.GetTransactionsAsync(
                    new RegistryTransactionQueryRequest("listing-1", true, null, false), cts.Token);
                throw new InvalidOperationException("Service ignored a pre-cancelled token");
            }
            catch (OperationCanceledException)
            {
                Check(true, "service honors a pre-cancelled token before fixture lookup");
            }
        }

        Console.WriteLine($"MHP-NET-063 focused registry transaction service checks passed: {checks}");
        return checks;
    }

    // Records the exact ids the service asks the port for, then delegates.
    private sealed class RecordingReader(IRegistryTransactionPreviewRead inner) : IRegistryTransactionPreviewRead
    {
        public List<string> Ids { get; } = [];

        public async ValueTask<RegistryTransactionFixture?> GetAsync(
            string listingId, CancellationToken cancellationToken)
        {
            Ids.Add(listingId);
            return await inner.GetAsync(listingId, cancellationToken);
        }
    }

    // Models a catalogue gap: no fixture, no fallback and no fabricated result.
    private sealed class NullReader : IRegistryTransactionPreviewRead
    {
        public int Calls { get; private set; }
        public List<string> Ids { get; } = [];

        public ValueTask<RegistryTransactionFixture?> GetAsync(
            string listingId, CancellationToken cancellationToken)
        {
            Calls++;
            Ids.Add(listingId);
            return ValueTask.FromResult<RegistryTransactionFixture?>(null);
        }
    }
}
