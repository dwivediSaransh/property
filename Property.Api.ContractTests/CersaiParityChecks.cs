using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Property.Api.Domain;

// MHP-NET-090: focused parity proof that the accepted NET086 CERSAI preview
// contract, the live NET089 numeric-loopback wire, the read-only web
// verification-trust badge vocabulary and the mobile encumbrance/CERSAI view
// model reconcile on closed codes, non-color indicators and statutory
// disclosures. No live CERSAI portal, source-right, title, legal, identity,
// persistence, payment, device or client cutover is exercised; every input is
// the accepted local synthetic fixture or the frozen client vocabulary.
public static class CersaiParityChecks
{
    private const string SecurityInterestRoute = "/property/preview/encumbrance/cersai";
    private const string ChargesRoute = "/property/preview/encumbrance/charges";
    private const string ContractRelativePath = "contracts/api-preview/CERSAI_SECURITY_INTEREST_PREVIEW_CONTRACT.json";
    private const string WebVerificationTrustRelativePath = ".property-parity/apps/property/src/app/verification-trust.ts";
    private const string WebListingDetailRelativePath = ".property-parity/apps/property/src/app/listing-detail.ts";
    private const string MobileAdapterRelativePath = ".property-parity/apps/property-mobile/src/mobile-view.adapter.ts";
    private const string WebCleanClaim = "No Active Encumbrance Recorded";

    private static readonly string[] ForbiddenPromises =
    [
        "cleanTitle",
        "marketableTitle",
        "litigationCleared",
        "courtClearance",
        "litigationFree",
        "encumbranceFree",
        "ownershipConfirmed",
        "verifiedOwnership",
        "titleVerified",
    ];

