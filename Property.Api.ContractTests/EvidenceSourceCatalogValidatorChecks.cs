using System.Collections.Immutable;
using System.Reflection;
using System.Text.RegularExpressions;
using Property.Api.Application;
using Property.Api.Domain;

// Focused MHP-NET-097 checks: exercise the real pure catalog types and
// validator against the reviewed NET096 closed ids, the default catalog, exact
// single/multi source filters, partial-payload rejection, unknown names,
// duplicates, overlong inputs, private/mutation/entitlement fields, bounded
// client-safe errors and the no-echo/no-property-id rules. No HTTP endpoint,
// live source, provider, persistence or client cutover is exercised here.
public static class EvidenceSourceCatalogValidatorChecks
{
    private static readonly string[] ExpectedSourceIds =
    [
        "registry",
        "record_of_rights",
        "court",
        "maharera",
        "municipal_tax",
        "cersai",
        "asr_stamp_duty",
    ];

    private static readonly string[] ExpectedSupports =
    [
        "route-discovery",
        "synthetic-fixture-namespace",
        "limitation-disclosure",
    ];

    private static readonly string[] ExpectedDoesNotSupport =
    [
        "record-data",
        "document-retrieval",
        "clearance-conclusion",
        "fixture-join",
    ];

    private static readonly (string Source, string RouteId, string Path, string Fixture)[] ExpectedRoutes =
    [
        ("registry", "GET_REGISTRY_TRANSACTIONS", "/property/preview/registry/transactions", "SYN-REG-TRANSACTION"),
        ("registry", "GET_REGISTRY_ENCUMBRANCE", "/property/preview/registry/encumbrance", "SYN-REG-ENCUMBRANCE"),
        ("record_of_rights", "GET_ROR_EXTRACT", "/property/preview/ror/extract", "SYN-ROR-EXTRACT"),
        ("record_of_rights", "GET_ROR_MUTATIONS", "/property/preview/ror/mutations", "SYN-ROR-MUTATIONS"),
        ("court", "GET_COURT_RECORDS", "/property/preview/court/records", "SYN-CRT-RECORDS"),
        ("court", "GET_COURT_TRIBUNALS", "/property/preview/court/tribunals", "SYN-CRT-TRIBUNALS"),
        ("maharera", "GET_MAHARERA_PROJECTS", "/property/preview/maharera/projects", "SYN-MR-PROJECTS"),
        ("maharera", "GET_MAHARERA_PROMOTERS", "/property/preview/maharera/promoters", "SYN-MR-PROMOTERS"),
        ("municipal_tax", "GET_TAX_ASSESSMENT", "/property/preview/tax/assessment", "SYN-TAX-ASSESSMENT"),
        ("municipal_tax", "GET_TAX_DUES", "/property/preview/tax/dues", "SYN-TAX-DUES"),
        ("cersai", "GET_CERSAI_SECURITY_INTERESTS", "/property/preview/encumbrance/cersai", "SYN-CER-SECURITY"),
        ("cersai", "GET_CERSAI_CHARGES", "/property/preview/encumbrance/charges", "SYN-CER-CHARGES"),
        ("asr_stamp_duty", "GET_ASR_VALUATION", "/property/preview/valuation/asr", "SYN-ASR-VALUATION"),
        ("asr_stamp_duty", "GET_STAMP_DUTY_GUIDANCE", "/property/preview/valuation/stamp-duty", "SYN-ASR-STAMP-DUTY"),
    ];

    private static readonly string[] ClosedFields =
    [
        "request",
        "sourceFilter",
        "suppliedFieldNames",
    ];

    private static readonly string[] ForbiddenResultMembers =
    [
        "PropertyId",
        "ListingId",
        "PropertyIdentifier",
        "Count",
        "TotalCount",
        "Price",
        "Amount",
        "Score",
        "Pii",
        "Ssn",
        "Phone",
        "Email",
    ];

