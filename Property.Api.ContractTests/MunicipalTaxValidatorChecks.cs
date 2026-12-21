using System.Text.Json.Nodes;
using Property.Api.Application;
using Property.Api.Domain;

// Focused MHP-NET-082 checks: exercise the real pure Municipal Property Tax
// domain types and validator against every accepted NET081 example plus
// explicit positive, negative, hostile-payload, closed-envelope, catalog,
// non-coercion and bounded-error cases. No HTTP endpoint, identity,
// persistence, provider or client cutover is exercised here (the synthetic
// provider/route/parity slices remain separate later stories).
public static class MunicipalTaxValidatorChecks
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
                "MUNICIPAL_TAX_PREVIEW_CONTRACT.json")))
                dir = dir.Parent;
            repoRoot = dir?.FullName;
        }
        if (string.IsNullOrWhiteSpace(repoRoot))
            throw new InvalidOperationException("NET081 contract not found; set PROPERTY_REPO_ROOT");
        var contractPath = Path.Combine(repoRoot, "contracts", "api-preview",
            "MUNICIPAL_TAX_PREVIEW_CONTRACT.json");
        var contract = JsonNode.Parse(await File.ReadAllTextAsync(contractPath, cancellationToken))!.AsObject();

        static string? RawString(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;
        static bool? RawBool(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<bool>(out var flag) ? flag : null;
        static int? RawInt(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<int>(out var number) ? number : null;
        static bool IsString(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<string>(out _);
        static string[] Strings(JsonNode? node) =>
            node!.AsArray().Select(item => item!.GetValue<string>()).ToArray();

        // A bounded client-safe message may legitimately contain short tokens
        // ("en" inside "Licensed", "hi" inside "this"). No-echo means the
        // rejected value is not reproduced as a whole token or a distinctive
        // substring; raw substring matching on short values is invalid.
        static bool Echoes(string text, string value)
        {
            if (string.IsNullOrEmpty(value) || value.Length < 4) return false;
            var tokens = System.Text.RegularExpressions.Regex.Split(text, @"[^\p{L}\p{N}]+");
            if (tokens.Any(token => string.Equals(token, value, StringComparison.OrdinalIgnoreCase)))
                return true;
            return value.Length >= 6 && text.Contains(value, StringComparison.OrdinalIgnoreCase);
        }

        MunicipalTaxValidationResult Validate(
            string? ptin = "PTIN00000001", bool ptinPresent = true,
            string? authority = "PMC", bool authorityPresent = true,
            string? year = "2025-26", bool yearPresent = true,
            string? lang = null, bool langPresent = false,
            string? operation = null, params string[] unknown) =>
            MunicipalTaxValidator.Validate(new MunicipalTaxQueryRequest(
                ptin, ptinPresent, authority, authorityPresent, year, yearPresent,
                lang, langPresent, operation, unknown));

        void CheckDenied(string label, MunicipalTaxValidationResult result, string expectedCode,
            params string[] rejectedValues)
        {
            Check(!result.Valid && result.Query is null && result.Errors.Count > 0,
                  label + " returns only a denied envelope with no projection");
            foreach (var error in result.Errors)
            {
                Check(error.ClientSafe && error.Code == expectedCode
                      && MunicipalTaxErrorCodes.All.Contains(error.Code, StringComparer.Ordinal),
                      label + " uses the closed client-safe code " + expectedCode);
                Check(error.Message == MunicipalTaxErrorCodes.ClientMessages[error.Code],
                      label + " uses bounded client-safe message for " + error.Code);
                Check(MunicipalTaxLimits.RequestFields.Concat([MunicipalTaxLimits.FieldRequest])
                        .Contains(error.Field, StringComparer.Ordinal),
                      label + " field label comes from the closed set");
                Check(!error.Message.Contains("Exception", StringComparison.OrdinalIgnoreCase)
                      && !error.Message.Contains("StackTrace", StringComparison.OrdinalIgnoreCase)
                      && !error.Message.Contains("property-api", StringComparison.OrdinalIgnoreCase)
                      && !error.Message.Contains('/') && !error.Message.Contains('\\')
                      && !error.Message.Contains('@') && !error.Message.Contains('<')
                      && !error.Message.Contains('>')
                      && !MunicipalTaxLimits.ForbiddenResponseFields.Contains(error.Field, StringComparer.Ordinal),
                      label + " error message and field carry no diagnostic or private detail");
                foreach (var rejected in rejectedValues)
                    Check(!Echoes(error.Message, rejected) && !Echoes(error.Field, rejected),
                          label + " does not echo the rejected value");
            }
        }

        // ---- Contract identity, boundary and closed vocabulary parity. ----
        Check(RawString(contract["contract"]) == MunicipalTaxLimits.Contract,
              "NET081 contract identity matches domain constant");
        Check(RawString(contract["story"]) == MunicipalTaxLimits.ContractStory,
              "contract story is the accepted predecessor MHP-NET-081");
        Check(RawBool(contract["languageNeutral"]) is true
              && RawBool(contract["boundary"]?["runtimeEndpointInThisSlice"]) is false
              && RawBool(contract["boundary"]?["provenanceOnly"]) is true,
              "contract is language-neutral, reserves no endpoint and stays provenance only");
        Check(RawBool(contract["boundary"]?["noTitleClaim"]) is true
              && RawBool(contract["boundary"]?["noTitleClearanceClaim"]) is true
              && RawBool(contract["boundary"]?["noBuildingRegularisationClaim"]) is true
              && RawBool(contract["boundary"]?["noLiveMunicipalPortalClaim"]) is true,
              "contract forbids title/clearance/regularisation and live-portal claims");
        Check(RawString(contract["ptin"]!["pattern"]) == MunicipalTaxLimits.PtinPattern
              && RawInt(contract["ptin"]!["length"]) == MunicipalTaxLimits.PtinLength,
              "PTIN pattern and length bound match contract");
        Check(Strings(contract["ptin"]!["allowedFixtureIds"])
                .SequenceEqual(MunicipalTaxLimits.AllowedFixtureIds),
              "closed PTIN fixture allow-list matches accepted contract");
        Check(RawString(contract["ptin"]!["strictRejection"]!["errorCode"]) == MunicipalTaxErrorCodes.InvalidPtin
              && RawInt(contract["ptin"]!["strictRejection"]!["status"]) == 400
              && RawString(contract["ptin"]!["strictRejection"]!["unknownWellFormed"]!["errorCode"]) == MunicipalTaxErrorCodes.UnknownPtin
              && RawInt(contract["ptin"]!["strictRejection"]!["unknownWellFormed"]!["status"]) == 404,
              "PTIN strict-rejection and unknown-well-formed codes match contract");
        Check(Strings(contract["authorities"]!["enum"]).SequenceEqual(MunicipalTaxLimits.Authorities)
              && RawString(contract["authorities"]!["names"]![MunicipalTaxLimits.AuthorityPmc]) == MunicipalTaxLimits.AuthorityPmcName
              && RawString(contract["authorities"]!["names"]![MunicipalTaxLimits.AuthorityPcmc]) == MunicipalTaxLimits.AuthorityPcmcName
              && RawString(contract["authorities"]!["strictRejection"]!["errorCode"]) == MunicipalTaxErrorCodes.UnsupportedAuthority,
              "closed PMC/PCMC authority enum, names and rejection code match contract");
        Check(RawString(contract["assessmentYear"]!["pattern"]) == MunicipalTaxLimits.AssessmentYearPattern
              && Strings(contract["assessmentYear"]!["allowedRange"])
                  .SequenceEqual([MunicipalTaxLimits.AssessmentYearMin, MunicipalTaxLimits.AssessmentYearMax])
              && RawString(contract["assessmentYear"]!["strictRejection"]!["errorCode"]) == MunicipalTaxErrorCodes.InvalidAssessmentYear,
              "assessment-year pattern/range/rejection match contract");
        Check(Strings(contract["locales"]!["allowedAfterNormalization"])
                .SequenceEqual(MunicipalTaxLimits.SupportedLocales),
              "supported locale set matches accepted contract");
        foreach (var key in new[] { "en", "en-IN", "en_IN", "mr", "mr-IN", "mr_IN" })
        {
            var expectedLocale = RawString(contract["locales"]!["normalization"]![key]);
            var normalized = Validate(lang: key, langPresent: true);
            Check(normalized.Valid && normalized.Query!.Locale == expectedLocale,
                  "locale normalization " + key + " -> " + expectedLocale + " is accepted exactly");
        }
        Check(Strings(contract["forbiddenFields"]).SequenceEqual(MunicipalTaxLimits.ForbiddenResponseFields),
              "forbidden response fields match accepted contract");
        Check(Strings(contract["duesBreakdownFields"]).SequenceEqual(MunicipalTaxLimits.DuesBreakdownFields)
              && Strings(contract["receiptHistoryFields"]).SequenceEqual(MunicipalTaxLimits.ReceiptHistoryFields),
              "dues-breakdown and receipt-history field sets match contract");
        var contractErrorCodes = contract["operations"]!.AsArray()
            .SelectMany(op => op!["errors"]!.AsArray().Select(e => e!.GetValue<string>()))
            .Distinct(StringComparer.Ordinal)
            .OrderBy(code => code, StringComparer.Ordinal)
            .ToArray();
        Check(MunicipalTaxErrorCodes.ContractCodes.OrderBy(code => code, StringComparer.Ordinal)
                .SequenceEqual(contractErrorCodes),
              "closed operation error-code set matches accepted contract");
        Check(MunicipalTaxErrorCodes.All.All(code => MunicipalTaxErrorCodes.ClientMessages.ContainsKey(code)),
              "every closed error code has one bounded client-safe message");
        Check(Strings(contract["constraints"]!["pendingHumanGates"])
                .SequenceEqual(MunicipalTaxLimits.PendingHumanGates),
              "pending human gates match accepted contract");
        Check(RawBool(contract["constraints"]!["noPaymentOrClearanceCertificate"]) is true
              && RawBool(contract["constraints"]!["noTitleClearance"]) is true
              && RawBool(contract["constraints"]!["noBuildingRegularisation"]) is true
              && RawBool(contract["constraints"]!["noColorOnlyIndicator"]) is true,
              "contract constraints forbid payment/clearance/title/regularisation/colour-only");

        // ---- Catalog parity: typed enums, wire codes, non-color indicators. ----
        var statusCatalog = contract["assessmentStatusCatalog"]!.AsArray();
        Check(statusCatalog.Count == AssessmentStatusCatalog.All.Count
              && statusCatalog.Select(item => RawString(item!["code"]))
                  .SequenceEqual(AssessmentStatusCatalog.All.Select(item => item.Code)),
              "assessment-status enum catalog matches contract codes");
        foreach (var item in statusCatalog)
        {
            var definition = AssessmentStatusCatalog.All.First(d => d.Code == RawString(item!["code"]));
            Check(RawString(item!["symbol"]) == definition.Symbol
                  && RawString(item!["shape"]) == definition.Shape
                  && RawString(item!["ariaLabel"]) == definition.AriaLabel
                  && RawString(item!["meaning"]) == definition.Meaning
                  && RawBool(item!["colorAlone"]) is false
                  && MunicipalTaxWire.Code(definition.Status) == definition.Code
                  && MunicipalTaxIndicator.From(definition).IsClientSafe,
                  "assessment-status catalogue/wire/non-color parity for " + definition.Code);
        }
        Check(!new MunicipalTaxIndicator("CHECK", MunicipalTaxLimits.ShapeCircleCheck,
                  "Cleared: no outstanding dues", true).IsClientSafe,
              "colour-only status indicator is rejected (non-vacuity)");
        Check(!new MunicipalTaxIndicator("CHECK", MunicipalTaxLimits.ShapeCircleCheck,
                  "Cleared title confirmed", false).IsClientSafe,
              "indicator asserting a title conclusion is rejected (non-vacuity)");

        // ---- Verbatim statutory disclosures and provenance. ----
        var disclosures = contract["legalBoundaryDisclosures"]!.AsObject();
        var domainDisclosures = MunicipalTaxDisclosures.Create();
        Check(RawString(disclosures["statutoryReceiptNotice"]) == domainDisclosures.StatutoryReceiptNotice
              && RawString(disclosures["titleNonCertificationNotice"]) == domainDisclosures.TitleNonCertificationNotice
              && RawString(disclosures["buildingRegularisationNotice"]) == domainDisclosures.BuildingRegularisationNotice
              && RawString(disclosures["unindexedNotice"]) == domainDisclosures.UnindexedNotice
              && RawString(disclosures["disputedNotice"]) == domainDisclosures.DisputedNotice
              && RawString(disclosures["legalAdviceNotice"]) == domainDisclosures.LegalAdviceNotice
              && RawString(disclosures["privacyNotice"]) == domainDisclosures.PrivacyNotice
              && RawString(disclosures["entitlementNotice"]) == domainDisclosures.EntitlementNotice
              && RawString(disclosures["syntheticOnlyNotice"]) == domainDisclosures.SyntheticOnlyNotice
              && RawString(disclosures["provenanceOnlyNotice"]) == domainDisclosures.ProvenanceOnlyNotice
              && RawString(disclosures["marathiDraftNotice"]) == domainDisclosures.MarathiDraftNotice,
              "all eleven statutory disclosure notices match verbatim");
        Check(domainDisclosures.StatutoryReceiptNotice.Contains("municipal revenue receipt only", StringComparison.Ordinal)
              && domainDisclosures.StatutoryReceiptNotice.Contains("does not confer legal ownership, title clearance", StringComparison.Ordinal)
              && domainDisclosures.StatutoryReceiptNotice.Contains("Maharashtra Municipal Corporations Act 1949", StringComparison.Ordinal),
              "statutory receipt notice preserves the revenue-receipt boundary");
        var provenance = MunicipalTaxProvenance.Synthetic();
        Check(provenance.NotLive && provenance.Kind == MunicipalTaxLimits.SyntheticProvenanceKind
              && provenance.SourceRightsStatus == MunicipalTaxLimits.SourceRightsNotApproved,
              "synthetic provenance fails closed with source rights not approved");

        // ---- Fixture fidelity: all four accepted Pune/PMC-PCMC records. ----
        var fixtures = contract["municipalTaxFixtures"]!.AsArray();
        Check(fixtures.Count == 4, "contract carries exactly four municipal tax fixtures");
        foreach (var fixture in fixtures)
        {
            var ptin = RawString(fixture!["ptin"])!;
            var authorityCode = RawString(fixture["authority"])!;
            var year = RawString(fixture["assessmentYear"])!;
            var statusCode = RawString(fixture["assessmentStatus"])!;
            var result = Validate(ptin: ptin, authority: authorityCode, year: year);
            Check(result.Valid && result.Query is not null,
                  "fixture PTIN validates: " + ptin);
            Check(result.Query!.Ptin == ptin
                  && MunicipalTaxWire.Code(result.Query.Authority) == authorityCode
                  && MunicipalTaxWire.Name(result.Query.Authority)
                      == RawString(contract["authorities"]!["names"]![authorityCode])
                  && result.Query.AssessmentYear == year
                  && result.Query.Operation == MunicipalTaxLimits.OperationAssessment,
                  "fixture query projection matches contract fields: " + ptin);

            var definition = AssessmentStatusCatalog.Resolve(statusCode);
            var receipts = fixture["receiptHistory"]!.AsArray().Select(receipt => new TaxReceipt(
                RawString(receipt!["challanNumber"])!, RawString(receipt["receiptDate"])!,
                RawInt(receipt["amountPaidInr"])!.Value, RawString(receipt["paymentMode"])!,
                RawString(receipt["status"])!, RawString(receipt["sourceRightsStatus"])!) ).ToArray();
            DuesBreakdown? dues = null;
            if (fixture["dues"] is JsonObject duesNode)
            {
                var arrears = RawInt(duesNode["arrearsPrincipalInr"])!.Value;
                var penalty = RawInt(duesNode["penaltyInr"])!.Value;
                var interest = RawInt(duesNode["interestInr"])!.Value;
                var rebate = RawInt(duesNode["rebateAppliedInr"])!.Value;
                dues = DuesBreakdown.From(arrears, penalty, interest, rebate);
                Check(dues.TotalOutstandingInr == RawInt(duesNode["totalOutstandingInr"])
                      && dues.Currency == MunicipalTaxLimits.CurrencyInr,
                      "dues breakdown arithmetic and currency match contract: " + ptin);
            }
            var assessment = new TaxAssessment(ptin, result.Query.Authority, year, definition.Status,
                RawBool(fixture["objectionFiled"])!.Value, RawString(fixture["objectionReference"]),
                RawString(fixture["lastBillDate"]), RawString(fixture["lastReceiptDate"]),
                RawInt(fixture["annualRateableValueInr"]), receipts, dues);
            Check(assessment.Ptin == ptin && assessment.Status == definition.Status
                  && assessment.ReceiptHistory.Count == receipts.Length
                  && (assessment.AnnualRateableValueInr is null) == (RawInt(fixture["annualRateableValueInr"]) is null)
                  && (assessment.Dues is null) == (fixture["dues"] is null),
                  "typed assessment preserves unknown-vs-zero for " + ptin);
            Check(MunicipalTaxIndicator.From(definition).IsClientSafe,
                  "fixture status indicator is non-color safe for " + ptin);
        }
        var clearedDues = DuesBreakdown.From(0, 0, 0, 0);
        var overdueDues = DuesBreakdown.From(24000, 2400, 1800, 0);
        var disputedDues = DuesBreakdown.From(18000, 0, 0, 0);
        Check(clearedDues.TotalOutstandingInr == 0 && overdueDues.TotalOutstandingInr == 28200
              && disputedDues.TotalOutstandingInr == 18000,
              "golden dues totals: cleared 0, overdue 28200, disputed 18000");

        // ---- Every accepted NET081 example is driven through the validator. ----
        var examples = contract["exactExamples"]!.AsArray();
        Check(examples.Count == 20, "contract carries twenty exact examples");
        foreach (var example in examples)
        {
            var id = RawString(example!["id"])!;
            var query = example["payload"]!["query"]!.AsObject();
            string? ptin = null, authority = null, year = null, lang = null;
            bool ptinPresent = query.ContainsKey("ptin");
            bool authorityPresent = query.ContainsKey("authority");
            bool yearPresent = query.ContainsKey("assessmentYear");
            bool langPresent = query.ContainsKey("lang");
            if (ptinPresent && IsString(query["ptin"])) ptin = RawString(query["ptin"]);
            if (authorityPresent && IsString(query["authority"])) authority = RawString(query["authority"]);
            if (yearPresent && IsString(query["assessmentYear"])) year = RawString(query["assessmentYear"]);
            if (langPresent && IsString(query["lang"])) lang = RawString(query["lang"]);
            var unknown = query.Select(entry => entry.Key)
                .Where(key => !MunicipalTaxLimits.RequestFields.Contains(key, StringComparer.Ordinal))
                .ToArray();
            var result = MunicipalTaxValidator.Validate(new MunicipalTaxQueryRequest(
                ptin, ptinPresent, authority, authorityPresent, year, yearPresent,
                lang, langPresent, RawString(example["op"]), unknown));
            if (RawBool(example["expect"]!["valid"]) is true)
            {
                Check(result.Valid && result.Query is not null, "example accepted: " + id);
            }
            else
            {
                var expectedCode = RawString(example["expect"]!["errorCode"])!;
                var rejected = new[] { ptin, authority, year, lang }
                    .Where(v => !string.IsNullOrEmpty(v)).Select(v => v!).ToArray();
                CheckDenied("example rejected: " + id, result, expectedCode, rejected);
            }
        }

        // ---- Explicit hostile identifiers and injection attempts. ----
        foreach (var badPtin in new[]
        {
            "TAX00000001", "ptin00000001", "PTIN0000001", "PTIN000000001", "PTIN0000000A",
            "PTIN0000001/../etc", "PTIN0000';--", "PTIN00000\u0001", " PTIN00000001",
            "PTIN%2000000001", "<PTIN00000001>",
        })
            CheckDenied("malformed PTIN rejected: " + badPtin,
                Validate(ptin: badPtin), MunicipalTaxErrorCodes.InvalidPtin, badPtin);
        CheckDenied("non-string PTIN rejected",
            Validate(ptin: null), MunicipalTaxErrorCodes.InvalidPtin);
        CheckDenied("absent PTIN rejected",
            Validate(ptin: null, ptinPresent: false), MunicipalTaxErrorCodes.InvalidPtin);
        CheckDenied("well-formed unknown PTIN rejected",
            Validate(ptin: "PTIN00000099"), MunicipalTaxErrorCodes.UnknownPtin, "PTIN00000099");

        foreach (var badAuthority in new[] { "MUMBAI", "pmc", "PMC<script>", "PMC'; DROP TABLE--", "" })
            CheckDenied("unsupported authority rejected: " + badAuthority,
                Validate(authority: badAuthority), MunicipalTaxErrorCodes.UnsupportedAuthority, badAuthority);
        CheckDenied("absent authority rejected",
            Validate(authority: null, authorityPresent: false), MunicipalTaxErrorCodes.UnsupportedAuthority);

        foreach (var badYear in new[] { "2025-99", "2019-20", "2027-28", "2025/26", "2025-26' OR 1=1" })
            CheckDenied("invalid assessment year rejected: " + badYear,
                Validate(year: badYear), MunicipalTaxErrorCodes.InvalidAssessmentYear, badYear);
        CheckDenied("absent assessment year rejected",
            Validate(year: null, yearPresent: false), MunicipalTaxErrorCodes.InvalidAssessmentYear);

        foreach (var badLocale in new[] { "hi-IN", "hi", "ta-IN", "malformed tag", "en<script>", "" })
            CheckDenied("unsupported locale rejected: " + badLocale,
                Validate(lang: badLocale, langPresent: true), MunicipalTaxErrorCodes.InvalidLocale, badLocale);

        foreach (var privateField in MunicipalTaxLimits.PrivateFields)
            CheckDenied("private field rejected: " + privateField,
                Validate(unknown: [privateField]), MunicipalTaxErrorCodes.PrivateFieldsPresent, privateField);
        foreach (var assertion in MunicipalTaxLimits.SourceRightsAssertionFields)
            CheckDenied("source-rights assertion denied: " + assertion,
                Validate(unknown: [assertion]), MunicipalTaxErrorCodes.SourceRightsDenied, assertion);
        foreach (var mutation in MunicipalTaxLimits.MutationAssertionFields)
            CheckDenied("mutation assertion rejected: " + mutation,
                Validate(unknown: [mutation]), MunicipalTaxErrorCodes.InvalidQuery, mutation);
        Check(Validate(unknown: ["ignored-benign-key"]).Valid,
              "truly unknown keys are ignored without echo");

        CheckDenied("oversized locale rejected",
            Validate(lang: new string('a', MunicipalTaxLimits.MaxTextLength + 1), langPresent: true),
            MunicipalTaxErrorCodes.InvalidPayloadSize);
        CheckDenied("oversized unknown-field set rejected",
            Validate(unknown: Enumerable.Range(0, MunicipalTaxLimits.MaxUnknownFields + 1)
                .Select(i => "k" + i).ToArray()),
            MunicipalTaxErrorCodes.InvalidPayloadSize);
        CheckDenied("null request rejected",
            MunicipalTaxValidator.Validate(null), MunicipalTaxErrorCodes.InvalidQuery);
        CheckDenied("unknown operation rejected",
            Validate(operation: "GET_ALL_RECORDS"), MunicipalTaxErrorCodes.InvalidQuery);

        var defaultOperation = Validate(operation: null);
        var duesOperation = Validate(operation: MunicipalTaxLimits.OperationDues);
        Check(defaultOperation.Valid && defaultOperation.Query!.Operation == MunicipalTaxLimits.OperationAssessment,
              "absent operation defaults to GET_TAX_ASSESSMENT");
        Check(duesOperation.Valid && duesOperation.Query!.Operation == MunicipalTaxLimits.OperationDues,
              "GET_TAX_DUES operation is accepted");

        return checks;
    }
}
