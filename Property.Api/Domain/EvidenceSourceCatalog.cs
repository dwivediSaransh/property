using System.Collections.Immutable;

namespace Property.Api.Domain;

// Pure immutable catalog of the seven reviewed synthetic evidence sources and
// their fourteen preview routes. Language-neutral: no transport, identity,
// provider, persistence, scoring, pricing or property association types.
// Source-specific synthetic fixture namespaces are never aliases and must never
// be joined, inferred or reconciled as the same property.
public enum EvidenceSourceCoverageLevel
{
    RouteMetadataOnly,
}

public enum EvidenceSourceIndexState
{
    NotIndexed,
}

public sealed record EvidenceSourceRoute(
    string Id,
    string Method,
    string Path,
    string RoutePairId,
    string SyntheticFixtureNamespace);

public sealed record EvidenceSourceCoverage(
    EvidenceSourceCoverageLevel Level,
    ImmutableArray<string> Supports,
    ImmutableArray<string> DoesNotSupport,
    EvidenceSourceIndexState IndexState)
{
    public static readonly EvidenceSourceCoverage RouteMetadataOnly = new(
        EvidenceSourceCoverageLevel.RouteMetadataOnly,
        ["route-discovery", "synthetic-fixture-namespace", "limitation-disclosure"],
        ["record-data", "document-retrieval", "clearance-conclusion", "fixture-join"],
        EvidenceSourceIndexState.NotIndexed);
}

public sealed record EvidenceSourceEntry(
    string Id,
    string DisplayName,
    string SourceKind,
    string RoutePairId,
    ImmutableArray<EvidenceSourceRoute> Routes,
    EvidenceSourceCoverage Coverage,
    ImmutableArray<string> Limitations,
    bool NoClearance,
    bool FixtureJoinProhibited,
    bool PropertyAssociation)
{
    public static EvidenceSourceEntry Create(
        string id,
        string displayName,
        string sourceKind,
        string routePairId,
        ImmutableArray<EvidenceSourceRoute> routes,
        EvidenceSourceCoverage coverage,
        ImmutableArray<string> limitations,
        bool noClearance = true,
        bool fixtureJoinProhibited = true,
        bool propertyAssociation = false)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Source id must be non-empty.", nameof(id));
        if (routes.IsDefaultOrEmpty)
            throw new ArgumentException("A source must declare at least one route.", nameof(routes));
        if (limitations.IsDefaultOrEmpty)
            throw new ArgumentException("A source must declare at least one limitation.", nameof(limitations));
        if (coverage.Level != EvidenceSourceCoverageLevel.RouteMetadataOnly)
            throw new ArgumentException("Only route-metadata coverage is cataloged.", nameof(coverage));

        return new EvidenceSourceEntry(
            id, displayName, sourceKind, routePairId, routes, coverage, limitations,
            noClearance, fixtureJoinProhibited, propertyAssociation);
    }
}

public sealed record EvidenceSourceCatalog(ImmutableArray<EvidenceSourceEntry> Sources)
{
    public const string ProvenanceKind = "SYNTHETIC_LOCAL_PREVIEW";

    public static EvidenceSourceCatalog Default { get; } = Create(DefaultSources().ToImmutableArray());

    public static EvidenceSourceCatalog Create(ImmutableArray<EvidenceSourceEntry> sources)
    {
        if (sources.IsDefaultOrEmpty)
            throw new ArgumentException("A catalog must declare at least one source.", nameof(sources));
        return new EvidenceSourceCatalog(sources);
    }

    public ImmutableArray<string> SourceIds => Sources.Select(source => source.Id).ToImmutableArray();

    public ImmutableArray<EvidenceSourceRoute> Routes =>
        Sources.SelectMany(source => source.Routes).ToImmutableArray();

    public ImmutableArray<string> RoutePaths => Routes.Select(route => route.Path).ToImmutableArray();

    public EvidenceSourceEntry? Find(string id) =>
        Sources.FirstOrDefault(source => string.Equals(source.Id, id, StringComparison.Ordinal));

    public bool Contains(string id) => Find(id) is not null;

    // Exact, case-sensitive filter in canonical catalog order. An unknown id
    // yields an empty catalog, so callers must check Contains first.
    public EvidenceSourceCatalog Filter(ImmutableHashSet<string> sourceIds)
    {
        var filtered = Sources.Where(source => sourceIds.Contains(source.Id)).ToImmutableArray();
        return Create(filtered);
    }

    private static EvidenceSourceEntry Source(
        string id,
        string displayName,
        string sourceKind,
        string routePairId,
        params EvidenceSourceRoute[] routes) =>
        EvidenceSourceEntry.Create(
            id, displayName, sourceKind, routePairId,
            routes.ToImmutableArray(),
            EvidenceSourceCoverage.RouteMetadataOnly,
            LimitationsFor(id));

