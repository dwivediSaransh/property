using System.Text.Json.Nodes;
using Property.Api.Application;
using Property.Api.Domain;

// Focused MHP-NET-077 checks: exercise the real pure MahaRERA domain types and
// validator against every accepted NET076 request/response example plus explicit
// positive, negative, hostile-payload, closed-envelope, locale-normalization,
// catalog/non-coercion and bounded-error cases. No HTTP endpoint, identity,
// persistence, provider or client cutover is exercised here (NET078 service,
// NET079 route and NET080 parity are later slices).
public static class MahaReraValidatorChecks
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
                "MAHARERA_PREVIEW_CONTRACT.json")))
                dir = dir.Parent;
            repoRoot = dir?.FullName;
        }
        if (string.IsNullOrWhiteSpace(repoRoot))
            throw new InvalidOperationException("NET076 contract not found; set PROPERTY_REPO_ROOT");
        var contractPath = Path.Combine(repoRoot, "contracts", "api-preview",
            "MAHARERA_PREVIEW_CONTRACT.json");
        var contract = JsonNode.Parse(await File.ReadAllTextAsync(contractPath, cancellationToken))!.AsObject();

        static string? RawString(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;
        static bool? RawBool(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<bool>(out var flag) ? flag : null;
        static int? RawInt(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<int>(out var number) ? number : null;
        static string[] Strings(JsonNode? node) =>
            node!.AsArray().Select(item => item!.GetValue<string>()).ToArray();

        // A bounded client-safe message may legitimately contain short tokens
        // ("hi" inside "this", "en" inside "Licensed"). No-echo means the
        // rejected value is not reproduced as a whole token or a distinctive
        // substring; raw substring matching on 2-character values is invalid.
        static bool Echoes(string text, string value)
        {
            if (string.IsNullOrEmpty(value) || value.Length < 4) return false;
            var tokens = System.Text.RegularExpressions.Regex.Split(text, @"[^\p{L}\p{N}]+");
            if (tokens.Any(token => string.Equals(token, value, StringComparison.OrdinalIgnoreCase)))
                return true;
            return value.Length >= 6 && text.Contains(value, StringComparison.OrdinalIgnoreCase);
        }

        MahaReraValidationResult Validate(
            string? registration = "P52100000001", bool registrationPresent = true,
            string? lang = null, bool langPresent = false,
            string? operation = null, params string[] unknown) =>
            MahaReraValidator.Validate(new MahaReraQueryRequest(
                registration, registrationPresent, lang, langPresent, operation, unknown));

        void CheckDenied(string label, MahaReraValidationResult result, string expectedCode,
            params string[] rejectedValues)
        {
            Check(!result.Valid && result.Query is null && result.Errors.Count > 0,
                  label + " returns only a denied envelope with no projection");
            foreach (var error in result.Errors)
            {
                Check(error.ClientSafe && error.Code == expectedCode
                      && MahaReraErrorCodes.All.Contains(error.Code, StringComparer.Ordinal),
                      label + " uses the closed client-safe code " + expectedCode);
                Check(error.Message == MahaReraErrorCodes.ClientMessages[error.Code],
                      label + " uses bounded client-safe message for " + error.Code);
                Check(new[] { MahaReraLimits.FieldRequest, MahaReraLimits.FieldRegistrationNumber,
                              MahaReraLimits.FieldLang }.Contains(error.Field, StringComparer.Ordinal),
                      label + " field label comes from the closed set");
                Check(!error.Message.Contains("Exception", StringComparison.OrdinalIgnoreCase)
                      && !error.Message.Contains("StackTrace", StringComparison.OrdinalIgnoreCase)
                      && !error.Message.Contains("property-api", StringComparison.OrdinalIgnoreCase)
                      && !error.Message.Contains('/') && !error.Message.Contains('\\')
                      && !error.Message.Contains('@') && !error.Message.Contains('<')
                      && !error.Message.Contains('>')
                      && !MahaReraLimits.ForbiddenResponseFields.Contains(error.Field, StringComparer.Ordinal),
                      label + " error message and field carry no diagnostic or private detail");
                foreach (var rejected in rejectedValues)
                    Check(!Echoes(error.Message, rejected) && !Echoes(error.Field, rejected),
                          label + " does not echo the rejected value");
            }
        }

        // ---- Contract identity, boundary and closed vocabulary parity. ----
        Check(RawString(contract["contract"]) == MahaReraLimits.Contract,
              "NET076 contract identity matches domain constant");
        Check(RawString(contract["story"]) == MahaReraLimits.ContractStory,
              "contract story is the accepted predecessor MHP-NET-076");
        Check(RawBool(contract["languageNeutral"]) is true
              && RawBool(contract["boundary"]?["runtimeEndpointInThisSlice"]) is false
              && RawBool(contract["boundary"]?["provenanceOnly"]) is true,
              "contract is language-neutral, reserves no endpoint and stays provenance only");
        Check(RawBool(contract["boundary"]?["noTitleCertificationClaim"]) is true
              && RawBool(contract["boundary"]?["noInvestmentReturnClaim"]) is true
              && RawBool(contract["boundary"]?["noFinancialSolvencyClaim"]) is true
              && RawBool(contract["boundary"]?["noLiveMahaReraSearchClaim"]) is true,
              "contract forbids title/return/solvency certification and live-portal claims");
        Check(Strings(contract["locales"]!["supported"]).SequenceEqual(MahaReraLimits.SupportedLocales),
              "supported locale set matches accepted contract");
        Check(Strings(contract["registrationNumber"]!["allowedFixtureIds"])
                .SequenceEqual(MahaReraLimits.AllowedFixtureIds),
              "closed registration fixture allow-list matches accepted contract");
        Check(RawString(contract["registrationNumber"]!["pattern"]) == MahaReraLimits.RegistrationPattern
              && RawInt(contract["registrationNumber"]!["length"]) == MahaReraLimits.RegistrationNumberLength,
              "registration pattern and length bound match contract");
        var contractCodes = Strings(contract["constraints"]!["errorCodes"])
            .OrderBy(code => code, StringComparer.Ordinal).ToArray();
        Check(MahaReraErrorCodes.All.OrderBy(code => code, StringComparer.Ordinal)
                .SequenceEqual(contractCodes), "closed error code set matches contract");
        Check(MahaReraErrorCodes.ClientMessages.Keys.OrderBy(key => key, StringComparer.Ordinal)
                .SequenceEqual(contractCodes), "every closed code has one bounded client-safe message");
        Check(Strings(contract["constraints"]!["pendingHumanGates"])
                .SequenceEqual(MahaReraLimits.PendingHumanGates),
              "pending human gates match accepted contract");

        // ---- Catalog parity: typed enums, closed wire codes, localized labels,
        // non-color indicators and fail-closed resolution. ----
        var statusCatalog = contract["registrationStatusCatalog"]!.AsArray();
        Check(statusCatalog.Count == RegistrationStatusCatalog.All.Count
              && statusCatalog.Select(item => RawString(item!["code"]))
                  .SequenceEqual(RegistrationStatusCatalog.All.Select(item => item.Code)),
              "registration-status enum catalog matches contract codes");
        foreach (var item in statusCatalog)
        {
            var definition = RegistrationStatusCatalog.All.First(d => d.Code == RawString(item!["code"]));
            Check(RawString(item!["labelEn"]) == definition.LabelEn
                  && RawString(item!["labelMr"]) == definition.LabelMr
                  && MahaReraWire.Code(definition.Status) == definition.Code,
                  "registration-status label/wire parity for " + definition.Code);
        }

        var certificateCatalog = contract["certificateStatusCatalog"]!.AsArray();
        Check(certificateCatalog.Count == CertificateStatusCatalog.All.Count
              && certificateCatalog.Select(item => RawString(item!["code"]))
                  .SequenceEqual(CertificateStatusCatalog.All.Select(item => item.Code)),
              "certificate-status enum catalog matches contract codes");
        foreach (var item in certificateCatalog)
        {
            var code = RawString(item!["code"])!;
            var definition = CertificateStatusCatalog.All.First(d => d.Code == code);
            var indicator = new MahaIndicator(definition.Symbol, definition.Shape,
                definition.LabelEn, definition.AriaLabel, definition.ColorAlone);
            Check(RawString(item["labelEn"]) == definition.LabelEn
                  && RawString(item["labelMr"]) == definition.LabelMr
                  && RawString(item["symbol"]) == definition.Symbol
                  && RawString(item["shape"]) == definition.Shape
                  && RawString(item["ariaLabel"]) == definition.AriaLabel
                  && RawBool(item["colorAlone"]) is false
                  && MahaReraWire.Code(definition.Status) == definition.Code
                  && indicator.IsClientSafe,
                  "non-color certificate-status indicator parity for " + code);
        }
        Check(CertificateStatusCatalog.Resolve(null).Code == MahaReraLimits.CertificateUnavailable
              && CertificateStatusCatalog.Resolve("UNKNOWN_CERTIFICATE").Code == MahaReraLimits.CertificateUnavailable
              && CertificateStatusCatalog.Resolve(MahaReraLimits.CertificateRegistrationIssued).Status
                  == MahaCertificateStatus.RegistrationCertificateIssued,
              "unknown/absent certificate code fails closed to CERTIFICATE_STATUS_UNAVAILABLE");
        Check(RawString(contract["certificateStatusNotice"]) == MahaReraLimits.CertificateStatusNotice,
              "certificate-status procedural notice matches contract");

        var promoterCatalog = contract["promoterEntityCatalog"]!["entities"]!.AsArray();
        Check(promoterCatalog.Count == PromoterEntityCatalog.All.Count
              && promoterCatalog.Select(item => RawString(item!["code"]))
                  .SequenceEqual(PromoterEntityCatalog.All.Select(item => item.Code)),
              "anonymized promoter entity catalog matches contract codes");
        foreach (var item in promoterCatalog)
        {
            var definition = PromoterEntityCatalog.All.First(d => d.Code == RawString(item!["code"]));
            Check(RawString(item!["declarationSummary"]) == definition.DeclarationSummary
                  && RawString(item!["labelEn"]) == definition.LabelEn
                  && RawString(item!["labelMr"]) == definition.LabelMr
                  && RawString(item!["legalLimitation"]) == definition.LegalLimitation
                  && MahaReraWire.Code(definition.Entity) == definition.Code,
                  "promoter declaration/limitation parity for " + definition.Code);
        }
        Check(Strings(contract["promoterEntityCatalog"]!["forbiddenFields"])
                .All(field => MahaReraLimits.PrivateFields.Contains(field, StringComparer.Ordinal)),
              "every forbidden promoter field is in the closed private-field deny-list");
        Check(RawString(contract["promoterEntityCatalog"]!["anonymizationNotice"])
                == MahaReraLimits.AnonymizationNotice,
              "promoter anonymization notice matches contract");

        var complianceCatalog = contract["projectComplianceIndicators"]!.AsArray();
        Check(complianceCatalog.Count == ComplianceIndicatorCatalog.All.Count
              && complianceCatalog.Select(item => RawString(item!["code"]))
                  .SequenceEqual(ComplianceIndicatorCatalog.All.Select(item => item.Code)),
              "project compliance indicator catalog matches contract codes");
        foreach (var item in complianceCatalog)
        {
            var code = RawString(item!["code"])!;
            var definition = ComplianceIndicatorCatalog.All.First(d => d.Code == code);
            var indicator = new MahaIndicator(definition.Symbol, definition.Shape,
                definition.LabelEn, definition.AriaLabel, definition.ColorAlone);
            Check(RawString(item["labelEn"]) == definition.LabelEn
                  && RawString(item["symbol"]) == definition.Symbol
                  && RawString(item["shape"]) == definition.Shape
                  && RawString(item["ariaLabel"]) == definition.AriaLabel
                  && RawBool(item["colorAlone"]) is false
                  && MahaReraWire.Code(definition.Indicator) == definition.Code
                  && indicator.IsClientSafe,
                  "non-color compliance indicator parity for " + code);
        }
        Check(RawString(contract["completionDateSemantics"]!["notice"]) == MahaReraLimits.CompletionDateNotice
              && RawString(contract["sanctionedBuildingCountSemantics"]!["notice"])
                  == MahaReraLimits.SanctionedCountNotice,
              "completion-date and building-count non-coercion notices match contract");

        // ---- Legal disclosures are transcribed verbatim, never softened. ----
        var disclosures = MahaReraDisclosures.Create();
        var disclosureMap = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["reraNonCertificationNotice"] = disclosures.ReraNonCertificationNotice,
            ["noCleanTitleNotice"] = disclosures.NoCleanTitleNotice,
            ["mandatoryDisclosureNotice"] = disclosures.MandatoryDisclosureNotice,
            ["unindexedComplaintsNotice"] = disclosures.UnindexedComplaintsNotice,
            ["developerDeclarationNotice"] = disclosures.DeveloperDeclarationNotice,
            ["missingDocumentCaveat"] = disclosures.MissingDocumentCaveat,
            ["zeroMatchesNotice"] = disclosures.ZeroMatchesNotice,
            ["unavailableNotice"] = disclosures.UnavailableNotice,
            ["nonExhaustiveScopeNotice"] = disclosures.NonExhaustiveScopeNotice,
            ["legalAdviceNotice"] = disclosures.LegalAdviceNotice,
            ["privacyNotice"] = disclosures.PrivacyNotice,
            ["entitlementNotice"] = disclosures.EntitlementNotice,
            ["syntheticOnlyNotice"] = disclosures.SyntheticOnlyNotice,
            ["provenanceOnlyNotice"] = disclosures.ProvenanceOnlyNotice,
            ["marathiDraftNotice"] = disclosures.MarathiDraftNotice,
        };
        var disclosureNode = contract["legalBoundaryDisclosures"]!.AsObject();
        var disclosureKeys = disclosureNode
            .Where(item => RawString(item.Value) is not null)
            .Select(item => item.Key).ToArray();
        Check(disclosureMap.Count == disclosureKeys.Length,
              "every string boundary disclosure has one typed domain constant");
        foreach (var key in disclosureKeys)
            Check(disclosureMap.TryGetValue(key, out var value) && RawString(disclosureNode[key]) == value,
                  "verbatim statutory disclosure parity for " + key);

        // ---- Accepted exactExamples drive the real validator. ----
        var examples = contract["exactExamples"]!.AsArray();
        int requestValidCount = 0, requestRejectCount = 0, responseCount = 0;
        foreach (var exampleNode in examples)
        {
            var example = exampleNode!.AsObject();
            var id = RawString(example["id"])!;
            var direction = RawString(example["direction"]);
            var expect = example["expect"]!.AsObject();
            var payload = example["payload"]!.AsObject();
            var op = RawString(example["op"]) == MahaReraLimits.OperationPromoters
                ? MahaReraLimits.OperationPromoters : MahaReraLimits.OperationProjects;

            if (direction == "request")
            {
                var query = payload["query"]!.AsObject();
                var registrationNode = query["registrationNumber"];
                bool present = registrationNode is not null;
                string? registration = registrationNode is JsonValue rv
                    && rv.TryGetValue<string>(out var text) ? text : null;
                var langNode = query["lang"];
                bool langPresent = langNode is not null;
                string? lang = langNode is JsonValue lv && lv.TryGetValue<string>(out var lt) ? lt : null;
                var unknown = query.Select(item => item.Key)
                    .Where(key => key is not ("registrationNumber" or "lang")).ToArray();
                var result = Validate(registration, present, lang, langPresent, op, unknown);

                if (RawBool(expect["valid"]) is true)
                {
                    requestValidCount++;
                    Check(result.Valid && result.Query is not null && result.Errors.Count == 0
                          && result.Query.RegistrationNumber == registration
                          && result.Query.Operation == op
                          && result.Query.Locale == (langPresent
                              ? lang!.Split('-', '_')[0].ToLowerInvariant()
                              : MahaReraLimits.LocaleEnglish)
                          && result.Query.Provenance.NotLive
                          && result.Query.Provenance.SourceRightsStatus == MahaReraLimits.SourceRightsNotApproved,
                          "accepted example validated with synthetic provenance: " + id);
                }
                else
                {
                    requestRejectCount++;
                    var expectedCode = RawString(expect["errorCode"])!;
                    // No-echo is about the offending value: for a locale error
                    // that is lang, otherwise the registration number. A valid
                    // default locale like "en" is not the offending value.
                    var offending = expectedCode == MahaReraErrorCodes.InvalidLocale
                        ? lang ?? string.Empty
                        : registration ?? string.Empty;
                    CheckDenied("rejected example " + id, result, expectedCode, offending);
                }
            }
            else
            {
                responseCount++;
                var locale = RawString(payload["locale"])!;
                var provenance = payload["provenance"]!.AsObject();
                Check(RawString(provenance["kind"]) == MahaReraLimits.SyntheticProvenanceKind
                      && RawBool(provenance["notLive"]) is true
                      && RawString(provenance["sourceRightsStatus"]) == MahaReraLimits.SourceRightsNotApproved,
                      "response provenance is synthetic and not approved: " + id);

                var projectsNode = payload["projects"]?.AsArray();
                var promotersNode = payload["promoters"]?.AsArray();
                int projected = (projectsNode?.Count ?? 0) + (promotersNode?.Count ?? 0);
                var expectedCoverage = op == MahaReraLimits.OperationPromoters
                    ? MahaReraCoverageFormatter.FormatPromoters(MahaCoverageState.RecordedMatch, projected)
                    : MahaReraCoverageFormatter.FormatProjects(MahaCoverageState.RecordedMatch, projected, locale);
                var coverage = payload["coverage"]!.AsObject();
                Check(RawString(coverage["state"]) == expectedCoverage.State
                      && RawString(coverage["countLabel"]) == expectedCoverage.CountLabel
                      && RawString(coverage["notice"]) == expectedCoverage.Notice,
                      "bounded coverage label/notice parity: " + id);

                if (projectsNode is not null)
                {
                    foreach (var node in projectsNode)
                    {
                        var project = node!.AsObject();
                        var registration = RawString(project["registrationNumber"])!;
                        Check(MahaReraLimits.AllowedFixtureIds.Contains(registration, StringComparer.Ordinal)
                              && registration.Length == MahaReraLimits.RegistrationNumberLength,
                              "project registration is from the strict allow-list: " + id);
                        var status = RawString(project["registrationStatus"])!;
                        var certificate = RawString(project["certificateStatus"])!;
                        var compliance = RawString(project["complianceIndicator"])!;
                        Check(MahaReraLimits.RegistrationStatuses.Contains(status, StringComparer.Ordinal)
                              && MahaReraLimits.CertificateStatuses.Contains(certificate, StringComparer.Ordinal)
                              && MahaReraLimits.ComplianceIndicators.Contains(compliance, StringComparer.Ordinal),
                              "project status/certificate/compliance codes are closed: " + id);
                        Check(RawString(project["sourceRightsStatus"]) == MahaReraLimits.SourceRightsNotApproved,
                              "project source rights stay NOT_APPROVED: " + id);
                        Check(RawBool(project["colorAlone"]) is not true,
                              "project never relies on color alone: " + id);
                        if (project["sanctionedBuildingCount"] is JsonValue count)
                            Check(RawInt(count) is int buildingCount && buildingCount >= 0,
                                  "building count is a bounded non-negative integer: " + id);
                        if (locale == MahaReraLimits.LocaleMarathi
                            && project["registrationStatusLabel"] is not null)
                        {
                            var typedStatus = RegistrationStatusCatalog.All.First(d => d.Code == status).Status;
                            var typedCertificate = CertificateStatusCatalog.All.First(d => d.Code == certificate).Status;
                            Check(RawString(project["registrationStatusLabel"])
                                      == RegistrationStatusCatalog.Label(typedStatus, locale)
                                  && RawString(project["certificateStatusLabel"])
                                      == CertificateStatusCatalog.Label(typedCertificate, locale),
                                  "Marathi status labels match the typed catalog: " + id);
                        }
                    }
                }

                if (promotersNode is not null)
                {
                    foreach (var node in promotersNode)
                    {
                        var promoter = node!.AsObject();
                        Check(RawString(promoter["promoterEntity"]) == MahaReraLimits.PromoterBuilder
                              && RawString(promoter["declarationSummary"])
                                  == "Self-declared developer, builder, or marketing promoter",
                              "promoter entity is anonymized with the verbatim self-declaration: " + id);
                        Check(RawString(promoter["legalLimitation"]) == MahaReraLimits.DeveloperDeclarationNotice
                              && RawString(promoter["sourceRightsStatus"]) == MahaReraLimits.SourceRightsNotApproved,
                              "promoter legal limitation and source rights stay bounded: " + id);
                    }
                }

                var responseDisclosures = payload["disclosures"]!.AsObject();
                foreach (var key in responseDisclosures.Select(item => item.Key))
                    Check(disclosureMap.TryGetValue(key, out var value) && RawString(responseDisclosures[key]) == value,
                          "response disclosure is verbatim " + key + ": " + id);

                var serialized = payload.ToJsonString();
                foreach (var forbidden in MahaReraLimits.ForbiddenResponseFields)
                    Check(!serialized.Contains("\"" + forbidden + "\"", StringComparison.Ordinal),
                          "response carries no private field " + forbidden + ": " + id);
                var gates = Strings(payload["pendingHumanGates"]!);
                Check(gates.All(gate => MahaReraLimits.PendingHumanGates.Contains(gate, StringComparer.Ordinal)),
                      "pending gates come from the closed set: " + id);
            }
        }
        Check(requestValidCount == 5 && requestRejectCount == 7 && responseCount == 5,
              "every accepted request/response example was exercised");

        // ---- Explicit positive acceptance cases. ----
        foreach (var fixture in MahaReraLimits.AllowedFixtureIds)
        {
            var accepted = Validate(fixture);
            Check(accepted.Valid && accepted.Query!.RegistrationNumber == fixture
                  && accepted.Query.Locale == MahaReraLimits.LocaleEnglish
                  && accepted.Query.Operation == MahaReraLimits.OperationProjects,
                  "allowed fixture accepted with default locale: " + fixture);
        }
        Check(Validate("P52100000001", lang: "en-IN", langPresent: true).Query!.Locale == MahaReraLimits.LocaleEnglish
              && Validate("P52100000001", lang: "en_IN", langPresent: true).Query!.Locale == MahaReraLimits.LocaleEnglish
              && Validate("P52100000001", lang: "mr", langPresent: true).Query!.Locale == MahaReraLimits.LocaleMarathi
              && Validate("P52100000001", lang: "mr-IN", langPresent: true).Query!.Locale == MahaReraLimits.LocaleMarathi
              && Validate("P52100000001", lang: "MR_IN", langPresent: true).Query!.Locale == MahaReraLimits.LocaleMarathi,
              "BCP-47 locale variants normalize to their primary en/mr subtag");
        Check(Validate("P52100000001", operation: MahaReraLimits.OperationPromoters).Query!.Operation
                  == MahaReraLimits.OperationPromoters
              && Validate("P52100000001").Query!.Operation == MahaReraLimits.OperationProjects,
              "operation discriminator defaults to projects and accepts promoters");

        // ---- Explicit negative / malformed / hostile identifier rejection. ----
        string[] malformed =
        [
            "P52100000/../etc", "P5210001", "P52T00000001", "p52100000001", "P52100000001 ",
            " P52100000001", "P521000000001", "P5210000000", "P5210000000a", "P5210000000%",
            "52100000001", "javascript:alert(1)", "<script>", "P52100000001'; DROP TABLE--",
            "P52100000001\u0000", "P52100000001\n", "P52100000001%2f", "P52100000001#",
            "P52100000001..\\", " maharera.gov.in", "P52100000001 UNION SELECT",
        ];
        foreach (var bad in malformed)
            CheckDenied("malformed registration rejected: " + bad,
                Validate(bad), MahaReraErrorCodes.InvalidRegistrationNumber, bad);
        CheckDenied("missing registration rejected", Validate(null, false),
            MahaReraErrorCodes.InvalidRegistrationNumber);
        CheckDenied("non-string registration rejected", Validate(null, true),
            MahaReraErrorCodes.InvalidRegistrationNumber);
        CheckDenied("well-formed unknown registration is a safe 404 class",
            Validate("P52100000099"), MahaReraErrorCodes.UnknownRegistrationNumber, "P52100000099");

        foreach (var badLocale in new[] { "hi-IN", "hi", "ta", "en-US-extra-subtag-too-long", "", "   ", "<b>" })
            CheckDenied("unsupported locale rejected: " + badLocale,
                Validate("P52100000001", lang: badLocale, langPresent: true),
                MahaReraErrorCodes.InvalidLocale, badLocale);
        CheckDenied("null request rejected", MahaReraValidator.Validate(null),
            MahaReraErrorCodes.InvalidQuery);
        CheckDenied("invalid operation rejected", Validate("P52100000001", operation: "DROP_TABLE"),
            MahaReraErrorCodes.InvalidQuery);

        // ---- Closed envelope classification and source-rights denial. ----
        CheckDenied("private promoter field rejected",
            Validate("P52100000001", unknown: ["promoterName"]),
            MahaReraErrorCodes.PrivateFieldsPresent, "promoterName");
        CheckDenied("private government id field rejected",
            Validate("P52100000001", unknown: ["aadhaar"]),
            MahaReraErrorCodes.PrivateFieldsPresent, "aadhaar");
        CheckDenied("mutation field rejected",
            Validate("P52100000001", unknown: ["clearTitle"]),
            MahaReraErrorCodes.MutationFieldsPresent, "clearTitle");
        CheckDenied("certified project document assertion denied outright",
            Validate("P52100000001", unknown: ["certifiedProjectDocument"]),
            MahaReraErrorCodes.SourceRightsDenied, "certifiedProjectDocument");
        CheckDenied("source-rights assertion wins over private-field classification",
            Validate("P52100000001", unknown: ["promoterName", "sourceRightsApproved"]),
            MahaReraErrorCodes.SourceRightsDenied);
        Check(Validate("P52100000001", unknown: ["totallyUnknownField"]).Valid,
              "truly unknown GET field is ignored without echo");
        CheckDenied("oversized registration rejected",
            Validate(new string('P', MahaReraLimits.MaxTextLength)),
            MahaReraErrorCodes.InvalidRegistrationNumber);
        CheckDenied("oversized locale rejected",
            Validate("P52100000001", lang: new string('a', MahaReraLimits.MaxTextLength + 1), langPresent: true),
            MahaReraErrorCodes.InvalidPayloadSize);
        CheckDenied("too many unknown fields rejected",
            Validate("P52100000001", unknown: Enumerable.Range(0, MahaReraLimits.MaxUnknownFields + 1)
                .Select(i => "field" + i).ToArray()),
            MahaReraErrorCodes.InvalidPayloadSize);

        // ---- Non-coercion: unknown/unavailable never becomes registered. ----
        var unavailableProjects = MahaReraCoverageFormatter.FormatProjects(MahaCoverageState.Unavailable, 0);
        var unknownProjects = MahaReraCoverageFormatter.FormatProjects(MahaCoverageState.Unknown, 0);
        var zeroRecordedProjects = MahaReraCoverageFormatter.FormatProjects(MahaCoverageState.RecordedMatch, 0);
        Check(unavailableProjects.State == MahaReraLimits.CoverageUnavailable
              && unavailableProjects.Notice == MahaReraLimits.UnavailableNotice
              && unknownProjects.State == MahaReraLimits.CoverageUnknown
              && unknownProjects.Notice == MahaReraLimits.ZeroMatchesNotice
              && zeroRecordedProjects.State == MahaReraLimits.CoverageUnavailable,
              "unknown/unavailable/zero-count coverage never coerces to a recorded match");
        var mrCoverage = MahaReraCoverageFormatter.FormatProjects(MahaCoverageState.RecordedMatch, 1, "mr");
        Check(mrCoverage.CountLabel == MahaReraLimits.RecordedCountLabelMr
              && mrCoverage.Notice == MahaReraLimits.RecordedCountNoticeMr,
              "Marathi coverage copy matches the accepted exact example");
        Check(MahaReraWire.Code(MahaCoverageState.RecordedMatch) == MahaReraLimits.CoverageRecorded
              && MahaReraWire.Code(MahaCoverageState.Unknown) == MahaReraLimits.CoverageUnknown
              && MahaReraWire.Code(MahaCoverageState.Unavailable) == MahaReraLimits.CoverageUnavailable,
              "coverage wire codes match the closed vocabulary");
        Check(MahaReraLimits.ReviewStatus("en") == MahaReraLimits.ReviewStatusEnglish
              && MahaReraLimits.ReviewStatus("mr") == MahaReraLimits.ReviewStatusMarathi,
              "review status discriminates canonical English from Marathi draft");

        Console.WriteLine($"{checks} MahaRera validator checks passed");
        return checks;
    }
}
