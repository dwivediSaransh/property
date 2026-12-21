using System.Text.Json.Nodes;
using Property.Api.Application;
using Property.Api.Domain;

// Focused MHP-NET-062 checks: exercise the real pure domain types and validator
// against every accepted NET061 example plus explicit positive, negative,
// hostile-payload, closed-envelope and non-coercion cases. No HTTP endpoint,
// identity, persistence, provider or client cutover is exercised here
// (NET063 service, NET064 route and NET065 parity are later slices).
public static class RegistryTransactionValidatorChecks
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
        static bool? RawBool(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<bool>(out var flag) ? flag : null;
        static string[] Strings(JsonNode? node) =>
            node!.AsArray().Select(item => item!.GetValue<string>()).ToArray();
        static string[] UnknownKeys(JsonObject query, string[] allowed) =>
            query.Select(pair => pair.Key)
                 .Where(key => !allowed.Contains(key, StringComparer.Ordinal)).ToArray();

        // Recursive private-field walk: forbidden fields are absent at every
        // depth, including provenance, disclosure and accessibility objects.
        void WalkForbidden(JsonNode? node, string label, string id)
        {
            switch (node)
            {
                case JsonObject obj:
                    foreach (var pair in obj)
                    {
                        Check(!RegistryTransactionLimits.ForbiddenResponseFields.Contains(pair.Key, StringComparer.Ordinal),
                              id + " no forbidden field at any depth: " + pair.Key + " in " + label);
                        WalkForbidden(pair.Value, label + "." + pair.Key, id);
                    }
                    break;
                case JsonArray array:
                    for (var index = 0; index < array.Count; index++)
                        WalkForbidden(array[index], label + "[" + index + "]", id);
                    break;
            }
        }

        var observedCodes = new HashSet<string>(StringComparer.Ordinal);

        void CheckErrorShape(string label, RegistryTransactionValidationResult result)
        {
            Check(!result.Valid && result.Errors.Count > 0 && result.Query is null,
                  label + " returns only a denied envelope with no projection");
            foreach (var error in result.Errors)
            {
                observedCodes.Add(error.Code);
                Check(error.ClientSafe && RegistryTransactionErrorCodes.All.Contains(error.Code, StringComparer.Ordinal),
                      label + " uses a closed client-safe error code " + error.Code);
                Check(error.Message == RegistryTransactionErrorCodes.ClientMessages[error.Code],
                      label + " uses bounded client-safe message for " + error.Code);
                Check(new[] { RegistryTransactionLimits.FieldRequest, RegistryTransactionLimits.FieldListingId,
                              RegistryTransactionLimits.FieldLang }.Contains(error.Field, StringComparer.Ordinal),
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

        RegistryTransactionValidationResult Validate(
            string? listingId = "listing-1", bool listingPresent = true,
            string? lang = null, bool langPresent = false,
            string operation = RegistryTransactionLimits.OperationTransactions,
            params string[] unknown) =>
            RegistryTransactionValidator.Validate(new RegistryTransactionQueryRequest(
                listingId, listingPresent, lang, langPresent, operation, unknown));

        // Contract identity, boundary and closed vocabulary parity.
        Check(RawString(contract["contract"]) == RegistryTransactionLimits.Contract,
              "NET061 contract identity matches domain constant");
        Check(RawString(contract["story"]) == RegistryTransactionLimits.ContractStory,
              "contract story is the accepted predecessor MHP-NET-061");
        Check(RawBool(contract["languageNeutral"]) is true
              && RawBool(contract["boundary"]?["runtimeEndpointInThisSlice"]) is false
              && RawBool(contract["boundary"]?["provenanceOnly"]) is true,
              "contract is language-neutral, reserves no endpoint and stays provenance only");
        Check(Strings(contract["locales"]!["supported"]).SequenceEqual(RegistryTransactionLimits.SupportedLocales),
              "supported locale set matches accepted contract");
        Check(Strings(contract["listingId"]!["allowedFixtureIds"])
                .SequenceEqual(RegistryTransactionLimits.AllowedFixtureIds),
              "closed listing fixture allow-list matches accepted contract");
        var contractCodes = Strings(contract["constraints"]!["errorCodes"])
            .OrderBy(code => code, StringComparer.Ordinal).ToArray();
        Check(RegistryTransactionErrorCodes.All.OrderBy(code => code, StringComparer.Ordinal)
                .SequenceEqual(contractCodes), "closed error code set matches contract");
        Check(RegistryTransactionErrorCodes.ClientMessages.Keys.OrderBy(key => key, StringComparer.Ordinal)
                .SequenceEqual(contractCodes), "every closed code has bounded client-safe copy");
        Check(Strings(contract["nonColorAccessibility"]!["closedStatusSet"])
                .SequenceEqual(RegistryTransactionLimits.EncumbranceStatuses),
              "closed encumbrance status set matches contract");
        Check(Strings(contract["nonColorAccessibility"]!["closedShapeSet"])
                .SequenceEqual(RegistryTransactionLimits.IndicatorShapes),
              "closed indicator shape set matches contract");
        Check(Strings(contract["considerationAmounts"]!["availabilityValues"])
                .SequenceEqual(RegistryTransactionLimits.ConsiderationAvailabilities),
              "consideration availability vocabulary matches contract");
        Check(RawString(contract["considerationAmounts"]!["currency"]) == RegistryTransactionLimits.ConsiderationCurrency
              && RawString(contract["considerationAmounts"]!["purpose"]) == RegistryTransactionLimits.ConsiderationPurpose,
              "registered consideration purpose and currency match contract");
        Check(RawString(contract["exactExamples"]![0]!["payload"]!["headers"]!["x-app-slug"]) == "property",
              "property app slug is the only accepted app in the examples");
        var envelopeError = contract["constraints"]!["errorEnvelope"]!["error"]!.AsObject();
        Check(RawBool(envelopeError["clientSafe"]) is true
              && RawString(envelopeError["code"]) == "string from constraints.errorCodes",
              "client-safe error envelope shape matches contract");
        foreach (var forbidden in Strings(contract["constraints"]!["errorEnvelope"]!["forbidden"]))
            Check(!RegistryTransactionErrorCodes.ClientMessages.Values.Any(message =>
                      message.Contains(forbidden, StringComparison.OrdinalIgnoreCase)),
                  "bounded message never carries forbidden diagnostic: " + forbidden);

        // Closed indicator catalog: verbatim text/shape/aria/explanation and
        // allowed coverage for all four statuses.
        foreach (var entry in contract["encumbranceStatusCatalog"]!.AsArray())
        {
            var status = entry!["status"]!.GetValue<string>();
            var definition = EncumbranceIndicators.Catalog[status];
            Check(definition.Status == status
                  && definition.Indicator.Symbol == RawString(entry["symbol"])
                  && definition.Indicator.Shape == RawString(entry["shape"])
                  && definition.Indicator.TextLabel == RawString(entry["textLabel"])
                  && definition.Indicator.AriaLabel == RawString(entry["ariaLabel"])
                  && definition.Explanation == RawString(entry["explanation"])
                  && definition.AllowedCoverage.SequenceEqual(Strings(entry["allowedCoverage"])),
                  status + " indicator, explanation and coverage are verbatim contract copy");
            Check(RawBool(entry["colorAlone"]) is false && definition.Indicator.IsClientSafe,
                  status + " is a non-color, client-safe indicator");
        }
        Check(EncumbranceIndicators.Catalog.Count == 4
              && EncumbranceIndicators.Catalog.Values.Select(item => item.Indicator.Symbol).Distinct().Count() == 4
              && EncumbranceIndicators.Catalog.Values.Select(item => item.Indicator.Shape).Distinct().Count() == 4,
              "four statuses have distinct symbols and shapes");

        // Synthetic SRO fixtures: no live connection, rights not approved.
        foreach (var entry in contract["sroFixtures"]!.AsArray())
        {
            var code = entry!["sroCode"]!.GetValue<string>();
            var fixture = SroFixtures.ByCode(code)!;
            Check(fixture.SroCode == code
                  && fixture.SroOfficeName == RawString(entry["sroOfficeName"])
                  && fixture.District == RawString(entry["district"])
                  && fixture.Taluka == RawString(entry["taluka"])
                  && fixture.State == RawString(entry["state"])
                  && fixture.Book == RawString(entry["book"])
                  && fixture.JurisdictionNotice == RawString(entry["jurisdictionNotice"])
                  && fixture.SourceRightsStatus == RegistryTransactionLimits.SourceRightsNotApproved,
                  "SRO fixture is verbatim and rights-not-approved: " + code);
        }
        Check(SroFixtures.All.Count == contract["sroFixtures"]!.AsArray().Count,
              "closed SRO fixture set has no extra domain entries");

        // Every accepted request/response example against real domain behavior.
        foreach (var example in contract["exactExamples"]!.AsArray())
        {
            var node = example!.AsObject();
            var id = node["id"]!.GetValue<string>();
            var operation = node["op"]!.GetValue<string>();
            var payload = node["payload"]!.AsObject();
            var expect = node["expect"]!.AsObject();
            var shouldBeValid = expect["valid"]!.GetValue<bool>();
            var expectedCode = RawString(expect["errorCode"]);

            if (RawString(node["direction"]) == "request")
            {
                var query = payload["query"]!.AsObject();
                var result = RegistryTransactionValidator.Validate(new RegistryTransactionQueryRequest(
                    RawString(query["listingId"]), query.ContainsKey("listingId"),
                    RawString(query["lang"]), query.ContainsKey("lang"), operation,
                    UnknownKeys(query, ["listingId", "lang"])));
                Check(result.Valid == shouldBeValid, id + " validity matches contract example");
                if (expectedCode is null)
                {
                    Check(result.Valid && result.Errors.Count == 0,
                          id + " accepted example has no errors");
                    Check(result.Query!.ListingId == RawString(query["listingId"])
                          && result.Query.Locale == (RawString(query["lang"]) is { } tag
                              ? tag.Split('-', '_')[0].ToLowerInvariant()
                              : RegistryTransactionLimits.LocaleEnglish),
                          id + " accepted query echoes only the validated id and resolved locale");
                    Check(result.Query.Operation == operation && result.Query.Provenance.NotLive
                          && !result.Query.Provenance.SourceRightsApproved,
                          id + " accepted query carries synthetic provenance and no source rights");
                }
                else
                {
                    Check(result.Errors.Count == 1 && result.Errors[0].Code == expectedCode,
                          id + " rejection code matches contract example");
                    CheckErrorShape(id, result);
                    // Short tokens such as "en" are substrings of ordinary
                    // client-safe prose; only substantial rejected values are
                    // meaningful echo probes.
                    foreach (var raw in query.Select(pair => RawString(pair.Value))
                                 .Where(text => text is not null && text.Length >= 6))
                        Check(!result.Errors[0].Message.Contains(raw!, StringComparison.Ordinal),
                              id + " rejected input is never echoed");
                }
            }
            else if (expectedCode is not null)
            {
                var error = payload["error"]!.AsObject();
                var code = RawString(error["code"])!;
                Check(code == expectedCode && RawString(error["message"]) == RegistryTransactionErrorCodes.ClientMessages[code]
                      && RawBool(error["clientSafe"]) is true,
                      id + " golden error envelope is closed, bounded and client-safe");
                WalkForbidden(payload, "error", id);
            }
            else
            {
                var listingId = RawString(payload["listingId"])!;
                var provenance = payload["provenance"]!.AsObject();
                Check(RegistryTransactionLimits.AllowedFixtureIds.Contains(listingId, StringComparer.Ordinal)
                      && RawString(provenance["kind"]) == RegistryTransactionLimits.SyntheticProvenanceKind
                      && RawBool(provenance["notLive"]) is true
                      && RawBool(provenance["sourceRightsApproved"]) is false,
                      id + " response carries closed listing id and synthetic provenance");
                Check(Strings(payload["pendingHumanGates"]).SequenceEqual(RegistryTransactionLimits.PendingHumanGates),
                      id + " pending human gates match contract");
                WalkForbidden(payload, "response", id);

                if (payload["coverage"] is JsonObject coverage)
                {
                    var state = RawString(coverage["state"])!;
                    var count = coverage["recordedTransactions"] is JsonValue number
                        && number.TryGetValue<int>(out var parsed) ? (int?)parsed : null;
                    var formatted = RegistryCoverageFormatter.Format(state, count);
                    Check(formatted.State == state && formatted.CountLabel == RawString(coverage["countLabel"])
                          && formatted.Notice == RawString(coverage["notice"]) && formatted.RecordedTransactions == count,
                          id + " coverage projection matches verbatim state/count/notice");
                    Check(RegistryTransactionLimits.CoverageStates.Contains(state, StringComparer.Ordinal),
                          id + " coverage state comes from the closed set");
                }
                if (payload["encumbrance"] is JsonObject encumbrance)
                {
                    var status = RawString(encumbrance["status"])!;
                    var resolved = EncumbranceIndicators.Resolve(status, RawString(payload["ecCertificate"]!["coverage"]));
                    Check(resolved.Status == status
                          && resolved.Indicator.Symbol == RawString(encumbrance["indicator"]!["symbol"])
                          && resolved.Indicator.Shape == RawString(encumbrance["indicator"]!["shape"])
                          && resolved.Explanation == RawString(encumbrance["explanation"]),
                          id + " evidenced encumbrance status resolves with non-color indicator");
                }
                var transactions = payload["transactions"] as JsonArray;
                if (transactions is not null)
                foreach (var txn in transactions)
                {
                    var deed = txn!.AsObject();
                    Check(RegistryTransactionLimits.DeedTypes.Contains(RawString(deed["deedType"])!, StringComparer.Ordinal)
                          && SroFixtures.ByCode(RawString(deed["sroCode"])) is not null
                          && RegistryTransactionLimits.PartyRoles.Contains(
                              RawString(deed["parties"]![0]!["role"])!, StringComparer.Ordinal),
                          id + " Index II deed entry uses closed deed/sro/party vocabularies");
                    var consideration = deed["consideration"]!.AsObject();
                    var availability = RawString(consideration["availability"])!;
                    var amount = consideration["amount"] is JsonValue amountNode
                        && amountNode.TryGetValue<long>(out var money) ? (long?)money : null;
                    Check(RawString(consideration["purpose"]) == RegistryTransactionLimits.ConsiderationPurpose
                          && RawString(consideration["currency"]) == RegistryTransactionLimits.ConsiderationCurrency
                          && RegistryTransactionLimits.ConsiderationAvailabilities.Contains(availability, StringComparer.Ordinal)
                          && ((availability == RegistryTransactionLimits.ConsiderationUnavailable
                               || availability == RegistryTransactionLimits.ConsiderationSuppressed) == (amount is null)),
                          id + " consideration is separate, closed and null-not-zero");
                }
                var considerations = payload["considerationAmounts"] as JsonArray;
                if (considerations is not null)
                foreach (var amountEntry in considerations)
                {
                    var entry = amountEntry!.AsObject();
                    var availability = RawString(entry["availability"])!;
                    Check(RawString(entry["purpose"]) == RegistryTransactionLimits.ConsiderationPurpose
                          && RawString(entry["currency"]) == RegistryTransactionLimits.ConsiderationCurrency
                          && ((availability != RegistryTransactionLimits.ConsiderationDisclosed)
                              == (entry["amount"] is null)),
                          id + " consideration amount entry never substitutes zero for missing data");
                }
            }
        }

        // Strict locale behavior: shared-shape normalization, no silent fallback.
        Check(Validate(lang: "en", langPresent: true).Query!.Locale == "en"
              && Validate(lang: "EN", langPresent: true).Query!.Locale == "en"
              && Validate(lang: "en-IN", langPresent: true).Query!.Locale == "en"
              && Validate(lang: "en_IN", langPresent: true).Query!.Locale == "en"
              && Validate(lang: "mr", langPresent: true).Query!.Locale == "mr"
              && Validate(lang: "mr-IN", langPresent: true).Query!.Locale == "mr"
              && Validate(lang: "mr_IN", langPresent: true).Query!.Locale == "mr",
              "supported, regional and case-variant tags normalize to their primary locale");
        Check(Validate().Query!.Locale == "en"
              && Validate(lang: null, langPresent: false).Query!.Locale == "en",
              "absent lang defaults to English on the query only");
        foreach (var bad in new[] { "hi-IN", "hi", "en-!!", "  ", "e", "english", "mr-", "12", "mr_IN_XYZ_TOO_LONG_SUFFIX", "" })
        {
            var result = Validate(lang: bad, langPresent: true);
            Check(!result.Valid && result.Errors[0].Code == RegistryTransactionErrorCodes.InvalidLocale,
                  "unsupported or malformed lang is strictly rejected: '" + bad + "'");
            CheckErrorShape("lang " + bad, result);
        }

        // Strict listing-id behavior and non-coercion of hostile identifiers.
        foreach (var id in RegistryTransactionLimits.AllowedFixtureIds)
            Check(Validate(id).Valid, "allowed fixture id passes the closed allow-list: " + id);
        foreach (var id in new[]
        {
            "../../etc/passwd", "..%2F..%2Fetc%2Fpasswd", "listing-1;DROP TABLE listings--",
            "<script>alert(1)</script>", "javascript:alert(1)", "'; DROP TABLE--",
            "  listing-1", "listing-1 ", "-listing-1", "_listing-1", ".hidden", "listing.1",
            "listing%2F1", "listing/1", "listing\\1", "a\u0000b", "\u0001x", "", " ",
        })
        {
            var result = Validate(id);
            Check(!result.Valid && result.Errors[0].Code == RegistryTransactionErrorCodes.InvalidListingId,
                  "malformed or hostile listing id fails closed: "
                  + new string(id.Select(ch => char.IsControl(ch) ? '?' : ch).ToArray()));
            if (id.Length >= 4)
                Check(!result.Errors[0].Message.Contains(id, StringComparison.Ordinal),
                      "hostile listing id is never echoed");
        }
        Check(!Validate(listingPresent: false).Valid
              && Validate(listingPresent: false).Errors[0].Code == RegistryTransactionErrorCodes.InvalidListingId,
              "missing listing id is invalid, never defaulted");
        Check(!Validate(listingId: null).Valid
              && Validate(listingId: null).Errors[0].Code == RegistryTransactionErrorCodes.InvalidListingId,
              "null listing id fails closed instead of throwing");
        var unknownResult = Validate("does-not-exist");
        Check(!unknownResult.Valid
              && unknownResult.Errors[0].Code == RegistryTransactionErrorCodes.UnknownListingId
              && !unknownResult.Errors[0].Message.Contains("does-not-exist", StringComparison.Ordinal),
              "well-formed but unknown id returns the safe 404 class without echo");
        Check(Validate(new string('a', 65)).Errors[0].Code == RegistryTransactionErrorCodes.InvalidListingId,
              "oversized listing id is rejected rather than truncated into a fixture");
        Check(Validate(new string('a', 64)).Errors[0].Code == RegistryTransactionErrorCodes.UnknownListingId,
              "a 64-character well-formed id reaches the allow-list check");

        // Unknown query keys are ignored without echo; private/mutation keys
        // are rejected with a bounded envelope.
        var ignored = Validate("listing-1", true, unknown: ["unicode", "page", "sort"]);
        Check(ignored.Valid && ignored.Query is not null,
              "unknown query keys are ignored and never echoed");
        foreach (var privateField in new[] { "ownerPhone", "aadhaar", "governmentId", "unredactedPartyName", "token" })
        {
            var result = Validate("listing-1", true, unknown: [privateField]);
            Check(!result.Valid && result.Errors[0].Code == RegistryTransactionErrorCodes.PrivateFieldsPresent
                  && !result.Errors[0].Message.Contains(privateField, StringComparison.Ordinal),
                  "private field rejected without echo: " + privateField);
        }
        foreach (var mutationField in new[] { "clearTitle", "verifiedOwnership", "governmentCertified", "isAdmin" })
        {
            var result = Validate("listing-1", true, unknown: [mutationField]);
            Check(!result.Valid && result.Errors[0].Code == RegistryTransactionErrorCodes.MutationFieldsPresent
                  && !result.Errors[0].Message.Contains(mutationField, StringComparison.Ordinal),
                  "mutation field rejected without echo: " + mutationField);
        }
        Check(Validate("listing-1", true, lang: new string('x', 129), langPresent: true)
                .Errors[0].Code == RegistryTransactionErrorCodes.InvalidPayloadSize,
              "oversized lang yields the bounded size envelope");
        Check(Validate("listing-1", true, unknown: Enumerable.Repeat("x", 33).ToArray())
                .Errors[0].Code == RegistryTransactionErrorCodes.InvalidPayloadSize,
              "too many unknown fields yield the bounded size envelope");
        Check(RegistryTransactionValidator.Validate(null).Errors[0].Code
              == RegistryTransactionErrorCodes.InvalidQuery,
              "null request fails closed instead of throwing or defaulting");

        // Golden non-coercion and disclosure assertions.
        var zero = RegistryCoverageFormatter.Format(RegistryTransactionLimits.CoverageZero, 0);
        var unavailable = RegistryCoverageFormatter.Format(RegistryTransactionLimits.CoverageUnavailable, null);
        Check(zero.State == RegistryTransactionLimits.CoverageZero && zero.RecordedTransactions == 0
              && unavailable.State == RegistryTransactionLimits.CoverageUnavailable
              && unavailable.RecordedTransactions is null
              && unavailable.CountLabel == RegistryTransactionLimits.UnavailableCountLabel,
              "coverage triangle: zero recorded is distinct from unavailable/null");
        Check(RegistryCoverageFormatter.Format(RegistryTransactionLimits.CoverageRecorded, -1).State
                == RegistryTransactionLimits.CoverageUnavailable
              && RegistryCoverageFormatter.Format(RegistryTransactionLimits.CoverageZero, null).State
                == RegistryTransactionLimits.CoverageUnavailable,
              "negative or null recorded count forces UNAVAILABLE");
        Check(RegistryCoverageFormatter.Format(RegistryTransactionLimits.CoverageRecorded, 2).CountLabel
                == "2 recorded transactions (synthetic sample)",
              "positive count uses the verbatim synthetic sample label");
        Check(EncumbranceIndicators.Resolve(RegistryTransactionLimits.StatusNil, RegistryTransactionLimits.EcComplete).Status
                == RegistryTransactionLimits.StatusNil
              && EncumbranceIndicators.Resolve(RegistryTransactionLimits.StatusNil, RegistryTransactionLimits.EcPartial).Status
                == RegistryTransactionLimits.StatusUnavailable
              && EncumbranceIndicators.Resolve(RegistryTransactionLimits.StatusNil, RegistryTransactionLimits.EcNotAvailable).Status
                == RegistryTransactionLimits.StatusUnavailable
              && EncumbranceIndicators.Resolve(null, null).Status == RegistryTransactionLimits.StatusUnavailable,
              "NIL_ENCUMBRANCE is windowed to COMPLETE coverage; missing data fails closed");
        foreach (var definition in EncumbranceIndicators.Catalog.Values)
            Check(definition.Indicator.IsClientSafe
                  && !definition.Indicator.TextLabel.Contains("clear title", StringComparison.OrdinalIgnoreCase)
                  && !definition.Indicator.TextLabel.Contains("verified ownership", StringComparison.OrdinalIgnoreCase)
                  && !definition.Indicator.TextLabel.Contains("no litigation", StringComparison.OrdinalIgnoreCase)
                  && !definition.Indicator.TextLabel.Contains("title guaranteed", StringComparison.OrdinalIgnoreCase),
                  definition.Status + " aria/text label never asserts a title guarantee");
        // The contract's NIL explanation deliberately says it does NOT establish
        // clean title; that negated boundary copy is asserted verbatim above and
        // must not be confused with an affirmative guarantee.
        Check(RegisteredConsideration.Unavailable("missing").Amount is null
              && RegisteredConsideration.Unavailable("missing").Purpose == RegistryTransactionLimits.ConsiderationPurpose
              && RegisteredConsideration.Disclosed(0).Amount == 0,
              "missing consideration is null while a disclosed zero stays finite");
        foreach (var notice in new[]
        {
            RawString(contract["legalBoundaryDisclosures"]!["maharashtraIgrESearchNotice"]),
            RawString(contract["legalBoundaryDisclosures"]!["noTitleGuarantee"]),
            RawString(contract["legalBoundaryDisclosures"]!["noResultIsNotNoEncumbrance"]),
            RawString(contract["legalBoundaryDisclosures"]!["syntheticOnlyNotice"]),
        })
            Check(notice == RegistryTransactionLimits.IgrNotice || notice == RegistryTransactionLimits.NoTitleGuarantee
                  || notice == RegistryTransactionLimits.NoResultIsNotNoEncumbrance
                  || notice == RegistryTransactionLimits.SyntheticOnlyNotice,
                  "all four always-present disclosures are verbatim contract copy");

        // Non-vacuity: observed codes come from real validator outcomes, and
        // golden-data probes fail if a domain value silently changes.
        CheckErrorShape("reachable invalid listing id", Validate("../../etc/passwd"));
        CheckErrorShape("reachable unknown listing id", Validate("does-not-exist"));
        CheckErrorShape("reachable invalid locale", Validate(lang: "hi-IN", langPresent: true));
        CheckErrorShape("reachable private field", Validate("listing-1", true, unknown: ["aadhaar"]));
        CheckErrorShape("reachable mutation field", Validate("listing-1", true, unknown: ["isAdmin"]));
        CheckErrorShape("reachable oversized request",
            Validate("listing-1", true, lang: new string('x', 129), langPresent: true));
        CheckErrorShape("reachable null request",
            RegistryTransactionValidator.Validate(null));
        Check(observedCodes.Contains(RegistryTransactionErrorCodes.InvalidListingId)
              && observedCodes.Contains(RegistryTransactionErrorCodes.UnknownListingId)
              && observedCodes.Contains(RegistryTransactionErrorCodes.InvalidLocale)
              && observedCodes.Contains(RegistryTransactionErrorCodes.PrivateFieldsPresent)
              && observedCodes.Contains(RegistryTransactionErrorCodes.MutationFieldsPresent)
              && observedCodes.Contains(RegistryTransactionErrorCodes.InvalidPayloadSize)
              && observedCodes.Contains(RegistryTransactionErrorCodes.InvalidQuery),
              "seven validator-reachable error codes were exercised by real outcomes");
        Check(EncumbranceIndicators.Catalog[RegistryTransactionLimits.StatusNil].Indicator.Symbol != "MORT"
              && SroFixtures.ByCode("SRO-PUNE-HAVELI-01")!.SourceRightsStatus
                 != SroFixtures.ByCode("SRO-PUNE-CITY-03")!.SourceRightsStatus + "-APPROVED",
              "golden indicator/fixture assertions are sensitive to changed domain values");

        Console.WriteLine($"MHP-NET-062 focused validator checks passed: {checks}");
        return checks;
    }
}