    private static ImmutableArray<string> LimitationsFor(string id) => id switch
    {
        "registry" =>
        [
            "Synthetic registry fixtures are not extracts from any revenue office and no registration number, document or party is authentic.",
            "The route describes its operation and limitations only; it does not return transaction or encumbrance data in this catalog.",
            "Any later service may return synthetic records only, never an authentic extract and never a clearance conclusion."
        ],
        "record_of_rights" =>
        [
            "Synthetic RoR fixtures are not extracts from any revenue office and no survey, mutation or document reference is authentic.",
            "The route pair describes extract and mutation operations only; this catalog returns no mutation history or record payload.",
            "A later service may return synthetic records only, never an authentic extract and never a title or clearance conclusion."
        ],
        "court" =>
        [
            "Synthetic court fixtures are not extracts from any court or tribunal and no case number, party or filing is authentic.",
            "The route pair describes record and tribunal scope operations only; this catalog returns no case data.",
            "Zero matches or unavailable coverage are never coerced to clean litigation and never imply clearance."
        ],
        "maharera" =>
        [
            "Synthetic MahaRERA fixtures are not extracts from the regulator and no registration number, project or promoter identity is authentic.",
            "Promoter identities remain anonymized closed codes; no personal data is accepted or returned.",
            "The route pair describes project and promoter operations only; this catalog returns no project or promoter record."
        ],
        "municipal_tax" =>
        [
            "Synthetic municipal fixtures are not extracts from any municipal authority and no assessment, receipt or payment reference is authentic.",
            "The route pair describes assessment and dues operations only; this catalog returns no tax amount, dues status or payment instruction.",
            "Unavailable coverage is never reported as paid, cleared or settled."
        ],
        "cersai" =>
        [
            "Synthetic CERSAI fixtures are not extracts from the security-interest registry and no asset identifier, charge or lender is authentic.",
            "The route pair describes security-interest and charge operations only; this catalog returns no charge register or satisfaction status.",
            "NOT_INDEXED or unavailable coverage is never reported as free of encumbrances or as satisfied."
        ],
        "asr_stamp_duty" =>
        [
            "Synthetic ASR fixtures are not ready-reckoner outputs from any authority and no rate, unit or valuation is authentic.",
            "Stamp duty content is guidance only; it is not a computation, a demand, a receipt or a payment instruction.",
            "The route pair describes valuation and guidance operations only; this catalog returns no price, rate or score."
        ],
        _ => throw new ArgumentException($"Unknown evidence source id '{id}'.", nameof(id))
    };

    private static EvidenceSourceRoute Route(
        string id,
        string path,
        string routePairId,
        string syntheticFixtureNamespace) =>
        new(id, "GET", path, routePairId, syntheticFixtureNamespace);

    private static EvidenceSourceEntry[] DefaultSources() =>
    [
        Source(
            "registry",
            "Registry Transactions and Encumbrance",
            "land-registry",
            "REGISTRY",
            Route("GET_REGISTRY_TRANSACTIONS", "/property/preview/registry/transactions", "REGISTRY", "SYN-REG-TRANSACTION"),
            Route("GET_REGISTRY_ENCUMBRANCE", "/property/preview/registry/encumbrance", "REGISTRY", "SYN-REG-ENCUMBRANCE")),
        Source(
            "record_of_rights",
            "Record of Rights Extract and Mutations",
            "revenue-office-record",
            "ROR",
            Route("GET_ROR_EXTRACT", "/property/preview/ror/extract", "ROR", "SYN-ROR-EXTRACT"),
            Route("GET_ROR_MUTATIONS", "/property/preview/ror/mutations", "ROR", "SYN-ROR-MUTATIONS")),
        Source(
            "court",
            "Court Records and Tribunals",
            "judicial-record",
            "COURT",
            Route("GET_COURT_RECORDS", "/property/preview/court/records", "COURT", "SYN-CRT-RECORDS"),
            Route("GET_COURT_TRIBUNALS", "/property/preview/court/tribunals", "COURT", "SYN-CRT-TRIBUNALS")),
        Source(
            "maharera",
            "MahaRERA Projects and Promoters",
            "real-estate-regulator",
            "MAHARERA",
            Route("GET_MAHARERA_PROJECTS", "/property/preview/maharera/projects", "MAHARERA", "SYN-MR-PROJECTS"),
            Route("GET_MAHARERA_PROMOTERS", "/property/preview/maharera/promoters", "MAHARERA", "SYN-MR-PROMOTERS")),
        Source(
            "municipal_tax",
            "Municipal Tax Assessment and Dues",
            "municipal-assessment",
            "TAX",
            Route("GET_TAX_ASSESSMENT", "/property/preview/tax/assessment", "TAX", "SYN-TAX-ASSESSMENT"),
            Route("GET_TAX_DUES", "/property/preview/tax/dues", "TAX", "SYN-TAX-DUES")),
        Source(
            "cersai",
            "CERSAI Security Interests and Charges",
            "security-interest-registry",
            "CERSAI",
            Route("GET_CERSAI_SECURITY_INTERESTS", "/property/preview/encumbrance/cersai", "CERSAI", "SYN-CER-SECURITY"),
            Route("GET_CERSAI_CHARGES", "/property/preview/encumbrance/charges", "CERSAI", "SYN-CER-CHARGES")),
        Source(
            "asr_stamp_duty",
            "ASR Ready Reckoner and Stamp Duty Guidance",
            "valuation-guidance",
            "ASR",
            Route("GET_ASR_VALUATION", "/property/preview/valuation/asr", "ASR", "SYN-ASR-VALUATION"),
            Route("GET_STAMP_DUTY_GUIDANCE", "/property/preview/valuation/stamp-duty", "ASR", "SYN-ASR-STAMP-DUTY")),
    ];
}