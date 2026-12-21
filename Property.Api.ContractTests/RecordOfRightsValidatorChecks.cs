using System.Text.Json.Nodes;
using Property.Api.Application;
using Property.Api.Domain;

// Focused MHP-NET-067 checks: exercise the real pure domain types and validator
// against every accepted NET066 request example plus explicit positive,
// negative, hostile-payload, closed-envelope, locale-normalization and exact
// area-arithmetic cases. No HTTP endpoint, identity, persistence, provider or
// client cutover is exercised here (NET068 service, NET069 route and NET070
// parity are later slices).
public static class RecordOfRightsValidatorChecks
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
                "RECORD_OF_RIGHTS_PREVIEW_CONTRACT.json")))
                dir = dir.Parent;
            repoRoot = dir?.FullName;
        }
        if (string.IsNullOrWhiteSpace(repoRoot))
            throw new InvalidOperationException("NET066 contract not found; set PROPERTY_REPO_ROOT");
        var contractPath = Path.Combine(repoRoot, "contracts", "api-preview",
            "RECORD_OF_RIGHTS_PREVIEW_CONTRACT.json");
        var contract = JsonNode.Parse(await File.ReadAllTextAsync(contractPath, cancellationToken))!.AsObject();

        static string? RawString(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;
        static bool? RawBool(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<bool>(out var flag) ? flag : null;
        static string[] Strings(JsonNode? node) =>
            node!.AsArray().Select(item => item!.GetValue<string>()).ToArray();

        var allowedQueryKeys = new[] { "listingId", "lang", "includeHistory" };

        RecordOfRightsValidationResult Validate(
            string? listingId = "ror-pune-haveli-142", bool listingPresent = true,
            string? lang = null, bool langPresent = false,
            string? includeHistory = null, bool includePresent = false, bool includeIsString = false,
            string? operation = null, params string[] unknown) =>
            RecordOfRightsValidator.Validate(new RecordOfRightsQueryRequest(
                listingId, listingPresent, lang, langPresent, includeHistory,
                includePresent, includeIsString, operation, unknown));

        void CheckDenied(string label, RecordOfRightsValidationResult result, string expectedCode)
        {
            Check(!result.Valid && result.Query is null && result.Errors.Count > 0,
                  label + " returns only a denied envelope with no projection");
            foreach (var error in result.Errors)
            {
                Check(error.ClientSafe && error.Code == expectedCode
                      && RecordOfRightsErrorCodes.All.Contains(error.Code, StringComparer.Ordinal),
                      label + " uses the closed client-safe code " + expectedCode);
                Check(error.Message == RecordOfRightsErrorCodes.ClientMessages[error.Code],
                      label + " uses bounded client-safe message for " + error.Code);
                Check(new[] { RecordOfRightsLimits.FieldRequest, RecordOfRightsLimits.FieldListingId,
                              RecordOfRightsLimits.FieldLang, RecordOfRightsLimits.FieldIncludeHistory,
                              RecordOfRightsLimits.FieldOperation }.Contains(error.Field, StringComparer.Ordinal),
                      label + " field label comes from the closed set");
                Check(!error.Message.Contains("Exception", StringComparison.OrdinalIgnoreCase)
                      && !error.Message.Contains("StackTrace", StringComparison.OrdinalIgnoreCase)
                      && !error.Message.Contains("property-api", StringComparison.OrdinalIgnoreCase)
                      && !error.Message.Contains('/') && !error.Message.Contains('\\')
                      && !error.Message.Contains('@') && !error.Message.Contains('<')
                      && !error.Message.Contains('>')
                      && !RecordOfRightsLimits.ForbiddenResponseFields.Contains(error.Field, StringComparer.Ordinal),
                      label + " error message and field carry no diagnostic or private detail");
            }
        }

        // Contract identity, boundary and closed vocabulary parity.
        Check(RawString(contract["contract"]) == RecordOfRightsLimits.Contract,
              "NET066 contract identity matches domain constant");
        Check(RawString(contract["story"]) == RecordOfRightsLimits.ContractStory,
              "contract story is the accepted predecessor MHP-NET-066");
        Check(RawBool(contract["languageNeutral"]) is true
              && RawBool(contract["boundary"]?["runtimeEndpointInThisSlice"]) is false
              && RawBool(contract["boundary"]?["provenanceOnly"]) is true,
              "contract is language-neutral, reserves no endpoint and stays provenance only");
        Check(Strings(contract["locales"]!["supported"]).SequenceEqual(RecordOfRightsLimits.SupportedLocales),
              "supported locale set matches accepted contract");
        Check(Strings(contract["listingId"]!["allowedFixtureIds"])
                .SequenceEqual(RecordOfRightsLimits.AllowedFixtureIds),
              "closed listing fixture allow-list matches accepted contract");
        var contractCodes = Strings(contract["constraints"]!["errorCodes"])
            .OrderBy(code => code, StringComparer.Ordinal).ToArray();
        Check(RecordOfRightsErrorCodes.All.OrderBy(code => code, StringComparer.Ordinal)
                .SequenceEqual(contractCodes), "closed error code set matches contract");
        Check(RecordOfRightsErrorCodes.ClientMessages.Keys.OrderBy(key => key, StringComparer.Ordinal)
                .SequenceEqual(contractCodes), "every closed code has one bounded client-safe message");
        Check(Strings(contract["constraints"]!["pendingHumanGates"])
                .SequenceEqual(RecordOfRightsLimits.PendingHumanGates),
              "pending human gates match accepted contract");
        Check(contract["occupantRolesCatalog"]!["roles"]!
                .AsArray().Select(role => role!["code"]!.GetValue<string>()).ToArray()
                .SequenceEqual(RecordOfRightsLimits.OccupantRoles),
              "anonymized occupant role codes match catalog");
        Check(contract["mutationStatusCatalog"]!
                .AsArray().Select(status => status!["code"]!.GetValue<string>()).ToArray()
                .SequenceEqual(RecordOfRightsLimits.MutationStatuses),
              "closed mutation status codes match catalog");
        Check(Strings(contract["areaUnits"]!["supported"])
                .SequenceEqual(new[] { "Guntha", "SqFt", "Acre", "Hectare" }),
              "supported area units match accepted LOCALE contract vocabulary");
        Check(RawString(contract["areaUnits"]!["canonicalBaseUnit"]) == "SqFt"
              && contract["areaUnits"]!["exactIntegerConversions"]!["Guntha_to_SqFt"]!.GetValue<int>()
                  == RecordOfRightsLimits.SqFtPerGuntha
              && contract["areaUnits"]!["exactIntegerConversions"]!["Acre_to_Guntha"]!.GetValue<int>()
                  == RecordOfRightsLimits.GunthaPerAcre
              && contract["areaUnits"]!["exactIntegerConversions"]!["Acre_to_SqFt"]!.GetValue<int>()
                  == RecordOfRightsLimits.SqFtPerAcre,
              "exact integer Guntha/SqFt/Acre conversions reused without IEEE-754");

        // Domain catalog/client-safe invariants.
        Check(OccupantRolesCatalog.All.Count == RecordOfRightsLimits.OccupantRoles.Length
              && OccupantRolesCatalog.All.All(role =>
                  RecordOfRightsLimits.OccupantRoles.Contains(role.Code, StringComparer.Ordinal)),
              "occupant role catalog is closed and emits role codes only");
        Check(OccupantRolesCatalog.Label(RecordOfRightsLimits.OccupantClassOne, "mr")
              == "भोगवटदार वर्ग-१"
              && OccupantRolesCatalog.Label("not-a-role", "en")
                  == OccupantRolesCatalog.Label(null, "en")
              && OccupantRolesCatalog.Label(null, "en") == "Tenure unassessed",
              "occupant role label localizes and unknown codes fail closed to unassessed");
        Check(MutationStatusCatalog.Resolve(null).Code == RecordOfRightsLimits.MutationUnavailable
              && MutationStatusCatalog.Resolve("FORGED_CERTIFIED").Code
                  == RecordOfRightsLimits.MutationUnavailable,
              "unknown mutation status fails closed to UNAVAILABLE");
        Check(MutationStatusCatalog.Resolve(RecordOfRightsLimits.MutationPencilObjection).Code
                  == RecordOfRightsLimits.MutationPencilObjection
              && MutationStatusCatalog.Resolve(RecordOfRightsLimits.MutationUncertified).Code
                  == RecordOfRightsLimits.MutationUncertified,
              "pencil objection and uncertified entries are never promoted to certified");
        Check(MutationStatusCatalog.Catalog.Values.All(definition =>
                  definition.Indicator.IsClientSafe && !definition.Indicator.ColorAlone),
              "all non-color status indicators are client-safe and never color-alone");
        Check(RecordOfRightsProvenance.Synthetic() is
              { Kind: "SYNTHETIC_LOCAL_PREVIEW", NotLive: true, SourceRightsApproved: false },
              "provenance is synthetic, not live and never source-rights approved");

        // Exact area arithmetic, no false zero and no float intermediates.
        var measured = RorFixtures.All.Where(item => item.Guntha is not null).ToArray();
        Check(measured.Length == 3, "three measured Pune/PCMC RoR fixtures are present");
        foreach (var fixture in measured)
        {
            var area = fixture.CultivableArea;
            Check(area.Guntha == fixture.Guntha
                  && area.SqFt == (long)fixture.Guntha!.Value * RecordOfRightsLimits.SqFtPerGuntha
                  && area.SqFt == fixture.SqFt
                  && area.AcreNumerator == fixture.AcreNumerator
                  && area.AcreDenominator == RecordOfRightsLimits.GunthaPerAcre
                  && area.AcreDenominator == fixture.AcreDenominator
                  && area.UnitSource == RecordOfRightsLimits.AreaUnitSource,
                  fixture.ListingId + " cultivable area agrees across guntha, sqFt and acre");
        }
        var haveli = RorFixtures.ByListingId("ror-pune-haveli-142")!;
        Check(haveli.Guntha == 12 && haveli.CultivableArea.SqFt == 13068
              && haveli.CultivableArea.AcreNumerator == 12
              && haveli.CultivableArea.AcreDenominator == 40
              && haveli.CultivableArea.AcreAsDecimal == 0.3m,
              "golden ror-area-conversion: 12 guntha = 13068 sqFt = 12/40 acre exactly");
        var unindexed = RorFixtures.ByListingId("ror-pcmc-purandar-unindexed")!;
        Check(unindexed.CultivableArea.IsUnavailable
              && unindexed.CultivableArea.SqFt is null
              && unindexed.CultivableArea.AcreNumerator is null
              && unindexed.CultivableArea.AcreAsDecimal is null,
              "unindexed cultivable area is null, never a false zero");
        Check(CultivableArea.FromGuntha(-5).IsUnavailable
              && CultivableArea.FromGuntha(null).SqFt is null,
              "negative and missing guntha both force all-null area fields");
        var mulshi = RorFixtures.ByListingId("ror-pcmc-mulshi-88")!;
        Check(mulshi.ExtractState == RecordOfRightsLimits.ExtractUnavailable
              && mulshi.ExtractDate is null && mulshi.AakarAssessmentInr is null
              && mulshi.ExtractDateNotice == RecordOfRightsLimits.MissingExtractDateNotice,
              "golden ror-unavailable-not-zero: missing date and Aakar stay null");
        var maval = RorFixtures.ByListingId("ror-pune-maval-205")!;
        Check(maval.MutationEntries[0].Status == RecordOfRightsLimits.MutationPencilObjection
              && MutationStatusCatalog.Resolve(maval.MutationEntries[0].Status).Code
                  == RecordOfRightsLimits.MutationPencilObjection,
              "golden ror-objection-not-certified: s.150 pencil entry stays objection status");

        // Recursive identity walk over the accepted contract fixtures and catalog.
        void WalkForbidden(JsonNode? node, string label, string id)
        {
            switch (node)
            {
                case JsonObject obj:
                    foreach (var pair in obj)
                    {
                        Check(!RecordOfRightsLimits.ForbiddenResponseFields.Contains(pair.Key, StringComparer.Ordinal),
                              id + " no forbidden identity field at any depth: " + pair.Key + " in " + label);
                        WalkForbidden(pair.Value, label + "." + pair.Key, id);
                    }
                    break;
                case JsonArray array:
                    for (var index = 0; index < array.Count; index++)
                        WalkForbidden(array[index], label + "[" + index + "]", id);
                    break;
            }
        }
        foreach (var fixture in contract["rorFixtures"]!.AsArray())
        {
            var id = fixture!["listingId"]!.GetValue<string>();
            WalkForbidden(fixture, "rorFixtures", id);
        }

        // Legal boundary disclosures are always present and carried in intent.
        var disclosures = contract["legalBoundaryDisclosures"]!.AsObject();
        Check(disclosures.Count == 10
              && RawBool(disclosures["alwaysPresent"]) is true
              && RawString(disclosures["noCleanTitleGuarantee"])!.Contains("neither creates nor extinguishes title")
              && RawString(disclosures["maharashtraLandRevenueCodeNotice"])!.Contains("fiscal land-revenue records")
              && RawString(disclosures["syntheticOnlyNotice"])!.Contains("synthetic fixtures"),
              "all nine disclosure notices plus alwaysPresent are in the accepted contract");
        Check(RecordOfRightsLimits.NoCleanTitleGuarantee.Contains("neither creates nor extinguishes title")
              && RecordOfRightsLimits.FiscalLiabilityNotice.Contains("not a market value")
              && RecordOfRightsLimits.SurveyBoundaryNotice.Contains("synthetic")
              && RecordOfRightsLimits.AnonymizationNotice.Contains("DPDP Act 2023")
              && RecordOfRightsLimits.UnavailableNotice.Contains("fail closed to UNAVAILABLE")
              && RecordOfRightsLimits.ProvenanceOnlyNotice.Contains("provenance only"),
              "domain carries MLRC, fiscal, no-title, survey, anonymization, unavailable and provenance notices");

        // Every accepted NET066 request example goes through the real validator.
        var observedCodes = new HashSet<string>(StringComparer.Ordinal);
        int requestExamples = 0;
        foreach (var example in contract["exactExamples"]!.AsArray())
        {
            var item = example!.AsObject();
            if (RawString(item["direction"]) != "request") continue;
            requestExamples++;
            var id = RawString(item["id"])!;
            var expect = item["expect"]!.AsObject();
            var payload = item["payload"]!.AsObject();
            var query = payload["query"]!.AsObject();

            var listingId = RawString(query["listingId"]);
            var lang = RawString(query["lang"]);
            var listingPresent = query.ContainsKey("listingId");
            var langPresent = query.ContainsKey("lang");
            var includePresent = query.ContainsKey("includeHistory");
            var includeNode = query["includeHistory"];
            var includeIsString = includePresent && includeNode is JsonValue sv
                && sv.TryGetValue<string>(out _);
            var includeRaw = includeIsString ? RawString(includeNode)
                : RawBool(includeNode) is bool flag ? (flag ? "true" : "false") : null;
            var unknown = query.Select(pair => pair.Key)
                .Where(key => !allowedQueryKeys.Contains(key, StringComparer.Ordinal)).ToArray();

            var result = RecordOfRightsValidator.Validate(new RecordOfRightsQueryRequest(
                listingId, listingPresent, lang, langPresent, includeRaw,
                includePresent, includeIsString, null, unknown));

            if (RawBool(expect["valid"]) is true)
            {
                Check(result.Valid && result.Query is not null && result.Errors.Count == 0,
                      id + " accepted request example validates");
                Check(result.Query!.ListingId == listingId
                      && result.Query.Provenance.SourceRightsApproved is false,
                      id + " accepted query echoes only the validated id with synthetic provenance");
            }
            else
            {
                var code = RawString(expect["code"])!;
                CheckDenied(id, result, code);
                observedCodes.Add(code);
                foreach (var value in query.Select(pair => RawString(pair.Value))
                             .Where(value => !string.IsNullOrEmpty(value)))
                {
                    // Two-letter locale codes and boolean literals occur inside
                    // ordinary bounded copy; only distinctive rejected values
                    // are meaningful echo probes.
                    if (value!.Length < 4 || value is "true" or "false") continue;
                    Check(!result.Errors[0].Message.Contains(value, StringComparison.Ordinal),
                          id + " denied envelope does not echo rejected input");
                }
            }
        }
        Check(requestExamples == 9, "all nine accepted NET066 request examples were exercised");
        Check(observedCodes.Contains(RecordOfRightsErrorCodes.InvalidListingId)
              && observedCodes.Contains(RecordOfRightsErrorCodes.InvalidLocale)
              && observedCodes.Contains(RecordOfRightsErrorCodes.UnknownListingId)
              && observedCodes.Contains(RecordOfRightsErrorCodes.PrivateFieldsPresent)
              && observedCodes.Contains(RecordOfRightsErrorCodes.InvalidQuery),
              "hostile id, locale, unknown id, private field and wrong-type examples all denied");

        // Positive success cases: every allow-listed fixture, both locales.
        foreach (var fixture in RorFixtures.All)
        {
            foreach (var locale in new[] { "en", "mr", null })
            {
                var result = locale is null
                    ? Validate(fixture.ListingId)
                    : Validate(fixture.ListingId, true, locale, true);
                Check(result.Valid && result.Query!.ListingId == fixture.ListingId
                      && result.Query.Locale == (locale ?? "en"),
                      fixture.ListingId + " accepted with locale " + (locale ?? "default"));
            }
        }

        // Locale normalization: primary subtag only; hi-IN stays out of scope.
        Check(Validate("ror-pune-haveli-142", true, "en-IN", true).Query!.Locale == "en"
              && Validate("ror-pune-haveli-142", true, "en_IN", true).Query!.Locale == "en",
              "en-IN and en_IN normalize to en");
        Check(Validate("ror-pune-haveli-142", true, "mr-IN", true).Query!.Locale == "mr"
              && Validate("ror-pune-haveli-142", true, "mr_IN", true).Query!.Locale == "mr",
              "mr-IN and mr_IN normalize to mr");
        CheckDenied("hi-IN", Validate("ror-pune-haveli-142", true, "hi-IN", true),
                    RecordOfRightsErrorCodes.InvalidLocale);
        CheckDenied("empty lang", Validate("ror-pune-haveli-142", true, "", true),
                    RecordOfRightsErrorCodes.InvalidLocale);
        CheckDenied("hostile lang", Validate("ror-pune-haveli-142", true, "en<script>", true),
                    RecordOfRightsErrorCodes.InvalidLocale);

        // Hostile listing ids: traversal, encoded traversal, XSS, SQL, control
        // characters and oversized values are all denied without echo.
        foreach (var hostile in new[]
        {
            "../../etc/passwd", "..\\windows", "..%2fetc", "%3Cscript%3E", "<script>alert(1)</script>",
            "ror' OR '1'='1", "ror;DROP TABLE ror", "javascript:alert(1)", "${jndi:ldap}",
            "ror\u0000id", "ror\u0001control", "leading space ", " ror-leading-space"
        })
        {
            CheckDenied("hostile listing id " + hostile.Replace("\0", "\\0"),
                        Validate(hostile), RecordOfRightsErrorCodes.InvalidListingId);
        }
        CheckDenied("oversized listing id",
                    Validate(new string('a', RecordOfRightsLimits.MaxListingIdLength + 1)),
                    RecordOfRightsErrorCodes.InvalidListingId);
        CheckDenied("missing listing id", Validate(null), RecordOfRightsErrorCodes.InvalidListingId);
        CheckDenied("present null listing id", Validate(null, true),
                    RecordOfRightsErrorCodes.InvalidListingId);
        CheckDenied("well-formed unknown listing id", Validate("ror-does-not-exist"),
                    RecordOfRightsErrorCodes.UnknownListingId);

        // Closed envelope classification: private and mutation keys fail bounded,
        // unknown keys are rejected per NET066, and no key is echoed.
        CheckDenied("private field", Validate(unknown: new[] { "occupantAadhaar" }),
                    RecordOfRightsErrorCodes.PrivateFieldsPresent);
        CheckDenied("aadhaar field", Validate(unknown: new[] { "aadhaar" }),
                    RecordOfRightsErrorCodes.PrivateFieldsPresent);
        CheckDenied("mutation field", Validate(unknown: new[] { "titleVerified" }),
                    RecordOfRightsErrorCodes.MutationFieldsPresent);
        CheckDenied("unknown field", Validate(unknown: new[] { "surpriseField" }),
                    RecordOfRightsErrorCodes.UnknownFieldsPresent);
        CheckDenied("oversized unknown key set",
                    Validate(unknown: Enumerable.Range(0, RecordOfRightsLimits.MaxUnknownFields + 1)
                        .Select(index => "key" + index).ToArray()),
                    RecordOfRightsErrorCodes.InvalidPayloadSize);

        // includeHistory is a JSON boolean literal only; a string is never coerced.
        Check(Validate("ror-pune-maval-205", true, null, false, "true", true).Query!.IncludeHistory,
              "boolean includeHistory true is accepted");
        Check(!Validate("ror-pune-maval-205", true, null, false, "false", true).Query!.IncludeHistory,
              "boolean includeHistory false is accepted");
        CheckDenied("string includeHistory",
                    Validate("ror-pune-maval-205", true, null, false, "true", true, true),
                    RecordOfRightsErrorCodes.InvalidQuery);
        CheckDenied("wrong type includeHistory",
                    Validate("ror-pune-maval-205", true, null, false, "yes", true),
                    RecordOfRightsErrorCodes.InvalidQuery);

        // Operation discriminator is closed; null request fails bounded.
        Check(Validate("ror-pune-haveli-142", true, null, false, null, false, false,
                       RecordOfRightsLimits.OperationMutations).Query!.Operation
              == RecordOfRightsLimits.OperationMutations,
              "valid mutation operation discriminator is accepted");
        CheckDenied("forged operation",
                    Validate("ror-pune-haveli-142", true, null, false, null, false, false,
                             "GET_ADMIN_ROR"),
                    RecordOfRightsErrorCodes.InvalidQuery);
        CheckDenied("null request", RecordOfRightsValidator.Validate(null),
                    RecordOfRightsErrorCodes.InvalidQuery);

        Console.WriteLine($"{checks} focused MHP-NET-067 domain and validator checks passed");
        return checks;
    }
}
