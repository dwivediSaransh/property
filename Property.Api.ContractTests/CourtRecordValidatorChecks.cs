using System.Text.Json.Nodes;
using Property.Api.Application;
using Property.Api.Domain;

// Focused MHP-NET-072 checks: exercise the real pure domain types and validator
// against every accepted NET071 request/response example plus explicit positive,
// negative, hostile-payload, closed-envelope, locale-normalization, catalog and
// non-coercion cases. No HTTP endpoint, identity, persistence, provider or
// client cutover is exercised here (NET073 service, NET074 route and NET075
// parity are later slices).
public static class CourtRecordValidatorChecks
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
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName,
                "contracts", "api-preview",
                "COURT_RECORD_PREVIEW_CONTRACT.json")))
                dir = dir.Parent;
            repoRoot = dir?.FullName;
        }
        if (string.IsNullOrWhiteSpace(repoRoot))
            throw new InvalidOperationException("NET071 contract not found; set PROPERTY_REPO_ROOT");
        var contractPath = Path.Combine(repoRoot, "contracts", "api-preview",
            "COURT_RECORD_PREVIEW_CONTRACT.json");
        var contract = JsonNode.Parse(await File.ReadAllTextAsync(contractPath, cancellationToken))!.AsObject();

        static string? RawString(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;
        static bool? RawBool(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<bool>(out var flag) ? flag : null;
        static int? RawInt(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<int>(out var number) ? number : null;
        static string[] Strings(JsonNode? node) =>
            node!.AsArray().Select(item => item!.GetValue<string>()).ToArray();

        CourtRecordValidationResult Validate(
            string? listingId = "court-pune-civil-142", bool listingPresent = true,
            string? lang = null, bool langPresent = false,
            string? operation = null, params string[] unknown) =>
            CourtRecordValidator.Validate(new CourtRecordQueryRequest(
                listingId, listingPresent, lang, langPresent, operation, unknown));

        void CheckDenied(string label, CourtRecordValidationResult result, string expectedCode)
        {
            Check(!result.Valid && result.Query is null && result.Errors.Count > 0,
                  label + " returns only a denied envelope with no projection");
            foreach (var error in result.Errors)
            {
                Check(error.ClientSafe && error.Code == expectedCode
                      && CourtRecordErrorCodes.All.Contains(error.Code, StringComparer.Ordinal),
                      label + " uses the closed client-safe code " + expectedCode);
                Check(error.Message == CourtRecordErrorCodes.ClientMessages[error.Code],
                      label + " uses bounded client-safe message for " + error.Code);
                Check(new[] { CourtRecordLimits.FieldRequest, CourtRecordLimits.FieldListingId,
                              CourtRecordLimits.FieldLang }.Contains(error.Field, StringComparer.Ordinal),
                      label + " field label comes from the closed set");
                Check(!error.Message.Contains("Exception", StringComparison.OrdinalIgnoreCase)
                      && !error.Message.Contains("StackTrace", StringComparison.OrdinalIgnoreCase)
                      && !error.Message.Contains("property-api", StringComparison.OrdinalIgnoreCase)
                      && !error.Message.Contains('/') && !error.Message.Contains('\\')
                      && !error.Message.Contains('@') && !error.Message.Contains('<')
                      && !error.Message.Contains('>')
                      && !CourtRecordLimits.ForbiddenResponseFields.Contains(error.Field, StringComparer.Ordinal),
                      label + " error message and field carry no diagnostic or private detail");
            }
        }

        // Contract identity, boundary and closed vocabulary parity.
        Check(RawString(contract["contract"]) == CourtRecordLimits.Contract,
              "NET071 contract identity matches domain constant");
        Check(RawString(contract["story"]) == CourtRecordLimits.ContractStory,
              "contract story is the accepted predecessor MHP-NET-071");
        Check(RawBool(contract["languageNeutral"]) is true
              && RawBool(contract["boundary"]?["runtimeEndpointInThisSlice"]) is false
              && RawBool(contract["boundary"]?["provenanceOnly"]) is true,
              "contract is language-neutral, reserves no endpoint and stays provenance only");
        Check(RawBool(contract["boundary"]?["noCleanLitigationBadge"]) is true
              && RawBool(contract["boundary"]?["noLiveCourtSearchClaim"]) is true,
              "contract forbids a clean-litigation badge and live-court claims");
        Check(Strings(contract["locales"]!["supported"]).SequenceEqual(CourtRecordLimits.SupportedLocales),
              "supported locale set matches accepted contract");
        Check(Strings(contract["listingId"]!["allowedFixtureIds"])
                .SequenceEqual(CourtRecordLimits.AllowedFixtureIds),
              "closed listing fixture allow-list matches accepted contract");
        Check(RawString(contract["listingId"]!["pattern"]) == "^[A-Za-z0-9][A-Za-z0-9_-]{0,63}$"
              && RawInt(contract["listingId"]!["maxLength"]) == CourtRecordLimits.MaxListingIdLength,
              "listing-id pattern and length bound match contract");
        var contractCodes = Strings(contract["constraints"]!["errorCodes"])
            .OrderBy(code => code, StringComparer.Ordinal).ToArray();
        Check(CourtRecordErrorCodes.All.OrderBy(code => code, StringComparer.Ordinal)
                .SequenceEqual(contractCodes), "closed error code set matches contract");
        Check(CourtRecordErrorCodes.ClientMessages.Keys.OrderBy(key => key, StringComparer.Ordinal)
                .SequenceEqual(contractCodes), "every closed code has one bounded client-safe message");
        Check(Strings(contract["constraints"]!["pendingHumanGates"])
                .SequenceEqual(CourtRecordLimits.PendingHumanGates),
              "pending human gates match accepted contract");
        Check(contract["coverageStates"]!.AsObject().Select(item => item.Key)
                .OrderBy(key => key, StringComparer.Ordinal)
                .SequenceEqual(CourtRecordLimits.CoverageStates.OrderBy(key => key, StringComparer.Ordinal)),
              "coverage-state discriminator matches accepted contract");

        // Catalog parity: typed enums, closed wire codes and localized labels.
        var caseCatalog = contract["caseClassificationCatalog"]!.AsArray();
        Check(caseCatalog.Count == CourtCaseCatalog.All.Count
              && caseCatalog.Select(item => RawString(item!["code"]))
                  .SequenceEqual(CourtCaseCatalog.All.Select(item => item.Code)),
              "case-classification enum catalog matches contract codes");
        foreach (var item in caseCatalog)
        {
            var definition = CourtCaseCatalog.All.First(d => d.Code == RawString(item!["code"]));
            Check(RawString(item!["labelEn"]) == definition.LabelEn
                  && RawString(item!["labelMr"]) == definition.LabelMr
                  && CourtRecordWire.Code(definition.Type) == definition.Code,
                  "case classification label/wire parity for " + definition.Code);
        }
        var roleCatalog = contract["partyRoleCatalog"]!["roles"]!.AsArray();
        Check(roleCatalog.Count == PartyRoleCatalog.All.Count
              && roleCatalog.Select(item => RawString(item!["code"]))
                  .SequenceEqual(PartyRoleCatalog.All.Select(item => item.Code)),
              "anonymized party-role enum catalog matches contract codes");
        foreach (var item in roleCatalog)
        {
            var definition = PartyRoleCatalog.All.First(d => d.Code == RawString(item!["code"]));
            Check(RawString(item!["labelEn"]) == definition.LabelEn
                  && RawString(item!["labelMr"]) == definition.LabelMr
                  && CourtRecordWire.Code(definition.Role) == definition.Code,
                  "party-role label/wire parity for " + definition.Code);
        }
        Check(Strings(contract["partyRoleCatalog"]!["forbiddenFields"])
                .SequenceEqual(CourtRecordLimits.PrivateFields.Take(11)),
              "contract forbidden party fields are all in the closed private-field deny-list");
        var stayCatalog = contract["interimStayCatalog"]!.AsArray();
        Check(stayCatalog.Count == CourtRecordLimits.InterimStayCodes.Length
              && stayCatalog.Select(item => RawString(item!["code"]))
                  .SequenceEqual(CourtRecordLimits.InterimStayCodes),
              "interim-stay code catalog matches accepted contract");
        foreach (var item in stayCatalog)
        {
            var code = RawString(item!["code"])!;
            var definition = InterimStayCatalog.Catalog[code];
            Check(RawString(item["symbol"]) == definition.Indicator.Symbol
                  && RawString(item["shape"]) == definition.Indicator.Shape
                  && RawString(item["textLabel"]) == definition.Indicator.TextLabel
                  && RawString(item["ariaLabel"]) == definition.Indicator.AriaLabel
                  && RawBool(item["colorAlone"]) is false
                  && definition.Indicator.IsClientSafe,
                  "non-color stay indicator parity for " + code);
        }
        Check(InterimStayCatalog.Resolve(null).Code == CourtRecordLimits.StayUnavailable
              && InterimStayCatalog.Resolve("UNKNOWN_STAY").Code == CourtRecordLimits.StayUnavailable
              && InterimStayCatalog.Resolve(CourtRecordLimits.StayActive).Flag == InterimStayFlag.ActiveStay,
              "unknown or absent stay code fails closed to STAY_STATUS_UNAVAILABLE");
        Check(RawString(contract["interimStayNotice"]) == CourtRecordLimits.InterimStayNotice,
              "interim-stay procedural notice matches contract");

        // Scope-limit and no-clean-litigation-badge parity.
        var badge = contract["exactExamples"]!.AsArray()
            .Select(item => item!["payload"]?["noCleanLitigationBadge"])
            .FirstOrDefault(node => node is not null)!.AsObject();
        Check(RawString(badge["symbol"]) == CourtScopeLimits.NoCleanLitigationBadge.Symbol
              && RawString(badge["shape"]) == CourtScopeLimits.NoCleanLitigationBadge.Shape
              && RawString(badge["textLabel"]) == CourtScopeLimits.NoCleanLitigationBadge.TextLabel
              && RawString(badge["ariaLabel"]) == CourtScopeLimits.NoCleanLitigationBadge.AriaLabel
              && RawBool(badge["colorAlone"]) is false
              && CourtScopeLimits.NoCleanLitigationBadge.IsClientSafe,
              "no-clean-litigation badge is non-color and matches the contract");
        Check(Strings(contract["tribunalScopeLimits"]!["indexedTribunals"])
                .SequenceEqual(CourtScopeLimits.Tribunals.IndexedTribunals)
              && Strings(contract["tribunalScopeLimits"]!["unindexedTribunals"])
                .SequenceEqual(CourtScopeLimits.Tribunals.UnindexedTribunals),
              "indexed/unindexed tribunal scope matches contract (DRT stays unindexed)");
        Check(Strings(contract["jurisdictionScopeLimits"]!["coveredJurisdictions"])
                .SequenceEqual(CourtScopeLimits.Jurisdictions.CoveredJurisdictions)
              && Strings(contract["jurisdictionScopeLimits"]!["excludedJurisdictions"])
                .SequenceEqual(CourtScopeLimits.Jurisdictions.ExcludedJurisdictions),
              "covered/excluded jurisdiction scope matches contract");
        Check(RawString(contract["dateScopeLimits"]!["coveredDateWindow"])
                == CourtScopeLimits.Dates.CoveredDateWindow
              && Strings(contract["dateScopeLimits"]!["excludedDateBoundaries"])
                .SequenceEqual(CourtScopeLimits.Dates.ExcludedDateBoundaries),
              "covered date window and exclusions match contract");

        // Legal disclosures are transcribed verbatim, never softened.
        var disclosures = contract["legalBoundaryDisclosures"]!.AsObject();
        (string Key, string Value)[] notices =
        [
            ("zeroMatchesNotice", CourtRecordLimits.ZeroMatchesNotice),
            ("courtNonClearanceNotice", CourtRecordLimits.CourtNonClearanceNotice),
            ("noCleanLitigationBadgeNotice", CourtRecordLimits.NoCleanLitigationBadgeNotice),
            ("nonExhaustiveScopeNotice", CourtRecordLimits.NonExhaustiveScopeNotice),
            ("legalAdviceNotice", CourtRecordLimits.LegalAdviceNotice),
            ("privacyNotice", CourtRecordLimits.PrivacyNotice),
            ("entitlementNotice", CourtRecordLimits.EntitlementNotice),
            ("unavailableNotice", CourtRecordLimits.UnavailableNotice),
            ("syntheticOnlyNotice", CourtRecordLimits.SyntheticOnlyNotice),
            ("provenanceOnlyNotice", CourtRecordLimits.ProvenanceOnlyNotice),
            ("marathiDraftNotice", CourtRecordLimits.MarathiDraftNotice),
        ];
        foreach (var (key, value) in notices)
            Check(RawString(disclosures[key]) == value, "legal disclosure parity for " + key);

        // CNR shape and filing-year suffix semantics are synthetic only.
        var cnrExample = RawString(contract["cnrShape"]!["example"])!;
        var cnrPattern = RawString(contract["cnrShape"]!["pattern"])!;
        Check(cnrExample.Length == CourtRecordLimits.CnrLength
              && cnrPattern == CourtRecordLimits.CnrPattern
              && System.Text.RegularExpressions.Regex.IsMatch(cnrExample, cnrPattern)
              && cnrExample.EndsWith("2024", StringComparison.Ordinal),
              "CNR example matches closed synthetic shape and filing-year suffix");
        Check(RawBool(contract["cnrShape"]!["syntheticOnly"]) is true,
              "CNR fixture is synthetic only, with no official schema claim");

        bool ContainsForbiddenKey(JsonNode? node)
        {
            if (node is JsonObject obj)
                return obj.Any(item => CourtRecordLimits.ForbiddenResponseFields
                           .Contains(item.Key, StringComparer.Ordinal)
                       || ContainsForbiddenKey(item.Value));
            if (node is JsonArray arr)
                return arr.Any(ContainsForbiddenKey);
            return false;
        }

        // Every accepted exact example is exercised against real code.
        CourtRecordValidationResult ValidateQuery(JsonObject query)
        {
            string? listingId = null, lang = null;
            bool listingPresent = false, langPresent = false;
            var unknown = new List<string>();
            foreach (var item in query)
            {
                switch (item.Key)
                {
                    case "listingId":
                        listingPresent = true;
                        listingId = RawString(item.Value); // non-string -> null
                        break;
                    case "lang":
                        langPresent = true;
                        lang = RawString(item.Value);
                        break;
                    default:
                        unknown.Add(item.Key);
                        break;
                }
            }
            return CourtRecordValidator.Validate(new CourtRecordQueryRequest(
                listingId, listingPresent, lang, langPresent, null, unknown));
        }

        foreach (var example in contract["exactExamples"]!.AsArray())
        {
            var id = RawString(example!["id"])!;
            var direction = RawString(example["direction"]);
            var payload = example["payload"]!.AsObject();
            var expect = example["expect"]!.AsObject();
            if (direction == "request")
            {
                var result = ValidateQuery(payload["query"]!.AsObject());
                if (RawBool(expect["valid"]) is true)
                {
                    Check(result.Valid && result.Query is not null && result.Errors.Count == 0,
                          id + " accepted by the real validator");
                    Check(result.Query!.Provenance.NotLive
                          && !result.Query.Provenance.SourceRightsApproved
                          && result.Query.Provenance.Kind == CourtRecordLimits.SyntheticProvenanceKind,
                          id + " accepted query carries synthetic provenance only");
                }
                else
                {
                    var expectedCode = RawString(expect["errorCode"])!;
                    CheckDenied(id, result, expectedCode);
                    var echoed = result.Errors.Any(error => payload["query"]!.AsObject()
                        .Select(item => RawString(item.Value))
                        .Any(value => value is not null && value.Length >= 4
                                  && error.Message.Contains(value, StringComparison.Ordinal)));
                    Check(!echoed, id + " denies without echoing any supplied value");
                }
            }
            else if (direction == "response")
            {
                Check(!ContainsForbiddenKey(payload),
                      id + " response contains no private field at any depth");
                if (payload["coverage"] is JsonObject coverage)
                {
                    var records = payload["records"]!.AsArray();
                    var state = RawString(coverage["state"])!;
                    var locale = RawString(payload["locale"]);
                    var formatted = state switch
                    {
                        CourtRecordLimits.CoverageRecorded => CourtCoverageFormatter.Format(
                            CourtCoverageState.RecordedMatches, records.Count, locale),
                        CourtRecordLimits.CoverageZero => CourtCoverageFormatter.Format(
                            CourtCoverageState.ZeroMatches, records.Count, locale),
                        _ => CourtCoverageFormatter.Format(CourtCoverageState.Unavailable, null, locale),
                    };
                    Check(formatted.State == state
                          && formatted.CountLabel == RawString(coverage["countLabel"])
                          && formatted.Notice == RawString(coverage["notice"]),
                          id + " coverage label/notice matches domain formatter");
                    if (state == CourtRecordLimits.CoverageZero || state == CourtRecordLimits.CoverageUnavailable)
                        Check(records.Count == 0, id + " zero/unavailable projection has an empty record list");
                }
                else if (payload["tribunalScope"] is JsonObject scope)
                {
                    Check(Strings(scope["indexedTribunals"])
                            .SequenceEqual(CourtScopeLimits.Tribunals.IndexedTribunals)
                          && Strings(scope["unindexedTribunals"])
                            .SequenceEqual(CourtScopeLimits.Tribunals.UnindexedTribunals),
                          id + " tribunal scope matches the closed domain vocabulary");
                    Check(RawString(payload["noCleanLitigationBadge"]?["textLabel"])
                            == CourtScopeLimits.NoCleanLitigationBadge.TextLabel,
                          id + " carries the mandatory no-clean-litigation badge");
                }
            }
        }

        // Explicit positive cases beyond the contract examples.
        var accepted = Validate();
        Check(accepted.Valid && accepted.Query!.Locale == CourtRecordLimits.LocaleEnglish
              && accepted.Query.Operation == CourtRecordLimits.OperationRecords
              && accepted.Query.ListingId == "court-pune-civil-142",
              "absent lang defaults to en and listing id is echoed only after validation");
        Check(Validate(operation: CourtRecordLimits.OperationTribunals).Valid,
              "GET_COURT_TRIBUNALS is an accepted operation");
        foreach (var tag in new[] { "en-IN", "en_IN", "EN" })
            Check(Validate(lang: tag, langPresent: true).Query?.Locale == CourtRecordLimits.LocaleEnglish,
                  "locale " + tag + " normalizes to en");
        foreach (var tag in new[] { "mr", "mr-IN", "mr_IN", "MR" })
            Check(Validate(lang: tag, langPresent: true).Query?.Locale == CourtRecordLimits.LocaleMarathi,
                  "locale " + tag + " normalizes to mr");
        foreach (var benign in new[] { "foo", "x-client-platform", "includeHistory" })
            Check(Validate(unknown: [benign]).Valid,
                  "truly unknown query key is ignored without echo: " + benign);

        // Explicit negative / hostile cases.
        CheckDenied("null request denied", CourtRecordValidator.Validate(null),
                    CourtRecordErrorCodes.InvalidQuery);
        foreach (var raw in new string?[] { null, "", "   ", "-court", ".court", "court/x", "court\\x",
                    "court%2fx", "'; DROP TABLE--", "<script>alert(1)</script>", "a\0b", "a\u0001b",
                    new string('a', CourtRecordLimits.MaxListingIdLength + 1) })
        {
            CheckDenied("hostile/malformed listing id denied: " + (raw ?? "<null>"),
                        Validate(listingId: raw), CourtRecordErrorCodes.InvalidListingId);
        }
        CheckDenied("unknown well-formed listing id denied",
                    Validate(listingId: "court-not-in-fixtures"), CourtRecordErrorCodes.UnknownListingId);
        foreach (var tag in new[] { "hi-IN", "hi_IN", "fr", "de-DE", "", " ", "en-IN-IN-IN", "en!" })
            CheckDenied("unsupported locale denied: " + tag,
                        Validate(lang: tag, langPresent: true), CourtRecordErrorCodes.InvalidLocale);
        foreach (var key in new[] { "partyName", "aadhaar", "advocateName", "casePdf", "contactPhone" })
        {
            var result = Validate(unknown: [key, "A Supplied Person"]);
            CheckDenied("private field denied: " + key, result, CourtRecordErrorCodes.PrivateFieldsPresent);
            Check(result.Errors.All(error => !error.Message.Contains("A Supplied Person", StringComparison.Ordinal)),
                  "private field denial never echoes the supplied identity: " + key);
        }
        foreach (var key in new[] { "clearTitle", "litigationFree", "verifiedOwnership", "grantEntitlement" })
            CheckDenied("mutation field denied: " + key, Validate(unknown: [key]),
                        CourtRecordErrorCodes.MutationFieldsPresent);
        foreach (var key in CourtRecordLimits.SourceRightsAssertionFields)
            CheckDenied("source-rights assertion denied: " + key, Validate(unknown: [key, "true"]),
                        CourtRecordErrorCodes.SourceRightsDenied);
        CheckDenied("unsupported operation denied", Validate(operation: "POST_COURT_RECORDS"),
                    CourtRecordErrorCodes.InvalidQuery);
        CheckDenied("oversized lang denied",
                    Validate(lang: new string('e', CourtRecordLimits.MaxTextLength + 1), langPresent: true),
                    CourtRecordErrorCodes.InvalidPayloadSize);
        CheckDenied("oversized unknown-field count denied",
                    Validate(unknown: Enumerable.Range(0, CourtRecordLimits.MaxUnknownFields + 1)
                        .Select(index => "f" + index).ToArray()),
                    CourtRecordErrorCodes.InvalidPayloadSize);
        CheckDenied("oversized unknown key denied",
                    Validate(unknown: [new string('k', CourtRecordLimits.MaxTextLength + 1)]),
                    CourtRecordErrorCodes.InvalidPayloadSize);

        // Non-coercion: unavailable never becomes zero or a clean result.
        var unavailable = CourtCoverageFormatter.Format(CourtCoverageState.Unavailable, 0);
        Check(unavailable.State == CourtRecordLimits.CoverageUnavailable
              && unavailable.Notice == CourtRecordLimits.UnavailableNotice
              || unavailable.Notice == CourtRecordLimits.UnavailableQueryNotice,
              "UNAVAILABLE is never rendered as zero matches or clean litigation");
        Check(CourtCoverageFormatter.Format(CourtCoverageState.ZeroMatches, 0).Notice
              == CourtRecordLimits.ZeroQueryNotice,
              "ZERO_MATCHES always carries the mandatory non-clearance notice");
        Check(CourtCoverageFormatter.Format(CourtCoverageState.RecordedMatches, null).State
              == CourtRecordLimits.CoverageUnavailable,
              "a missing recorded count fails closed to UNAVAILABLE");

        // No domain record exposes a forbidden private field.
        var forbidden = new HashSet<string>(CourtRecordLimits.ForbiddenResponseFields, StringComparer.Ordinal);
        Check(typeof(CourtRecordEntry).GetProperties().All(property => !forbidden.Contains(property.Name))
              && typeof(CourtFixture).GetProperties().All(property => !forbidden.Contains(property.Name)),
              "domain projection types expose no forbidden private field");

        return checks;
    }
}