    public static async Task<int> RunAsync(CancellationToken cancellationToken = default)
    {
        int checks = 0;
        void Check(bool condition, string label)
        {
            if (!condition) throw new InvalidOperationException(label);
            checks++;
            Console.WriteLine($"PASS {label}");
        }

        static bool Echoes(string text, string value)
        {
            if (string.IsNullOrEmpty(value) || value.Length < 4) return false;
            var tokens = Regex.Split(text, @"[^\p{L}\p{N}]+");
            if (tokens.Any(token => string.Equals(token, value, StringComparison.OrdinalIgnoreCase)))
                return true;
            return value.Length >= 6 && text.Contains(value, StringComparison.OrdinalIgnoreCase);
        }

        static EvidenceSourceCatalogQueryRequest Request(
            IReadOnlyList<string>? filter = null,
            bool filterPresent = false,
            IReadOnlyList<string>? fields = null,
            bool fieldsPresent = false) =>
            new(filter, filterPresent, fields, fieldsPresent);

        static EvidenceSourceCatalogValidationResult Validate(
            IReadOnlyList<string>? filter = null,
            bool filterPresent = false,
            IReadOnlyList<string>? fields = null,
            bool fieldsPresent = false) =>
            EvidenceSourceCatalogValidator.Validate(Request(filter, filterPresent, fields, fieldsPresent));


        void CheckDenied(
            string label,
            EvidenceSourceCatalogValidationResult result,
            string expectedCode,
            string expectedField,
            params string[] rejectedValues)
        {
            Check(!result.IsValid && result.Catalog is null && result.Errors.Length == 1,
                label + " returns only a denied envelope with no catalog");
            var error = result.Errors[0];
            Check(error.ClientSafe, label + " error is client-safe");
            Check(error.Code == expectedCode, label + " uses the expected closed code");
            Check(EvidenceSourceCatalogValidator.ErrorCodes.Contains(error.Code),
                label + " uses a closed error code");
            Check(error.Message == (expectedCode == EvidenceSourceCatalogValidator.CodeMalformedRequest
                    ? "Malformed request. No catalog or value is echoed."
                    : "Unknown source id. The closed catalog contains seven sources."),
                label + " uses the constant bounded message");
            Check(ClosedFields.Contains(error.Field), label + " uses a closed field");
            Check(error.Field == expectedField, label + " names the expected closed field");
            foreach (var value in rejectedValues)
                Check(!Echoes(error.Message + " " + error.Field, value),
                    label + " does not echo the rejected value");
        }

        // Default catalog shape.
        var catalog = EvidenceSourceCatalog.Default;
        Check(catalog.Sources.Length == 7, "default catalog has seven sources");
        Check(catalog.SourceIds.SequenceEqual(ExpectedSourceIds), "default source ids and order are the closed seven");
        Check(catalog.Routes.Length == 14, "default catalog has fourteen routes");
        Check(catalog.RoutePaths.Length == 14, "default catalog has fourteen route paths");

        for (var index = 0; index < ExpectedSourceIds.Length; index++)
        {
            var source = catalog.Sources[index];
            Check(source.Id == ExpectedSourceIds[index], "source " + index + " id is closed and ordered");
            Check(source.Routes.Length == 2, "source " + source.Id + " declares exactly two routes");
            Check(source.NoClearance, "source " + source.Id + " declares no clearance");
            Check(source.FixtureJoinProhibited, "source " + source.Id + " prohibits fixture joins");
            Check(!source.PropertyAssociation, "source " + source.Id + " has no property association");
            Check(source.Coverage.Level == EvidenceSourceCoverageLevel.RouteMetadataOnly,
                "source " + source.Id + " coverage is route metadata only");
            Check(source.Coverage.IndexState == EvidenceSourceIndexState.NotIndexed,
                "source " + source.Id + " index state is NOT_INDEXED");
            Check(source.Coverage.Supports.SequenceEqual(ExpectedSupports),
                "source " + source.Id + " supports the closed coverage capabilities");
            Check(source.Coverage.DoesNotSupport.SequenceEqual(ExpectedDoesNotSupport),
                "source " + source.Id + " does not support the closed exclusions");
            Check(source.Limitations.Length == 3, "source " + source.Id + " declares three limitations");
            Check(source.Limitations.Any(limitation => limitation.StartsWith("Synthetic", StringComparison.Ordinal)),
                "source " + source.Id + " limitations include a synthetic disclosure");
            Check(source.Limitations.All(limitation => limitation.EndsWith('.') && limitation.Length > 40),
                "source " + source.Id + " limitations are full sentences");
            Check(string.Equals(source.RoutePairId, source.RoutePairId.ToUpperInvariant(), StringComparison.Ordinal),
                "source " + source.Id + " route pair id is a stable upper token");
            Check(source.Routes.All(route => route.Method == "GET"),
                "source " + source.Id + " routes are read-only GET");
            Check(source.Routes.All(route => route.Path.StartsWith("/property/preview/", StringComparison.Ordinal)),
                "source " + source.Id + " routes are preview paths");
            Check(source.Routes.Select(route => route.SyntheticFixtureNamespace)
                    .Distinct(StringComparer.Ordinal).Count() == 2,
                "source " + source.Id + " has two distinct synthetic fixture namespaces");
        }

        for (var index = 0; index < ExpectedRoutes.Length; index++)
        {
            var route = catalog.Routes[index];
            var expected = ExpectedRoutes[index];
            Check(route.Id == expected.RouteId, "route " + index + " id is exact");
            Check(route.Path == expected.Path, "route " + index + " path is exact");
            Check(route.SyntheticFixtureNamespace == expected.Fixture,
                "route " + index + " fixture namespace is exact");
            Check(catalog.Sources.First(source => source.Id == expected.Source)
                    .Routes.Any(sourceRoute => sourceRoute.Id == route.Id),
                "route " + index + " belongs to its declared source");
        }

        Check(catalog.RoutePaths.SequenceEqual(ExpectedRoutes.Select(route => route.Path)),
            "route paths follow the exact stable inventory order");
        Check(catalog.Routes.Select(route => route.SyntheticFixtureNamespace).Distinct(StringComparer.Ordinal).Count() == 14,
            "all fourteen synthetic fixture namespaces are distinct");
        Check(catalog.Routes.All(route => route.SyntheticFixtureNamespace.StartsWith("SYN-", StringComparison.Ordinal)),
            "every fixture namespace carries the SYN- synthetic prefix");
        Check(catalog.Routes.All(route => !ExpectedSourceIds.Contains(route.SyntheticFixtureNamespace)),
            "fixture namespaces are never source ids");

        // Immutability: with-expressions allocate a new catalog and never mutate Default.
        var emptied = catalog with { Sources = ImmutableArray<EvidenceSourceEntry>.Empty };
        Check(!ReferenceEquals(catalog, emptied), "with-expression creates a new catalog");
        Check(catalog.Sources.Length == 7, "default catalog is unchanged after a with-expression");
        Check(emptied.Sources.Length == 0, "with-expression changes only the new instance");

        // Lookup and filtering.
        Check(catalog.Contains("court") && catalog.Find("court")?.Id == "court",
            "known source lookup returns the exact entry");
        Check(!catalog.Contains("Registry") && !catalog.Contains("COURT"),
            "source lookup is case-sensitive");
        Check(catalog.Find("history") is null, "unknown source lookup returns null");
        Check(catalog.Find("court")!.Routes.Length == 2, "found source exposes its two routes");

        var courtOnly = EvidenceSourceCatalog.Default.Filter(new[] { "court" }.ToImmutableHashSet());
        Check(courtOnly.Sources.Length == 1 && courtOnly.Sources[0].Id == "court",
            "single-source filter returns exactly one source");
        Check(courtOnly.Routes.Length == 2, "single-source filter returns its two routes");
        Check(courtOnly.RoutePaths.SequenceEqual(
                new[] { "/property/preview/court/records", "/property/preview/court/tribunals" }),
            "single-source filter preserves route order");

        var reordered = EvidenceSourceCatalog.Default.Filter(
            new[] { "cersai", "registry" }.ToImmutableHashSet());
        Check(reordered.SourceIds.SequenceEqual(new[] { "registry", "cersai" }),
            "filter output follows canonical catalog order, not input order");
        Check(!ReferenceEquals(reordered, catalog), "filtered catalog is a new instance");
        Check(catalog.Sources.Length == 7, "default catalog is unchanged after filtering");

        var allFiltered = EvidenceSourceCatalog.Default.Filter(
            ExpectedSourceIds.ToImmutableHashSet());
        Check(allFiltered.SourceIds.SequenceEqual(EvidenceSourceCatalog.Default.SourceIds),
            "filtering all seven sources preserves the full ordered catalog");
        Check(allFiltered.RoutePaths.SequenceEqual(EvidenceSourceCatalog.Default.RoutePaths),
            "filtering all seven sources preserves all fourteen routes");

        // Validator positive paths.
        var defaultResult = EvidenceSourceCatalogValidator.Validate(Request());
        Check(defaultResult.IsValid && defaultResult.Catalog is not null && defaultResult.Errors.IsEmpty,
            "default request is valid with the full catalog and no errors");
        Check(defaultResult.Catalog!.Sources.Length == 7 && defaultResult.Catalog.RoutePaths.Length == 14,
            "default request yields seven sources and fourteen routes");

        var allExplicit = Validate(ExpectedSourceIds, filterPresent: true);
        Check(allExplicit.IsValid && allExplicit.Catalog!.Sources.Length == 7,
            "explicit full filter is valid");
        Check(allExplicit.Catalog!.SourceIds.SequenceEqual(ExpectedSourceIds),
            "explicit full filter preserves canonical order");

        var asrOnly = Validate(["asr_stamp_duty"], filterPresent: true);
        Check(asrOnly.IsValid && asrOnly.Catalog!.Sources.Length == 1,
            "single supported source filter is valid");
        Check(asrOnly.Catalog!.Sources[0].Id == "asr_stamp_duty",
            "single supported source filter returns the requested source");
        Check(asrOnly.Catalog!.RoutePaths.SequenceEqual(
                ["/property/preview/valuation/asr", "/property/preview/valuation/stamp-duty"]),
            "single supported source filter returns exactly its two routes");
        Check(!ReferenceEquals(asrOnly.Catalog, EvidenceSourceCatalog.Default),
            "filtered result is not the default catalog instance");

        var twoSources = Validate(["cersai", "registry"], filterPresent: true);
        Check(twoSources.IsValid && twoSources.Catalog!.SourceIds.SequenceEqual(["registry", "cersai"]),
            "multi-source filter is valid and canonicalized");

        var neutralFields = Validate(fields: ["neutralField"], fieldsPresent: true);
        Check(neutralFields.IsValid && neutralFields.Catalog!.Sources.Length == 7,
            "a non-deny supplied field name does not invalidate the default catalog");

        var singleWithFields = Validate(["court"], filterPresent: true,
            fields: ["neutralField"], fieldsPresent: true);
        Check(singleWithFields.IsValid && singleWithFields.Catalog!.Sources.Length == 1,
            "single source with neutral fields stays valid");

        // Rejections: unknown names, wrong case, whitespace, fixtures and property-like ids.
        CheckDenied("unknown source id is unavailable", Validate(["history"], filterPresent: true),
            EvidenceSourceCatalogValidator.CodeSourceUnavailable, "sourceFilter", "history");
        CheckDenied("wrong-case source id is unavailable", Validate(["Registry"], filterPresent: true),
            EvidenceSourceCatalogValidator.CodeSourceUnavailable, "sourceFilter", "Registry");
        CheckDenied("upper-case source id is unavailable", Validate(["COURT"], filterPresent: true),
            EvidenceSourceCatalogValidator.CodeSourceUnavailable, "sourceFilter", "COURT");
        CheckDenied("padded source id is unavailable", Validate([" court"], filterPresent: true),
            EvidenceSourceCatalogValidator.CodeSourceUnavailable, "sourceFilter", " court");
        CheckDenied("synthetic fixture namespace is not a source id", Validate(["SYN-REG-TRANSACTION"], filterPresent: true),
            EvidenceSourceCatalogValidator.CodeSourceUnavailable, "sourceFilter", "SYN-REG-TRANSACTION");
        CheckDenied("property-like id is not a source id", Validate(["property-1"], filterPresent: true),
            EvidenceSourceCatalogValidator.CodeSourceUnavailable, "sourceFilter", "property-1");
        CheckDenied("listing-like id is not a source id", Validate(["listing-1"], filterPresent: true),
            EvidenceSourceCatalogValidator.CodeSourceUnavailable, "sourceFilter", "listing-1");
        CheckDenied("fixture namespace with suffix is not a source id",
            Validate(["SYN-REG-TRANSACTION/abc"], filterPresent: true),
            EvidenceSourceCatalogValidator.CodeSourceUnavailable, "sourceFilter", "SYN-REG-TRANSACTION/abc");
        CheckDenied("32-character unknown id is unavailable not malformed",
            Validate([new string('b', 32)], filterPresent: true),
            EvidenceSourceCatalogValidator.CodeSourceUnavailable, "sourceFilter", new string('b', 32));

        // Rejections: duplicates, empty and overlong inputs.
        CheckDenied("duplicate source id is malformed", Validate(["court", "court"], filterPresent: true),
            EvidenceSourceCatalogValidator.CodeMalformedRequest, "sourceFilter", "court");
        CheckDenied("duplicate among valid ids is malformed",
            Validate(["court", "court", "asr_stamp_duty"], filterPresent: true),
            EvidenceSourceCatalogValidator.CodeMalformedRequest, "sourceFilter", "court");
        CheckDenied("empty source id is malformed",
            Validate(["court", ""], filterPresent: true),
            EvidenceSourceCatalogValidator.CodeMalformedRequest, "sourceFilter", "");
        CheckDenied("empty source filter is malformed",
            Validate([], filterPresent: true),
            EvidenceSourceCatalogValidator.CodeMalformedRequest, "sourceFilter");
        CheckDenied("overlong source id is malformed",
            Validate([new string('a', 33)], filterPresent: true),
            EvidenceSourceCatalogValidator.CodeMalformedRequest, "sourceFilter", new string('a', 33));
        CheckDenied("overlong source id beside valid id is malformed",
            Validate(["court", new string('a', 33)], filterPresent: true),
            EvidenceSourceCatalogValidator.CodeMalformedRequest, "sourceFilter", new string('a', 33));
        CheckDenied("partial unknown filter rejects the whole request",
            Validate(["court", "history"], filterPresent: true),
            EvidenceSourceCatalogValidator.CodeSourceUnavailable, "sourceFilter", "court", "history");

        // Rejections: key presence and null values (partially valid payloads).
        CheckDenied("null request is malformed", EvidenceSourceCatalogValidator.Validate(null),
            EvidenceSourceCatalogValidator.CodeMalformedRequest, "request");
        CheckDenied("present null source filter is malformed",
            Validate(filter: null, filterPresent: true),
            EvidenceSourceCatalogValidator.CodeMalformedRequest, "sourceFilter");
        CheckDenied("absent key with a value is malformed",
            Validate(filter: ["court"], filterPresent: false),
            EvidenceSourceCatalogValidator.CodeMalformedRequest, "sourceFilter", "court");
        CheckDenied("present null supplied fields is malformed",
            Validate(fields: null, fieldsPresent: true),
            EvidenceSourceCatalogValidator.CodeMalformedRequest, "suppliedFieldNames");

        // Rejections: private, mutation and entitlement field names.
        string[] privateFields =
        [
            "ownerName", "ownerContact", "contactName", "phone", "mobile", "email", "aadhaar",
            "pan", "passport", "documentNumber", "registrationNumber", "surveyNumber", "caseNumber",
            "addressLine", "pinCode", "accountNumber", "ifsc", "bankAccount",
        ];
        string[] mutationFields =
        [
            "create", "update", "updateById", "patch", "delete", "remove", "submit", "apply",
            "mutate", "mutation", "save", "write", "upsert", "insert", "truncate",
        ];
        string[] entitlementFields =
        [
            "entitlement", "entitlementId", "entitlementGrant", "entitlementGrants",
            "role", "roles", "permissions", "isAdmin", "admin", "authorization",
            "authorize", "scope", "scopes",
        ];

        foreach (var field in privateFields)
            CheckDenied("private field '" + field + "' is malformed",
                Validate(fields: [field], fieldsPresent: true),
                EvidenceSourceCatalogValidator.CodeMalformedRequest, "suppliedFieldNames", field);

        foreach (var field in mutationFields)
            CheckDenied("mutation field '" + field + "' is malformed",
                Validate(fields: [field], fieldsPresent: true),
                EvidenceSourceCatalogValidator.CodeMalformedRequest, "suppliedFieldNames", field);

        foreach (var field in entitlementFields)
            CheckDenied("entitlement field '" + field + "' is malformed",
                Validate(fields: [field], fieldsPresent: true),
                EvidenceSourceCatalogValidator.CodeMalformedRequest, "suppliedFieldNames", field);

        CheckDenied("overlong field name is malformed",
            Validate(fields: [new string('z', 65)], fieldsPresent: true),
            EvidenceSourceCatalogValidator.CodeMalformedRequest, "suppliedFieldNames", new string('z', 65));
        Check(Validate(fields: [new string('z', 64)], fieldsPresent: true).IsValid,
            "64-character field name is accepted");
        CheckDenied("257 supplied fields are malformed",
            Validate(fields: Enumerable.Range(0, 257).Select(index => "f" + index).ToArray(), fieldsPresent: true),
            EvidenceSourceCatalogValidator.CodeMalformedRequest, "suppliedFieldNames");
        CheckDenied("private field beside a neutral field is malformed",
            Validate(fields: ["neutralField", "phone"], fieldsPresent: true),
            EvidenceSourceCatalogValidator.CodeMalformedRequest, "suppliedFieldNames", "phone");

        // Bounded-error sweep over a hostile matrix.
        var hostileRequests = new EvidenceSourceCatalogQueryRequest[]
        {
            null!,
            Request(["history"], true),
            Request(["court", "court"], true),
            Request([new string('a', 33)], true),
            Request([], true),
            Request(null, true),
            Request(["court"], false),
            Request(fields: null, fieldsPresent: true),
            Request(fields: ["phone"], fieldsPresent: true),
            Request(fields: ["entitlement"], fieldsPresent: true),
            Request(fields: [new string('q', 65)], fieldsPresent: true),
            Request(fields: Enumerable.Range(0, 257).Select(index => "f" + index).ToArray(), fieldsPresent: true),
        };

        foreach (var request in hostileRequests)
        {
            var result = EvidenceSourceCatalogValidator.Validate(request);
            Check(!result.IsValid && result.Catalog is null, "hostile request is fully denied");
            Check(result.Errors.Length == 1, "hostile request yields exactly one bounded error");
            var error = result.Errors[0];
            Check(error.ClientSafe && EvidenceSourceCatalogValidator.ErrorCodes.Contains(error.Code)
                    && ClosedFields.Contains(error.Field)
                    && (error.Message == "Malformed request. No catalog or value is echoed."
                        || error.Message == "Unknown source id. The closed catalog contains seven sources."),
                "hostile request error is closed, client-safe and bounded");
        }

        // Structural: no result type exposes a property identifier or a
        // count/price/score/PII member, and every catalog entry is association-free.
        foreach (var type in new[]
        {
            typeof(EvidenceSourceCatalogValidationResult),
            typeof(EvidenceSourceCatalog),
            typeof(EvidenceSourceEntry),
            typeof(EvidenceSourceRoute),
            typeof(EvidenceSourceCoverage),
            typeof(EvidenceSourceCatalogQueryRequest),
        })
        {
            foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
                Check(!ForbiddenResultMembers.Contains(property.Name),
                    type.Name + " exposes no forbidden property member " + property.Name);
        }

        Check(typeof(EvidenceSourceEntry).GetProperty("PropertyAssociation")!.PropertyType == typeof(bool),
            "property association is represented only by a boolean flag");
        Check(catalog.Sources.All(source => !source.PropertyAssociation),
            "every default catalog entry has PropertyAssociation false");
        Check(asrOnly.Catalog!.Sources.All(source => !source.PropertyAssociation),
            "filtered catalog entries carry no property association");
        Check(EvidenceSourceCatalog.Default.RoutePaths.All(path => !path.Contains("property-1", StringComparison.Ordinal)),
            "no route path embeds a property identifier");
    return checks;
    }
}