    private static readonly Regex ForbiddenPromisePhrase = new(
            @"\b(clean\s+title|marketable\s+title|litigation[\s-]*free|litigation\s+cleared|ownership\s+confirmed|verified\s+ownership|title\s+verified|encumbrance[\s-]*free)\b",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        private static readonly Regex NegationContext = new(
            @"\b(not|no|never|does not|do not|without|absence of|is not|are not|isn't|aren't|never a guarantee)\b",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public static async Task<int> RunAsync(HttpClient client, CancellationToken cancellationToken = default)
    {
        int checks = 0;
        void Check(bool condition, string label)
        {
            if (!condition) throw new InvalidOperationException(label);
            checks++;
            Console.WriteLine($"PASS {label}");
        }

        var contract = LoadContract(cancellationToken);
        var webTrust = await ReadRepoFileAsync(WebVerificationTrustRelativePath, cancellationToken);
        var webListing = await ReadRepoFileAsync(WebListingDetailRelativePath, cancellationToken);
        var mobileAdapter = await ReadRepoFileAsync(MobileAdapterRelativePath, cancellationToken);

        AssertStaticParity(contract, webTrust, webListing, mobileAdapter, Check);
        await AssertLiveParityAsync(client, contract, Check, cancellationToken);
        return checks;
    }

    private static void AssertStaticParity(
        JsonObject contract,
        string webTrust,
        string webListing,
        string mobileAdapter,
        Action<bool, string> check)
    {
        // ---- Contract identity, boundary and operation surface --------------
        check(contract["contract"]?.GetValue<string>() == CersaiLimits.Contract
              && contract["version"]?.GetValue<int>() == 1
              && contract["story"]?.GetValue<string>() == CersaiLimits.ContractStory
              && contract["languageNeutral"]?.GetValue<bool>() == true
              && contract["boundary"]?["runtimeEndpointInThisSlice"]?.GetValue<bool>() == false,
            "NET086 contract identity and deferred-runtime boundary are intact");

        var operations = contract["operations"]!.AsArray();
        var securityOperation = operations.Single(item => item!["id"]?.GetValue<string>() == CersaiLimits.OperationSecurityInterest);
        var chargesOperation = operations.Single(item => item!["id"]?.GetValue<string>() == CersaiLimits.OperationCharges);
        check(operations.Count == 2
              && securityOperation!["method"]!.GetValue<string>() == "GET"
              && securityOperation!["path"]!.GetValue<string>() == SecurityInterestRoute
              && chargesOperation!["method"]!.GetValue<string>() == "GET"
              && chargesOperation!["path"]!.GetValue<string>() == ChargesRoute,
            "contract declares exactly the two CERSAI GET operations with their routes");

        // ---- Closed catalogs reconcile with the mobile union types -----------
        var contractSatisfaction = StringArray(contract["satisfactionStatusCatalog"], "satisfactionStatusCatalog", "code");
        var mobileSatisfaction = ExtractUnion(mobileAdapter, "CersaiSatisfactionStatus");
        check(contractSatisfaction.SequenceEqual(CersaiLimits.SatisfactionStatuses),
            "contract satisfaction catalog equals the closed .NET set in order");
        check(mobileSatisfaction.SequenceEqual(contractSatisfaction),
            "mobile CERSAI satisfaction union equals the contract catalog exactly");

        var contractChargeTypes = StringArray(contract["chargeTypeCatalog"], "chargeTypeCatalog", "code");
        var mobileChargeTypes = ExtractUnion(mobileAdapter, "CersaiChargeTypeCode");
        check(contractChargeTypes.ToHashSet(StringComparer.Ordinal).SetEquals(mobileChargeTypes.ToHashSet(StringComparer.Ordinal))
              && contractChargeTypes.Length == mobileChargeTypes.Length,
            "mobile CERSAI charge-type union equals the contract closed set without extras");

        var contractCategories = StringArray(contract["assetCategoryCatalog"], "assetCategoryCatalog", "code");
        var mobileCategories = ExtractUnion(mobileAdapter, "CersaiAssetCategoryCode");
        check(contractCategories.All(code => mobileCategories.Contains(code, StringComparer.Ordinal))
              && mobileCategories.Except(contractCategories, StringComparer.Ordinal).SequenceEqual(["UNAVAILABLE"]),
            "mobile CERSAI asset categories add only the documented UNAVAILABLE fail-closed code");

        var contractCoverage = ExtractQuotedUnion(securityOperation!["responseEnvelope"]!["coverage"]!["state"]!.GetValue<string>());
        var mobileCoverage = ExtractUnion(mobileAdapter, "CersaiCoverageState");
        check(contractCoverage.SequenceEqual(mobileCoverage)
              && contractCoverage.SequenceEqual(CersaiLimits.CoverageStates),
            "mobile CERSAI coverage union equals the contract and .NET closed states");

        var contractLenders = StringValues(contract["anonymizedLenderCatalog"]?["closedCodes"], "anonymizedLenderCatalog.closedCodes");
        var mobileLenders = ExtractUnion(mobileAdapter, "CersaiAnonymizedLenderCode");
        check(contractLenders.All(code => mobileLenders.Contains(code, StringComparer.Ordinal))
              && mobileLenders.Except(contractLenders, StringComparer.Ordinal).SequenceEqual(["LENDER_UNAVAILABLE"]),
            "mobile CERSAI lender codes add only the documented LENDER_UNAVAILABLE fail-closed code");

        // ---- Non-color indicators: contract, mobile switch and mobile model --
        var indicators = contract["nonColorIndicators"]!.AsArray().Select(item => item!.AsObject()).ToArray();
        check(indicators.Length == 4, "contract publishes the closed four-entry non-color indicator catalog");
        foreach (var indicator in indicators)
        {
            var code = indicator["status"]!.GetValue<string>();
            var symbol = indicator["symbol"]!.GetValue<string>();
            var shape = indicator["shape"]!.GetValue<string>();
            var aria = indicator["ariaLabel"]!.GetValue<string>();
            check(indicator["colorAlone"]!.GetValue<bool>() == false,
                "contract indicator " + code + " is never color-alone");
            check(CersaiLimits.SatisfactionStatuses.Contains(code, StringComparer.Ordinal),
                "contract indicator " + code + " is a closed satisfaction code");
            check(CersaiLimits.IndicatorShapes.Contains(shape, StringComparer.Ordinal),
                "contract indicator " + code + " uses a closed shape");

            var block = code switch
            {
                "ACTIVE" => SwitchBlock(mobileAdapter, "case 'ACTIVE':", "case 'SATISFIED':"),
                "SATISFIED" => SwitchBlock(mobileAdapter, "case 'SATISFIED':", "case 'PARTIALLY_SATISFIED':"),
                "PARTIALLY_SATISFIED" => SwitchBlock(mobileAdapter, "case 'PARTIALLY_SATISFIED':", "case 'NOT_INDEXED':"),
                "NOT_INDEXED" => SwitchBlock(mobileAdapter, "case 'NOT_INDEXED':", "isUnavailable: true,"),
                _ => throw new InvalidOperationException("Unknown indicator status: " + code),
            };
            check(block.Contains("colorAlone: false", StringComparison.Ordinal),
                "mobile " + code + " badge is never color-alone");
            check(block.Contains(aria, StringComparison.Ordinal),
                "mobile " + code + " badge carries the contract aria label");
            check(block.Contains("shape: '" + shape + "'", StringComparison.Ordinal),
                "mobile " + code + " badge uses the contract shape " + shape);
            check(block.Contains("symbol: '" + MobileSymbol(code) + "'", StringComparison.Ordinal),
                "mobile " + code + " badge carries the non-color symbol " + MobileSymbol(code));
        }

        check(mobileAdapter.Contains("readonly colorAlone: false;", StringComparison.Ordinal)
              && mobileAdapter.Contains("readonly indicatorText: string;", StringComparison.Ordinal),
            "mobile CERSAI non-color badge model forbids color-alone and carries indicator text");
        foreach (var text in new[]
                 {
                     "Non-color indicator: alert (!, shape: triangle, colorAlone: false)",
                     "Non-color indicator: check (✓, shape: check, colorAlone: false)",
                     "Non-color indicator: alert (~, shape: half-circle, colorAlone: false)",
                     "Non-color indicator: alert (?, shape: square, colorAlone: false)",
                 })
        {
            check(mobileAdapter.Contains(text, StringComparison.Ordinal),
                "mobile publishes the non-color indicator text: " + text);
        }

        // The mobile EncumbranceStatus is the closed five-state model; CLEAR is
        // used only for a recorded SATISFIED charge with an explicit not-clean-
        // title caveat, and never for NOT_INDEXED/missing data.
        var mobileEncumbrance = ExtractUnion(mobileAdapter, "EncumbranceStatus");
        check(mobileEncumbrance.SequenceEqual(["CLEAR", "MORTGAGED", "UNASSESSED", "UNAVAILABLE", "OFFLINE"]),
            "mobile EncumbranceStatus is the closed five-state model");
        check(!contractSatisfaction.Contains("CLEAR", StringComparer.Ordinal),
            "the contract satisfaction catalog never projects mobile CLEAR as a satisfaction status");

        var activeBlock = SwitchBlock(mobileAdapter, "case 'ACTIVE':", "case 'SATISFIED':");
        var satisfiedBlock = SwitchBlock(mobileAdapter, "case 'SATISFIED':", "case 'PARTIALLY_SATISFIED':");
        var partialBlock = SwitchBlock(mobileAdapter, "case 'PARTIALLY_SATISFIED':", "case 'NOT_INDEXED':");
        var notIndexedBlock = SwitchBlock(mobileAdapter, "case 'NOT_INDEXED':", "isUnavailable: true,");
        check(activeBlock.Contains("encumbranceStatus: 'MORTGAGED'", StringComparison.Ordinal),
            "mobile ACTIVE maps to MORTGAGED, never CLEAR");
        check(satisfiedBlock.Contains("encumbranceStatus: 'CLEAR'", StringComparison.Ordinal)
              && satisfiedBlock.Contains("recorded fact only; not clean title", StringComparison.Ordinal),
            "mobile SATISFIED maps to CLEAR only as a recorded fact with a not-clean-title caveat");
        check(partialBlock.Contains("encumbranceStatus: 'MORTGAGED'", StringComparison.Ordinal),
            "mobile PARTIALLY_SATISFIED maps to MORTGAGED with a residual charge");
        check(notIndexedBlock.Contains("encumbranceStatus: 'UNAVAILABLE'", StringComparison.Ordinal)
              && notIndexedBlock.Contains("FAILS CLOSED", StringComparison.Ordinal),
            "mobile NOT_INDEXED maps to UNAVAILABLE and fails closed, never CLEAR");
        var cersaiBadgeStart = mobileAdapter.IndexOf("function buildCersaiStatusBadge", StringComparison.Ordinal);
                var cersaiBadgeEnd = mobileAdapter.IndexOf("switch (status)", cersaiBadgeStart, StringComparison.Ordinal);
                check(cersaiBadgeStart >= 0 && cersaiBadgeEnd > cersaiBadgeStart
                      && mobileAdapter[cersaiBadgeStart..cersaiBadgeEnd].Contains("encumbranceStatus: 'OFFLINE'", StringComparison.Ordinal),
                    "mobile offline CERSAI lookup maps to OFFLINE and fails closed");

        // ---- Web verification-trust vocabulary parity -----------------------
        var webForbidden = ExtractStringArray(webTrust, "FORBIDDEN_VERIFICATION_PROMISES");
        check(webForbidden.Length == ForbiddenPromises.Length
              && ForbiddenPromises.All(promise => webForbidden.Contains(promise, StringComparer.Ordinal)),
            "web verification trust forbids the same closed nine-promise set");
        check(webTrust.Contains("containsFakeVerificationPromise", StringComparison.Ordinal)
              && webTrust.Contains("sanitizeVerificationPromise", StringComparison.Ordinal),
            "web verification trust ships the promise guard and sanitizer");
        check(webTrust.Contains("Mandatory statutory disclosure: Legal disclaimers cannot be bypassed, dismissed, or hidden", StringComparison.Ordinal)
              && contract["legalBoundaryDisclosures"]?["mandatoryDisclosureNotice"]?.GetValue<string>()
                  == "Mandatory statutory disclosure: Legal disclaimers cannot be bypassed, dismissed, or hidden in accordance with Maharashtra property disclosure requirements.",
            "web mandatory-disclosure notice is byte-identical to the contract notice");

        var webLd07 = ExtractWebLd07(webTrust);
        check(webLd07.Contains("informational and is not legal advice", StringComparison.Ordinal)
              && webLd07.Contains("draft-pending human linguistic and legal review", StringComparison.Ordinal)
              && webLd07.Contains("only English", StringComparison.Ordinal),
            "web LD-07 carries the informational/no-legal-advice and draft-pending language parity");
        AssertSharedClauses(
            webLd07,
            contract["legalBoundaryDisclosures"]!["legalAdviceNotice"]!.GetValue<string>(),
            ["informational and is not legal advice", "draft-pending human linguistic and legal review", "only English"],
            "web LD-07 and contract legalAdviceNotice", check);

        var webCleanCaveat = "No active boja or tagai entry found in available records. Absence of recorded charge is not title guarantee.";
        check(webListing.Contains(WebCleanClaim, StringComparison.Ordinal)
              && webListing.Contains(webCleanCaveat, StringComparison.Ordinal),
            "web listing-detail pairs its clean-claim title with the absence-of-record non-guarantee caveat");
        check(!ContainsUnnegatedForbiddenPromise(webCleanCaveat),
            "web clean-claim caveat is fully negated and not a forbidden promise");
        check(!webTrust.Contains(WebCleanClaim, StringComparison.Ordinal)
              && !webListing.Contains("encumbranceFree: true", StringComparison.Ordinal),
            "web client vocabulary does not project an encumbrance-free promise");

        var webUnindexed = "Encumbrance and mutation details are unavailable for unindexed blocks.";
        check(webListing.Contains(webUnindexed, StringComparison.Ordinal)
              && Regex.IsMatch(webListing, "shape: 'square'"),
            "web listing-detail fail-closed encumbrance fallback uses a square non-color indicator and statutory notice");
        check(IndicatorByStatus(contract, "NOT_INDEXED")["shape"]!.GetValue<string>() == "square",
            "contract NOT_INDEXED uses the same square fail-closed shape as the web fallback");

        // ---- Mobile statutory parity ----------------------------------------
        var mobileStrict = ExtractSingleQuotedStringContaining(mobileAdapter, "Strict Zero-Defect Non-Coercion Rule");
        check(mobileStrict == contract["legalBoundaryDisclosures"]?["strictZeroDefectNotice"]?.GetValue<string>(),
            "mobile strict zero-defect notice is byte-identical to the contract notice");
        var mobileEc = ExtractSingleQuotedStringContaining(mobileAdapter, "Statutory Caveat: Encumbrance Certificate (EC / Form 15)");
        check(mobileEc == contract["legalBoundaryDisclosures"]?["ecScopeNotice"]?.GetValue<string>(),
            "mobile EC / Form 15 caveat is byte-identical to the contract notice");

        var mobileSarfaesi = ExtractSingleQuotedStringContaining(mobileAdapter, "Registration of security interest with CERSAI is a statutory record");
        AssertSharedClauses(
            mobileSarfaesi,
            contract["legalBoundaryDisclosures"]!["sarfaesiRegistrationNotice"]!.GetValue<string>(),
            ["does NOT certify title", "marketable title", "ownership", "valuation", "priority", "enforceability", "freedom from other encumbrances"],
            "mobile and contract SARFAESI non-certification clauses", check);
        var mobileNoClean = ExtractSingleQuotedStringContaining(mobileAdapter, "A CERSAI search showing a satisfied charge or no registered charge");
        AssertSharedClauses(
            mobileNoClean,
            contract["legalBoundaryDisclosures"]!["noCleanEncumbranceNotice"]!.GetValue<string>(),
            ["not proof of an unencumbered property", "Unregistered equitable mortgages", "statutory or tax liens", "revenue (RoR / 7-12) entries are not certified"],
            "mobile and contract no-clean-encumbrance clauses", check);
        var mobileNotIndexed = ExtractSingleQuotedStringContaining(mobileAdapter, "An unindexed, invalid, unavailable, or offline CERSAI lookup fails closed");
        AssertSharedClauses(
            mobileNotIndexed,
            contract["legalBoundaryDisclosures"]!["notIndexedFailClosedNotice"]!.GetValue<string>(),
            ["fails closed", "NOT_INDEXED / UNAVAILABLE", "never", "satisfied", "clear", "no-charge"],
            "mobile and contract fail-closed-not-indexed clauses", check);
        var mobileDrt = ExtractSingleQuotedStringContaining(mobileAdapter, "Debt Recovery Tribunal (DRT / DRAT financial encumbrance) and SARFAESI section 13");
        check(mobileDrt.Contains("DRT / DRAT", StringComparison.Ordinal)
              && mobileDrt.Contains("SARFAESI section 13", StringComparison.Ordinal)
              && mobileDrt.Contains("excluded", StringComparison.Ordinal),
            "mobile DRT/DRAT and SARFAESI section 13 exclusion is explicit");
        check(contract["statutoryCaveats"]!.AsArray().Any(item => item!.GetValue<string>().Contains("SARFAESI section 13", StringComparison.Ordinal))
              && contract["statutoryCaveats"]!.AsArray().Any(item => item!.GetValue<string>().Contains("DRT / DRAT", StringComparison.Ordinal))
              && contract["legalBoundaryDisclosures"]?["drtExclusionNotice"]?.GetValue<string>() == CersaiLimits.DrtExclusionNotice,
            "contract statutory caveats and DRT exclusion notice carry the DRT/DRAT and section 13 exclusion");
        var mobilePrivacy = ExtractSingleQuotedStringContaining(mobileAdapter, "Lenders are closed anonymized codes only");
        AssertSharedClauses(
            mobilePrivacy,
            contract["legalBoundaryDisclosures"]!["privacyNotice"]!.GetValue<string>(),
            ["anonymized", "IFSC", "document image", "returned or logged"],
            "mobile and contract lender-anonymization/privacy clauses", check);

        // ---- Contract fixture and example integrity --------------------------
        var assets = contract["cersaiSecurityInterestFixtures"]!.AsArray().Select(item => item!.AsObject()).ToArray();
        check(assets.Length == 3, "contract publishes three synthetic CERSAI asset fixtures");
        foreach (var asset in assets)
        {
            var assetId = asset["assetId"]!.GetValue<string>();
            check(assetId.Length == CersaiLimits.AssetIdLength
                  && Regex.IsMatch(assetId, CersaiLimits.AssetIdPattern)
                  && CersaiLimits.AllowedFixtureIds.Contains(assetId, StringComparer.Ordinal),
                "fixture asset id " + assetId + " is well-formed and allow-listed");
            check(asset["coverageState"]!.GetValue<string>() is CersaiLimits.CoverageRecorded or CersaiLimits.CoverageNotIndexed or CersaiLimits.CoverageUnavailable,
                "fixture " + assetId + " uses a closed coverage state");
            check(asset["sourceRightsStatus"]!.GetValue<string>() == CersaiLimits.SourceRightsNotApproved,
                "fixture " + assetId + " keeps NOT_APPROVED synthetic source rights");
            foreach (var item in asset["securityInterests"]!.AsArray().Select(entry => entry!.AsObject()))
                AssertSecurityFixture(item, assetId, check);
        }

        var chargeFixtures = contract["chargeFixtures"]!.AsArray().Select(item => item!.AsObject()).ToArray();
        check(chargeFixtures.Length == 4, "contract publishes four synthetic charge-register fixtures");
        foreach (var fixture in chargeFixtures)
            AssertChargeFixture(fixture, check);

        var contractForScan = new JsonObject
        {
            ["satisfactionStatusCatalog"] = contract["satisfactionStatusCatalog"]?.DeepClone(),
            ["chargeTypeCatalog"] = contract["chargeTypeCatalog"]?.DeepClone(),
            ["assetCategoryCatalog"] = contract["assetCategoryCatalog"]?.DeepClone(),
            ["anonymizedLenderCatalog"] = contract["anonymizedLenderCatalog"]?.DeepClone(),
            ["cersaiSecurityInterestFixtures"] = contract["cersaiSecurityInterestFixtures"]?.DeepClone(),
            ["chargeFixtures"] = contract["chargeFixtures"]?.DeepClone(),
            ["nonColorIndicators"] = contract["nonColorIndicators"]?.DeepClone(),
            ["legalBoundaryDisclosures"] = contract["legalBoundaryDisclosures"]?.DeepClone(),
            ["statutoryCaveats"] = contract["statutoryCaveats"]?.DeepClone(),
        };
        foreach (var example in contract["exactExamples"]!.AsArray().Where(item => item!["direction"]!.GetValue<string>() == "response"))
        {
            var goldenId = example!["id"]!.GetValue<string>();
            contractForScan["golden_" + goldenId] = example!["payload"]?.DeepClone();
        }
        // Only response-bearing content is scanned for forbidden promises; request
        // examples intentionally name rejected private fields and provenance notes
        // may quote the forbidden vocabulary as a vocabulary name.
        AssertNoForbiddenContent(contractForScan, "NET086 contract response content", check);

        var examples = contract["exactExamples"]!.AsArray().Select(item => item!.AsObject()).ToArray();
        check(examples.Length == 18, "NET086 publishes 18 exact examples (5 requests, 10 rejections, 3 responses)");
        var requestExamples = examples.Where(example => example["direction"]!.GetValue<string>() == "request").ToArray();
        var responseExamples = examples.Where(example => example["direction"]!.GetValue<string>() == "response").ToArray();
        check(requestExamples.Count(example => example["expect"]!.AsObject()["valid"]!.GetValue<bool>()) == 5,
            "five request examples are valid");
        check(requestExamples.Count(example => !example["expect"]!.AsObject()["valid"]!.GetValue<bool>()) == 10,
            "ten request examples are rejected");
        check(responseExamples.Length == 3, "three response goldens are published");
        foreach (var rejection in requestExamples.Where(example => !example["expect"]!.AsObject()["valid"]!.GetValue<bool>()))
        {
            var expect = rejection["expect"]!.AsObject();
            var code = expect["errorCode"]!.GetValue<string>();
            check(CersaiErrorCodes.All.Contains(code, StringComparer.Ordinal),
                "rejection " + rejection["id"] + " uses a closed contract code");
            check(expect["status"]!.GetValue<int>() is 400 or 403 or 404,
                "rejection " + rejection["id"] + " carries a bounded error status");
            check(expect["noEcho"]!.GetValue<bool>(), "rejection " + rejection["id"] + " requires no echo");
        }
        foreach (var golden in responseExamples)
        {
            var expect = golden["expect"]!.AsObject();
            check(expect["contentType"]?.GetValue<string>() == "application/json; charset=utf-8",
                "response golden " + golden["id"] + " pins the JSON charset content type");
            var payload = golden["payload"]!.AsObject();
            var legal = contract["legalBoundaryDisclosures"]!.AsObject();
            if (payload["disclosures"] is JsonObject goldenDisclosures)
            {
                foreach (var pair in goldenDisclosures)
                {
                    check(legal.TryGetPropertyValue(pair.Key, out var canonical)
                          && canonical?.GetValue<string>() == pair.Value?.GetValue<string>(),
                        "response golden " + golden["id"] + " disclosure " + pair.Key + " is verbatim contract copy");
                }
            }
        }
    }

    private static void AssertSecurityFixture(JsonObject item, string assetId, Action<bool, string> check)
    {
        var status = item["satisfactionStatus"]!.GetValue<string>();
        check(CersaiLimits.ChargeTypes.Contains(item["chargeType"]!.GetValue<string>(), StringComparer.Ordinal),
            "security fixture " + assetId + "/" + item["chargeId"] + " uses a closed charge type");
        check(CersaiLimits.SatisfactionStatuses.Contains(status, StringComparer.Ordinal),
            "security fixture " + assetId + "/" + item["chargeId"] + " uses a closed satisfaction status");
        check(CersaiLimits.LenderCodes.Contains(item["lenderCode"]!.GetValue<string>(), StringComparer.Ordinal),
            "security fixture " + assetId + "/" + item["chargeId"] + " uses a closed anonymized lender code");
        check(item["sourceRightsStatus"]!.GetValue<string>() == CersaiLimits.SourceRightsNotApproved,
            "security fixture " + assetId + "/" + item["chargeId"] + " keeps NOT_APPROVED source rights");
        check(item["registrationDate"] is not null
              && Regex.IsMatch(item["registrationDate"]!.GetValue<string>(), @"^\d{4}-\d{2}-\d{2}$"),
            "security fixture " + assetId + "/" + item["chargeId"] + " has an ISO registration date");
        check(item["registrationNumber"] is not null
              && Regex.IsMatch(item["registrationNumber"]!.GetValue<string>(), @"^CERSAI-\d{4}-\d{6}$"),
            "security fixture " + assetId + "/" + item["chargeId"] + " has a CERSAI registration number");
        check(item["chargeAmountINR"] is not null
              && item["chargeAmountINR"]!.GetValue<string>().Length > 0
              && item["chargeAmountINR"]!.GetValue<string>().All(char.IsDigit),
            "security fixture " + assetId + "/" + item["chargeId"] + " carries a numeric string amount");
        check((status == CersaiLimits.SatisfactionSatisfied) == (item["satisfactionDate"] is not null),
            "security fixture " + assetId + "/" + item["chargeId"] + " carries a satisfaction date exactly for SATISFIED");
    }

    private static void AssertChargeFixture(JsonObject item, Action<bool, string> check)
    {
        var status = item["satisfactionStatus"]!.GetValue<string>();
        var isPlaceholder = status == CersaiLimits.SatisfactionNotIndexed;
        check(item["assetId"] is not null
              && CersaiLimits.AllowedFixtureIds.Contains(item["assetId"]!.GetValue<string>(), StringComparer.Ordinal),
            "charge fixture asset id is allow-listed");
        check(item["surveyNumber"] is not null
              && CersaiLimits.AllowedSurveyValues.Contains(item["surveyNumber"]!.GetValue<string>(), StringComparer.Ordinal),
            "charge fixture survey number is on the allow-list");
        check(CersaiLimits.SatisfactionStatuses.Contains(status, StringComparer.Ordinal),
            "charge fixture uses a closed satisfaction status");
        check(item["nonColorIndicator"] is not null
              && item["nonColorIndicator"]!.GetValue<string>() == SymbolForStatus(status),
            "charge fixture " + (item["chargeId"]?.GetValue<string>() ?? "placeholder") + " carries the non-color symbol for its status");
        check(item["sourceRightsStatus"]!.GetValue<string>() == CersaiLimits.SourceRightsNotApproved,
            "charge fixture keeps NOT_APPROVED source rights");
        check((status == CersaiLimits.SatisfactionSatisfied) == (item["satisfactionDate"] is not null),
            "charge fixture carries a satisfaction date exactly for SATISFIED");
        if (isPlaceholder)
        {
            check(item["chargeId"] is null && item["chargeType"] is null && item["lenderCode"] is null && item["registrationDate"] is null,
                "NOT_INDEXED charge fixture is an empty placeholder with no fabricated charge fields");
        }
        else
        {
            check(item["chargeId"] is not null
                  && Regex.IsMatch(item["chargeId"]!.GetValue<string>(), @"^CHG-\d{4}-[A-Z0-9]{1,4}$"),
                "charged fixture " + item["chargeId"]!.GetValue<string>() + " has a bounded charge id");
            check(CersaiLimits.ChargeTypes.Contains(item["chargeType"]!.GetValue<string>(), StringComparer.Ordinal),
                "charged fixture " + item["chargeId"]!.GetValue<string>() + " uses a closed charge type");
            check(CersaiLimits.LenderCodes.Contains(item["lenderCode"]!.GetValue<string>(), StringComparer.Ordinal),
                "charged fixture " + item["chargeId"]!.GetValue<string>() + " uses a closed anonymized lender code");
            check(item["registrationDate"] is not null
                  && Regex.IsMatch(item["registrationDate"]!.GetValue<string>(), @"^\d{4}-\d{2}-\d{2}$"),
                "charged fixture " + item["chargeId"]!.GetValue<string>() + " has an ISO registration date");
        }
    }

    private static void AssertNoForbiddenContent(JsonNode? node, string label, Action<bool, string> check)
    {
        if (node is null)
        {
            check(false, label + " carries no JSON");
            return;
        }
        AssertNoForbiddenKeys(node, CersaiLimits.ForbiddenResponseFields.Concat(CersaiLimits.PrivateFields).Concat(CersaiLimits.MutationFields).Distinct(StringComparer.Ordinal).ToArray(), label, check);
        AssertNoForbiddenPromiseKeys(node, label, check);
        AssertNoUnnegatedPromises(node, label, check);
    }

    private static void AssertNoForbiddenKeys(JsonNode? node, string[] forbidden, string label, Action<bool, string> check)
    {
        if (node is JsonObject obj)
        {
            foreach (var (key, value) in obj)
            {
                check(!forbidden.Contains(key, StringComparer.Ordinal), label + " has no forbidden field " + key);
                AssertNoForbiddenKeys(value, forbidden, label + "." + key, check);
            }
        }
        else if (node is JsonArray array)
        {
            for (var index = 0; index < array.Count; index++)
                AssertNoForbiddenKeys(array[index], forbidden, label + "[" + index + "]", check);
        }
    }

    private static void AssertNoForbiddenPromiseKeys(JsonNode? node, string label, Action<bool, string> check)
    {
        if (node is JsonObject obj)
        {
            foreach (var (key, value) in obj)
            {
                check(!ForbiddenPromises.Contains(key, StringComparer.Ordinal), label + " has no forbidden promise key " + key);
                AssertNoForbiddenPromiseKeys(value, label + "." + key, check);
            }
        }
        else if (node is JsonArray array)
        {
            for (var index = 0; index < array.Count; index++)
                AssertNoForbiddenPromiseKeys(array[index], label + "[" + index + "]", check);
        }
    }

    private static void AssertNoUnnegatedPromises(JsonNode? node, string label, Action<bool, string> check)
    {
        if (node is JsonObject obj)
        {
            foreach (var (key, value) in obj)
            {
                AssertNoUnnegatedPromises(value, label + "." + key, check);
            }
        }
        else if (node is JsonArray array)
        {
            for (var index = 0; index < array.Count; index++)
                AssertNoUnnegatedPromises(array[index], label + "[" + index + "]", check);
        }
        else if (node is JsonValue value && value.TryGetValue<string>(out var text))
        {
            check(!ContainsUnnegatedForbiddenPromise(text),
                label + " contains no unnegated clean-title/marketable-title/encumbrance-free promise");
        }
    }

    private static void AssertSharedClauses(string left, string right, string[] clauses, string label, Action<bool, string> check)
    {
        foreach (var clause in clauses)
        {
            check(left.Contains(clause, StringComparison.Ordinal) && right.Contains(clause, StringComparison.Ordinal),
                label + " share clause: " + clause);
        }
    }

    private static async Task AssertLiveParityAsync(
        HttpClient client,
        JsonObject contract,
        Action<bool, string> check,
        CancellationToken cancellationToken)
    {
        var legal = contract["legalBoundaryDisclosures"]!.AsObject();
        var assets = contract["cersaiSecurityInterestFixtures"]!.AsArray().Select(item => item!.AsObject()).ToArray();
        var chargeFixtures = contract["chargeFixtures"]!.AsArray().Select(item => item!.AsObject()).ToArray();
        var examples = contract["exactExamples"]!.AsArray().Select(item => item!.AsObject()).ToArray();
        var responseExamples = examples.Where(example => example["direction"]!.GetValue<string>() == "response")
            .ToDictionary(example => example["id"]!.GetValue<string>(), example => example["payload"]!.AsObject());

        // Self-tests prove the forbidden-promise guard is live, not vacuous.
        check(ContainsUnnegatedForbiddenPromise("This property has clean title"),
            "parity guard flags an unnegated clean-title claim");
        var strictNotice = contract["legalBoundaryDisclosures"]?["strictZeroDefectNotice"]?.GetValue<string>();
        check(strictNotice is not null, "contract publishes the strict zero-defect notice");
        check(!ContainsUnnegatedForbiddenPromise(strictNotice!),
            "parity guard accepts the negated strict zero-defect notice");
        check(ContainsUnnegatedForbiddenPromise("marketable title is assured"),
            "parity guard flags an unnegated marketable-title claim");
        check(!ContainsUnnegatedForbiddenPromise("does not certify marketable title"),
            "parity guard accepts the negated SARFAESI non-certification clause");

        // ---- Exact golden parity for all three accepted response examples ----
        await AssertGoldenLiveAsync(client, SecurityInterestRoute, "assetId=CER-0000000001&lang=en",
            responseExamples["cersai-response-active"], legal, "live cersai-response-active", check, cancellationToken);
        await AssertGoldenLiveAsync(client, SecurityInterestRoute, "assetId=CER-0000000003&lang=en",
            responseExamples["cersai-response-not-indexed"], legal, "live cersai-response-not-indexed", check, cancellationToken);
        await AssertGoldenLiveAsync(client, ChargesRoute, "assetId=CER-0000000002&surveyNumber=88/412&lang=en",
            responseExamples["charges-response-satisfied-and-partial"], legal, "live charges-response-satisfied-and-partial", check, cancellationToken);

        // ---- Fixture parity: every asset and charge fixture on the live wire --
        foreach (var asset in assets)
        {
            var assetId = asset["assetId"]!.GetValue<string>();
            var (status, _, _, json) = await GetAsync(client, SecurityInterestRoute, "assetId=" + assetId + "&lang=en", cancellationToken);
            check(status == HttpStatusCode.OK && json is JsonObject, "live security-interest read for " + assetId + " returns 200 JSON");
            var wire = json!.AsObject();
            check(JsonNode.DeepEquals(wire["securityInterests"]?.DeepClone(), asset["securityInterests"]?.DeepClone()),
                "live security-interest wire equals the contract fixture for " + assetId);
            check(wire["coverage"]!["state"]!.GetValue<string>() == asset["coverageState"]!.GetValue<string>(),
                "live coverage state equals the contract fixture for " + assetId);

            foreach (var survey in new[] { "", asset["surveyNumber"]?.GetValue<string>() ?? "" })
            {
                var query = "assetId=" + assetId + (survey.Length == 0 ? "" : "&surveyNumber=" + Uri.EscapeDataString(survey)) + "&lang=en";
                var (chargeStatus, _, _, chargeJson) = await GetAsync(client, ChargesRoute, query, cancellationToken);
                check(chargeStatus == HttpStatusCode.OK && chargeJson is JsonObject, "live charges read for " + assetId + " returns 200 JSON");
                var chargeWire = chargeJson!.AsObject();
                var expected = chargeFixtures
                    .Where(fixture => fixture["assetId"]!.GetValue<string>() == assetId
                                      && fixture["chargeId"] is not null
                                      && (survey.Length == 0 || fixture["surveyNumber"]!.GetValue<string>() == survey))
                    .Select(fixture => (JsonNode?)fixture.DeepClone())
                    .ToArray();
                var actualCharges = chargeWire["charges"] is JsonArray chargeItems ? (JsonNode)chargeItems : null;
                check(JsonNode.DeepEquals(actualCharges, new JsonArray(expected)),
                    "live charges wire equals the contract charge fixtures for " + assetId
                    + (survey.Length == 0 ? " without survey scope" : " survey " + survey));
                check(chargeWire["coverage"]!["state"]!.GetValue<string>() == asset["coverageState"]!.GetValue<string>(),
                    "live charge coverage state equals the contract fixture for " + assetId);
            }
        }

        // ---- Indicator, provenance, gate and non-coercion parity on live wire -
        foreach (var assetId in new[] { "CER-0000000001", "CER-0000000002", "CER-0000000003" })
        {
            var (_, _, _, interestJson) = await GetAsync(client, SecurityInterestRoute, "assetId=" + assetId + "&lang=en", cancellationToken);
            var interests = interestJson!["securityInterests"]!.AsArray();
            foreach (var item in interests)
            {
                var entry = item!.AsObject();
                var status = entry["satisfactionStatus"]!.GetValue<string>();
                check(entry["nonColorIndicator"] is null,
                    "security-interest entry " + assetId + " keeps the closed nine-field projection (indicator derived, not duplicated)");
                check(CersaiLimits.SatisfactionStatuses.Contains(status, StringComparer.Ordinal),
                    "security-interest status " + status + " is a closed catalog code");
                check(entry["sourceRightsStatus"]!.GetValue<string>() == CersaiLimits.SourceRightsNotApproved,
                    "security-interest source rights stay NOT_APPROVED for " + assetId);
            }

            var (_, _, _, chargeJson) = await GetAsync(client, ChargesRoute, "assetId=" + assetId + "&lang=en", cancellationToken);
            var charges = chargeJson!["charges"]!.AsArray();
            foreach (var item in charges)
            {
                var entry = item!.AsObject();
                var status = entry["satisfactionStatus"]!.GetValue<string>();
                check(entry["nonColorIndicator"]!.GetValue<string>() == SymbolForStatus(status),
                    "charge non-color indicator equals the closed catalog symbol for " + status);
                check(CersaiLimits.SatisfactionStatuses.Contains(status, StringComparer.Ordinal),
                    "charge status " + status + " is a closed catalog code");
                check(entry["sourceRightsStatus"]!.GetValue<string>() == CersaiLimits.SourceRightsNotApproved,
                    "charge source rights stay NOT_APPROVED for " + assetId);
                check(!ForbiddenPromises.Contains(entry["chargeType"]?.GetValue<string>() ?? "", StringComparer.Ordinal),
                    "charge type " + entry["chargeType"] + " is not a forbidden verification promise");
            }
            check(!charges.Any(item => item?.AsObject()["satisfactionStatus"]?.GetValue<string>() == "CLEAR"),
                "live charges never project the mobile CLEAR state as a satisfaction status");
            check(!interests.Any(item => item?.AsObject()["satisfactionStatus"]?.GetValue<string>() == "CLEAR"),
                "live security interests never project the mobile CLEAR state as a satisfaction status");
        }

        // ---- Determinism and forged-header neutrality -------------------------
        var first = await GetAsync(client, SecurityInterestRoute, "assetId=CER-0000000001&lang=en", cancellationToken);
        var second = await GetAsync(client, SecurityInterestRoute, "assetId=CER-0000000001&lang=en", cancellationToken);
        check(first.Body == second.Body, "active CERSAI preview is byte-deterministic across repeated calls");
        var firstCharges = await GetAsync(client, ChargesRoute, "assetId=CER-0000000002&surveyNumber=88/412&lang=en", cancellationToken);
        var secondCharges = await GetAsync(client, ChargesRoute, "assetId=CER-0000000002&surveyNumber=88/412&lang=en", cancellationToken);
        check(firstCharges.Body == secondCharges.Body, "charge preview is byte-deterministic across repeated calls");

        var baseline = await GetAsync(client, ChargesRoute, "assetId=CER-0000000002&surveyNumber=88/412&lang=en", cancellationToken);
        var forged = await GetWithHeadersAsync(client, ChargesRoute,
            "assetId=CER-0000000002&surveyNumber=88/412&lang=en",
            new Dictionary<string, string>
            {
                ["x-role"] = "admin",
                ["x-grant-entitlement"] = "true",
                ["x-client-platform-extra"] = "mobile_app",
            }, cancellationToken);
        check(forged.Status == baseline.Status && forged.Body == baseline.Body,
            "forged client headers do not widen or reshape the synthetic preview body");

        // ---- Every success response carries the full closed disclosure set -----
        foreach (var (route, query) in new[]
                 {
                     (SecurityInterestRoute, "assetId=CER-0000000001&lang=en"),
                     (SecurityInterestRoute, "assetId=CER-0000000002&lang=mr-IN"),
                     (SecurityInterestRoute, "assetId=CER-0000000003&lang=en"),
                     (ChargesRoute, "assetId=CER-0000000001&surveyNumber=231/A/512&lang=en"),
                     (ChargesRoute, "assetId=CER-0000000002&lang=en"),
                     (ChargesRoute, "assetId=CER-0000000003&surveyNumber=17B/903&lang=en"),
                 })
        {
            var (_, contentType, body, json) = await GetAsync(client, route, query, cancellationToken);
            check(contentType == "application/json; charset=utf-8", route + " " + query + " content type is application/json; charset=utf-8");
            var wire = json!.AsObject();
            check(wire["disclosures"] is JsonObject disclosures
                  && disclosures.Count == legal.Count
                  && legal.All(pair => disclosures.TryGetPropertyValue(pair.Key, out var emitted)
                      && emitted?.GetValue<string>() == pair.Value?.GetValue<string>()),
                route + " " + query + " carries all twelve statutory disclosures verbatim");
            check(wire["pendingHumanGates"] is JsonArray gates
                  && gates.Select(item => item!.GetValue<string>()).SequenceEqual(CersaiLimits.PendingHumanGates),
                route + " " + query + " carries exactly the pending human gate list");
            check(wire["provenance"] is JsonObject provenance
                  && provenance.Count == 3
                  && provenance["kind"]!.GetValue<string>() == CersaiLimits.SyntheticProvenanceKind
                  && provenance["notLive"]!.GetValue<bool>()
                  && provenance["sourceRightsStatus"]!.GetValue<string>() == CersaiLimits.SourceRightsNotApproved,
                route + " " + query + " keeps synthetic, non-live, NOT_APPROVED provenance");
            AssertNoForbiddenContent(wire, "live success " + route + " " + query, check);
            check(!body.Contains(WebCleanClaim, StringComparison.Ordinal),
                route + " " + query + " never projects the web clean-claim title");
        }

        // ---- Contract rejection examples over the real wire --------------------
        var noEchoTokens = new Dictionary<string, string[]>(StringComparer.Ordinal)
        {
            ["reject-malformed-asset-id"] = ["CER-123"],
            ["reject-traversal-asset-id"] = ["../CER-0000000001"],
            ["reject-nonstring-asset-id"] = ["12345"],
            ["reject-unknown-asset-id"] = ["CER-9999999999"],
            ["reject-invalid-locale"] = ["hi-IN"],
            ["reject-malformed-survey"] = ["abc/123"],
            ["reject-unknown-survey"] = ["999/999"],
            ["reject-private-field"] = ["XXXX"],
            ["reject-source-rights-assertion"] = ["liveCersaiFeed", "CER-0000000001"],
        };
        foreach (var rejection in examples.Where(example => example["direction"]!.GetValue<string>() == "request"
                                               && !example["expect"]!.AsObject()["valid"]!.GetValue<bool>()))
        {
            var payload = rejection["payload"]!.AsObject();
            var route = payload["path"]!.GetValue<string>();
            var query = QueryFrom(payload["query"]!.AsObject());
            var expect = rejection["expect"]!.AsObject();
            var expectedCode = expect["errorCode"]!.GetValue<string>();
            var expectedStatus = (HttpStatusCode)expect["status"]!.GetValue<int>();
            var (status, contentType, body, json) = await GetAsync(client, route, query, cancellationToken);
            check(status == expectedStatus, "rejection " + rejection["id"] + " returns HTTP " + (int)expectedStatus);
            check(contentType == "application/json; charset=utf-8", "rejection " + rejection["id"] + " content type is application/json; charset=utf-8");
            AssertErrorEnvelope(json, expectedCode, "rejection " + rejection["id"], check);
            if (noEchoTokens.TryGetValue(rejection["id"]!.GetValue<string>(), out var tokens))
            {
                foreach (var token in tokens)
                    check(!body.Contains(token, StringComparison.Ordinal), "rejection " + rejection["id"] + " never echoes " + token);
            }
            AssertNoForbiddenContent(json, "rejection " + rejection["id"], check);
            AssertNoLeak(body, "rejection " + rejection["id"], check);
        }

        // ---- Additional strict malformed/unauthorized negative controls --------
        var negativeQueries = new (string Route, string Query, string Code, string Label)[]
        {
            (SecurityInterestRoute, "assetId=" + Enc("CER-0000000001") + "&assetId=" + Enc("CER-0000000002") + "&lang=en", CersaiErrorCodes.InvalidQuery, "duplicate assetId"),
            (ChargesRoute, "assetId=" + Enc("CER-0000000001") + "&surveyNumber=" + Enc("231/A/512") + "&surveyNumber=" + Enc("88/412") + "&lang=en", CersaiErrorCodes.InvalidQuery, "duplicate surveyNumber"),
            (SecurityInterestRoute, "assetId=" + Enc("CER-0000000001") + "&lang=en&padding=" + new string('a', 5 * 1024), CersaiErrorCodes.InvalidPayloadSize, "oversized query"),
            (SecurityInterestRoute, "assetId=" + Enc("CER-0000000001") + "&foo=bar&lang=en", CersaiErrorCodes.UnknownFieldsPresent, "unknown field"),
            (SecurityInterestRoute, "assetId=" + Enc("CER-0000000001") + "&grantEntitlement=true&lang=en", CersaiErrorCodes.MutationFieldsPresent, "mutation field"),
            (SecurityInterestRoute, "assetId=" + Enc("CER-0000000001") + "&accountNumber=" + Enc("MARKER123") + "&lang=en", CersaiErrorCodes.PrivateFieldsPresent, "private field marker"),
            (SecurityInterestRoute, "assetId=" + Enc("CER-0000000001") + "&lang=EN", CersaiErrorCodes.InvalidLocale, "uppercase locale"),
            (SecurityInterestRoute, "assetId=" + Enc("CER-0000000001") + "&lang=", CersaiErrorCodes.InvalidLocale, "empty locale"),
            (SecurityInterestRoute, "assetId=" + Enc("CER-0000000001") + "&lang=en-US-x-private", CersaiErrorCodes.InvalidLocale, "private locale variant"),
            (SecurityInterestRoute, "assetId=" + Enc("CER-0000000001") + "&lang=mr-IN-x-extra", CersaiErrorCodes.InvalidLocale, "extra locale variant"),
            (SecurityInterestRoute, "assetId=" + Enc("CER0000000001") + "&lang=en", CersaiErrorCodes.InvalidAssetId, "wrong asset prefix"),
            (SecurityInterestRoute, "assetId=" + Enc("cer-0000000001") + "&lang=en", CersaiErrorCodes.InvalidAssetId, "lowercase asset id"),
            (SecurityInterestRoute, "assetId=" + Enc("CER-00000000001") + "&lang=en", CersaiErrorCodes.InvalidAssetId, "oversized asset id"),
            (SecurityInterestRoute, "assetId=" + Enc("CER-0000000001%2F") + "&lang=en", CersaiErrorCodes.InvalidAssetId, "encoded traversal suffix"),
            (SecurityInterestRoute, "assetId=" + Enc("CER-0000000001\n") + "&lang=en", CersaiErrorCodes.InvalidAssetId, "newline-suffixed asset id"),
            (ChargesRoute, "assetId=" + Enc("CER-0000000001") + "&surveyNumber=" + Enc("231/A/512/9") + "&lang=en", CersaiErrorCodes.InvalidSurveyNumber, "oversized survey number"),
            (ChargesRoute, "assetId=" + Enc("CER-0000000001") + "&surveyNumber=" + Enc("../../231") + "&lang=en", CersaiErrorCodes.InvalidSurveyNumber, "survey traversal"),
            (ChargesRoute, "assetId=" + Enc("CER-0000000001") + "&surveyNumber=" + Enc("2 3 1 / 5 1 2") + "&lang=en", CersaiErrorCodes.InvalidSurveyNumber, "spaced survey number"),
            (ChargesRoute, "assetId=" + Enc("CER-0000000001") + "&surveyNumber=" + Enc("231/A/512<script>") + "&lang=en", CersaiErrorCodes.InvalidSurveyNumber, "script-suffixed survey number"),
            (ChargesRoute, "assetId=" + Enc("CER-0000000001") + "&surveyNumber=" + Enc("231") + "&lang=en", CersaiErrorCodes.InvalidSurveyNumber, "numeric survey number"),
            (ChargesRoute, "assetId=" + Enc("CER-0000000002") + "&surveyNumber=" + Enc("231/A/512") + "&lang=en", CersaiErrorCodes.UnknownSurveyNumber, "cross-asset survey"),
        };
        foreach (var (route, query, code, label) in negativeQueries)
        {
            var (status, contentType, body, json) = await GetAsync(client, route, query, cancellationToken);
            check((status == HttpStatusCode.BadRequest && code != CersaiErrorCodes.UnknownSurveyNumber)
                  || (status == HttpStatusCode.NotFound && code == CersaiErrorCodes.UnknownSurveyNumber),
                label + " returns its bounded status");
            check(contentType == "application/json; charset=utf-8", label + " content type is application/json; charset=utf-8");
            AssertErrorEnvelope(json, code, label, check);
            AssertNoForbiddenContent(json, label, check);
            AssertNoLeak(body, label, check);
        }
        var oversized = await GetAsync(client, SecurityInterestRoute,
            "assetId=" + Enc("CER-0000000001") + "&lang=en&padding=" + new string('a', 5 * 1024), cancellationToken);
        check(!oversized.Body.Contains("padding", StringComparison.Ordinal), "oversized query never echoes padding");

        // ---- Locale normalization and omitted optional survey --------------------
        var enInference = await GetAsync(client, SecurityInterestRoute, "assetId=CER-0000000001", cancellationToken);
        check(enInference.Json?["locale"]!.GetValue<string>() == CersaiLimits.LocaleEnglish,
            "omitted lang defaults to canonical en");
        var enIn = await GetAsync(client, SecurityInterestRoute, "assetId=CER-0000000001&lang=en-IN", cancellationToken);
        check(JsonNode.DeepEquals(enIn.Json, first.Json), "en-IN normalizes to en with the canonical wire projection");
        var mrIn = await GetAsync(client, SecurityInterestRoute, "assetId=CER-0000000001&lang=mr_IN", cancellationToken);
        check(mrIn.Json?["locale"]!.GetValue<string>() == CersaiLimits.LocaleMarathi
              && JsonNode.DeepEquals(mrIn.Json?["securityInterests"], first.Json?["securityInterests"])
              && JsonNode.DeepEquals(mrIn.Json?["disclosures"], first.Json?["disclosures"]),
            "mr_IN normalizes to mr without altering the canonical English legal copy");
        var noSurvey = await GetAsync(client, ChargesRoute, "assetId=CER-0000000002", cancellationToken);
        check(noSurvey.Json?["surveyNumber"] is null
              && noSurvey.Json?["charges"] is JsonArray items && items.Count == 2,
            "omitted optional surveyNumber is null and still returns both asset charges");
        var indexedSurvey = await GetAsync(client, ChargesRoute, "assetId=CER-0000000003&surveyNumber=17B/903&lang=en", cancellationToken);
        check(indexedSurvey.Json?["coverage"]!["state"]!.GetValue<string>() == CersaiLimits.CoverageNotIndexed
              && indexedSurvey.Json?["charges"] is JsonArray empty && empty.Count == 0,
            "valid survey on the unindexed asset stays NOT_INDEXED with an empty register, never a fabricated charge");
    }

    private static async Task AssertGoldenLiveAsync(
        HttpClient client,
        string route,
        string query,
        JsonObject golden,
        JsonObject legal,
        string label,
        Action<bool, string> check,
        CancellationToken cancellationToken)
    {
        var (status, contentType, body, json) = await GetAsync(client, route, query, cancellationToken);
        check(status == HttpStatusCode.OK && json is JsonObject, label + " returns 200 JSON");
        check(contentType == "application/json; charset=utf-8", label + " content type is application/json; charset=utf-8");
        var wire = json!.AsObject();
        var expectedKeys = golden.Select(pair => pair.Key).ToArray();
        check(wire.Count == expectedKeys.Length && expectedKeys.All(key => wire.TryGetPropertyValue(key, out _)),
            label + " carries the exact closed top-level key set");
        foreach (var pair in golden)
        {
            if (pair.Key == "disclosures") continue;
            check(JsonNode.DeepEquals(wire[pair.Key]?.DeepClone(), pair.Value?.DeepClone()),
                label + " matches golden field " + pair.Key);
        }
        var actualDisclosures = wire["disclosures"] as JsonObject;
        check(actualDisclosures is not null
              && actualDisclosures.Count == legal.Count
              && legal.All(pair => actualDisclosures.TryGetPropertyValue(pair.Key, out var emitted)
                  && emitted?.GetValue<string>() == pair.Value?.GetValue<string>()),
            label + " carries the full closed legal-boundary disclosure set verbatim");
        if (golden["disclosures"] is JsonObject goldenDisclosures && actualDisclosures is not null)
        {
            foreach (var pair in goldenDisclosures)
            {
                check(actualDisclosures.TryGetPropertyValue(pair.Key, out var emitted)
                      && emitted?.GetValue<string>() == pair.Value?.GetValue<string>(),
                    label + " golden disclosure " + pair.Key + " is present verbatim");
            }
        }
        AssertNoForbiddenContent(wire, label, check);
        AssertNoLeak(body, label, check);
    }

    private static void AssertErrorEnvelope(JsonNode? json, string expectedCode, string label, Action<bool, string> check)
    {
        var error = json?["error"] as JsonObject;
        check(error is not null, label + " carries a bounded error object");
        if (error is null) return;
        check(json!.AsObject().Count == 1 && error.Count == 3, label + " exposes only code, message and clientSafe");
        check(error["code"]!.GetValue<string>() == expectedCode, label + " reports the accepted code " + expectedCode);
        check(error["message"]!.GetValue<string>() == CersaiErrorCodes.ClientMessages[expectedCode],
            label + " uses the accepted bounded client-safe message");
        check(error["clientSafe"]!.GetValue<bool>(), label + " error is marked client-safe");
        check(!error.ContainsKey("field") && !error.ContainsKey("echoedInput") && !error.ContainsKey("value"),
            label + " error never exposes the rejected field or input");
    }

    private static void AssertNoLeak(string body, string label, Action<bool, string> check)
    {
        foreach (var marker in new[] { "Exception", "StackTrace", "services/property-api", "Microsoft.AspNetCore", "connectionString", "credential" })
            check(!body.Contains(marker, StringComparison.OrdinalIgnoreCase), label + " hides " + marker);
    }

    private static async Task<(HttpStatusCode Status, string ContentType, string Body, JsonNode? Json)>
        GetAsync(HttpClient client, string route, string query, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, route + (query.Length == 0 ? "" : "?" + query));
        using var response = await client.SendAsync(request, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        JsonNode? json = null;
        try
        {
            json = JsonNode.Parse(body);
        }
        catch (JsonException)
        {
            json = null;
        }
        var contentType = response.Content.Headers.ContentType;
        return (response.StatusCode, contentType?.ToString() ?? "", body, json);
    }

    private static async Task<(HttpStatusCode Status, string Body)> GetWithHeadersAsync(
        HttpClient client,
        string route,
        string query,
        IReadOnlyDictionary<string, string> headers,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, route + (query.Length == 0 ? "" : "?" + query));
        foreach (var (key, value) in headers)
            request.Headers.TryAddWithoutValidation(key, value);
        using var response = await client.SendAsync(request, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        return (response.StatusCode, body);
    }

    private static string Enc(string value) => Uri.EscapeDataString(value);

    private static string QueryFrom(JsonObject query)
    {
        var parts = new List<string>();
        foreach (var (key, value) in query)
        {
            var scalar = value?.GetValueKind() switch
            {
                JsonValueKind.True => "true",
                JsonValueKind.False => "false",
                JsonValueKind.String => value!.GetValue<string>(),
                JsonValueKind.Null or null => string.Empty,
                _ => value!.ToJsonString(),
            };
            parts.Add(Uri.EscapeDataString(key) + "=" + Uri.EscapeDataString(scalar));
        }
        return string.Join("&", parts);
    }

    private static string SymbolForStatus(string status) => status switch
    {
        CersaiLimits.SatisfactionActive => CersaiLimits.SymbolActive,
        CersaiLimits.SatisfactionSatisfied => CersaiLimits.SymbolSatisfied,
        CersaiLimits.SatisfactionPartiallySatisfied => CersaiLimits.SymbolPartial,
        CersaiLimits.SatisfactionNotIndexed => CersaiLimits.SymbolNotIndexed,
        _ => throw new InvalidOperationException("Unknown satisfaction status: " + status),
    };

    private static string MobileSymbol(string status) => status switch
    {
        CersaiLimits.SatisfactionActive => "!",
        CersaiLimits.SatisfactionSatisfied => "✓",
        CersaiLimits.SatisfactionPartiallySatisfied => "~",
        CersaiLimits.SatisfactionNotIndexed => "?",
        _ => throw new InvalidOperationException("Unknown indicator status: " + status),
    };

    private static JsonObject IndicatorByStatus(JsonObject contract, string status)
    {
        var indicator = contract["nonColorIndicators"]!.AsArray()
            .Select(item => item!.AsObject())
            .Single(item => item["status"]!.GetValue<string>() == status);
        return indicator;
    }

    private static JsonObject LoadContract(CancellationToken cancellationToken)
    {
        var root = ResolveRepoRoot();
        var path = Path.Combine(root, ContractRelativePath);
        if (!File.Exists(path)) throw new InvalidOperationException("NET086 CERSAI contract not found: " + path);
        return JsonNode.Parse(File.ReadAllText(path))! .AsObject();
    }

    private static string ResolveRepoRoot()
    {
        var configured = Environment.GetEnvironmentVariable("PROPERTY_REPO_ROOT");
        if (!string.IsNullOrWhiteSpace(configured))
            return configured;
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null
               && !File.Exists(Path.Combine(directory.FullName, "contracts", "api-preview", "CERSAI_SECURITY_INTEREST_PREVIEW_CONTRACT.json")))
            directory = directory.Parent;
        if (directory is null)
            throw new InvalidOperationException("NET086 contract not found; set PROPERTY_REPO_ROOT");
        return directory.FullName;
    }

    private static async Task<string> ReadRepoFileAsync(string relativePath, CancellationToken cancellationToken)
    {
        var path = Path.Combine(ResolveRepoRoot(), relativePath);
        if (!File.Exists(path)) throw new InvalidOperationException("Required client vocabulary file not found: " + path);
        return await File.ReadAllTextAsync(path, cancellationToken);
    }

    private static string[] StringArray(JsonNode? node, string label, string field)
    {
        var array = node?.AsArray();
        if (array is null) throw new InvalidOperationException(label + " is not a JSON array");
        var values = new string[array.Count];
        for (var index = 0; index < array.Count; index++)
        {
            values[index] = array[index]?[field]?.GetValue<string>()
                            ?? throw new InvalidOperationException(label + "[" + index + "] has no string " + field);
        }
        return values;
    }

    private static string[] StringValues(JsonNode? node, string label)
    {
        var array = node?.AsArray();
        if (array is null) throw new InvalidOperationException(label + " is not a JSON array");
        var values = new string[array.Count];
        for (var index = 0; index < array.Count; index++)
        {
            values[index] = array[index]?.GetValue<string>()
                            ?? throw new InvalidOperationException(label + "[" + index + "] is not a string");
        }
        return values;
    }

    private static string[] ExtractQuotedUnion(string text)
    {
        return Regex.Matches(text, @"'([A-Za-z0-9_]+)'")
            .Select(match => match.Groups[1].Value)
            .ToArray();
    }

    private static string[] ExtractUnion(string source, string typeName)
    {
        var match = Regex.Match(source,
            @"export\s+type\s+" + Regex.Escape(typeName) + @"\s*=\s*(?:\|\s*)?((?:'[A-Za-z0-9_]+'\s*)(?:\|\s*'[A-Za-z0-9_]+'\s*)*)\s*;",
            RegexOptions.Compiled);
        if (!match.Success) throw new InvalidOperationException("Mobile union type not found: " + typeName);
        return Regex.Matches(match.Groups[1].Value, @"'([A-Za-z0-9_]+)'")
            .Select(match2 => match2.Groups[1].Value)
            .ToArray();
    }

    private static string ExtractSingleQuotedStringContaining(string source, string marker)
    {
        var index = source.IndexOf(marker, StringComparison.Ordinal);
        if (index < 0) throw new InvalidOperationException("Marker not found: " + marker);
        var start = source.LastIndexOf('\'', index);
        var end = source.IndexOf('\'', index + 1);
        if (start < 0 || end < 0) throw new InvalidOperationException("Unterminated string near: " + marker);
        return source[(start + 1)..end];
    }

    private static string ExtractWebLd07(string webTrust)
    {
        var start = webTrust.IndexOf("id: 'LD-07'", StringComparison.Ordinal);
        if (start < 0) throw new InvalidOperationException("Web LD-07 disclaimer not found");
        var textStart = webTrust.IndexOf("text: '", start);
        if (textStart < 0) throw new InvalidOperationException("Web LD-07 text not found");
        var valueStart = textStart + "text: '".Length;
        var valueEnd = webTrust.IndexOf('\'', valueStart);
        if (valueEnd < 0) throw new InvalidOperationException("Web LD-07 text is unterminated");
        return webTrust[valueStart..valueEnd];
    }

    private static string[] ExtractStringArray(string source, string exportName)
    {
        var match = Regex.Match(source,
            @"export\s+const\s+" + Regex.Escape(exportName) + @"\s*=\s*Object\.freeze\(\[(.*?)\]\s*as\s+const\s*\);",
            RegexOptions.Compiled | RegexOptions.Singleline);
        if (!match.Success) throw new InvalidOperationException("Web export not found: " + exportName);
        return Regex.Matches(match.Groups[1].Value, @"'([^']*)'")
            .Select(match2 => match2.Groups[1].Value)
            .ToArray();
    }

    private static string SwitchBlock(string source, string startMarker, string endMarker)
    {
        var start = source.IndexOf(startMarker, StringComparison.Ordinal);
        if (start < 0) throw new InvalidOperationException("Mobile switch block not found: " + startMarker);
        var end = source.IndexOf(endMarker, start + startMarker.Length, StringComparison.Ordinal);
        if (end < 0) throw new InvalidOperationException("Mobile switch block end not found: " + endMarker);
        return source[start..end];
    }

    private static bool ContainsUnnegatedForbiddenPromise(string text)
    {
        foreach (Match match in ForbiddenPromisePhrase.Matches(text))
        {
            var prefix = text[Math.Max(0, match.Index - 80)..match.Index];
            if (!NegationContext.IsMatch(prefix)) return true;
        }
        return false;
    }
}