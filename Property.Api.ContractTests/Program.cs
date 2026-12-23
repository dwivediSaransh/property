using System.Diagnostics;
using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.DependencyInjection;
using Property.Api;
using Property.Api.Application;
using Property.Api.Infrastructure;

var checks = 0;
void Check(bool condition, string label)
{
    if (!condition) throw new InvalidOperationException(label);
    checks++;
    Console.WriteLine($"PASS {label}");
}

// MHP-NET-102 focused runner: the canonical suite still contains the
// pre-existing RED gate in RegistryTransactionPreviewCompatibilityChecks
// (clean-at-HEAD web verification-trust.ts lacks VerificationRegistryBadgeView),
// owned by foreign work outside this story's exact scope. This filter runs ONLY
// this story's new pure domain/validator/contract checks so they can be exercised
// explicitly without touching that gate. No HTTP endpoint, real data, entitlement,
// title inference, property-count inference or persistence is involved.
if (args.Length == 1 && args[0] == "--market-sample-validator")
{
    var focusedChecks = await MarketSampleValidatorChecks.RunAsync();
    Console.WriteLine($"{focusedChecks} MHP-NET-102 market sample validator checks passed (focused)");
    return;
}

// MHP-NET-103 focused runner: the pure eligibility classifier checks. The full
// suite also carries the pre-existing foreign RED gate in
// RegistryTransactionPreviewCompatibilityChecks, so this filter exercises the
// new classifier without touching any other story's gate. No HTTP endpoint,
// live source, provider, persistence, entitlement, title inference or
// property-count inference is involved.
if (args.Length == 1 && args[0] == "--market-sample-eligibility")
{
    var focusedEligibilityChecks = await MarketSampleEligibilityChecks.RunAsync();
    Console.WriteLine($"{focusedEligibilityChecks} MHP-NET-103 market sample eligibility checks passed (focused)");
    return;
}

// MHP-NET-104 focused runner: the pure recorded-area normalizer (exact rational
// conversion, basis retention, 6-decimal half-up rendering, zero/negative/overflow
// rejection and flat-plot denominator reconciliation). The full suite also carries
// a pre-existing RED gate in RegistryTransactionPreviewCompatibilityChecks owned
// by foreign work outside this story's scope, so this filter exercises the new
// normalizer without touching any other story's gate.
if (args.Length == 1 && args[0] == "--market-area-normalization")
{
    var focusedNormalizationChecks = await MarketAreaNormalizationChecks.RunAsync();
    Console.WriteLine($"{focusedNormalizationChecks} MHP-NET-104 market area normalization checks passed (focused)");
    return;
}

// MHP-NET-105 focused runner: the canonical suite still stops at the same
// pre-existing RED gate in RegistryTransactionPreviewCompatibilityChecks
// (clean-at-HEAD web verification-trust.ts lacks VerificationRegistryBadgeView),
// owned by foreign work outside this story's exact scope. This filter runs ONLY
// this story's new pure domain checks so they can be exercised explicitly
// without touching that gate. No HTTP endpoint, live source, provider,
// persistence, entitlement, title inference, property-count inference or
// deployment is involved.
if (args.Length == 1 && args[0] == "--market-sale-deduplication")
{
    var focusedDeduplicationChecks = await MarketSaleDeduplicationChecks.RunAsync();
    Console.WriteLine($"{focusedDeduplicationChecks} MHP-NET-105 market sale deduplication checks passed (focused)");
    return;
}

// MHP-NET-106 focused runner: the pure comparable cohort selection checks.
// The canonical full suite also registers them below; this filter exercises
// the new selection explicitly without touching any other story's gate. No
// HTTP endpoint, live source, provider, persistence, entitlement, statistical
// computation, title inference or property-count inference is involved.
if (args.Length == 1 && args[0] == "--market-comparable-selection")
{
    var focusedSelectionChecks = await MarketComparableSelectionChecks.RunAsync();
    Console.WriteLine($"{focusedSelectionChecks} MHP-NET-106 market comparable selection checks passed (focused)");
    return;
}

// MHP-NET-107 focused runner: the pure per-transaction registered-rate statistics
// checks (hand-calculated odd/even/endpoint values, linear P25/P75, the defined
// 2-decimal half-up contract precision, bounded arithmetic, empty/non-positive/
// overflow/precision rejections, outlier inclusion, determinism and input
// immutability). The canonical full suite also registers them below. No HTTP
// endpoint, live source, provider, persistence, entitlement, statistical
// conclusion, title inference or property-count inference is involved.
if (args.Length == 1 && args[0] == "--market-rate-statistics")
{
    var focusedStatisticsChecks = await MarketRateStatisticsChecks.RunAsync();
    Console.WriteLine($"{focusedStatisticsChecks} MHP-NET-107 market rate statistics checks passed (focused)");
    return;
}

// MHP-NET-108 focused runner: the pure suppression policy checks (boundaries,
// exact zero vs missing, coverage suppression, distinct labels/denominators,
// independence, validation and the five offline contract goldens). The
// canonical full suite also registers them above. No HTTP endpoint, live
// source, provider, persistence, entitlement or statistical computation.
if (args.Length == 1 && args[0] == "--market-metric-suppression")
{
    var focusedSuppressionChecks = await MarketMetricSuppressionChecks.RunAsync();
    Console.WriteLine($"{focusedSuppressionChecks} MHP-NET-108 market metric suppression checks passed (focused)");
    return;
}

// MHP-NET-077 focused runner: the full suite has a pre-existing RED gate in
// RegistryTransactionPreviewCompatibilityChecks (clean-at-HEAD web
// verification-trust.ts lacks VerificationRegistryBadgeView), owned by foreign
// work outside this story's exact scope. This filter runs ONLY this story's new
// checks so they can be exercised explicitly without touching that gate.
if (args.Length == 1 && args[0] == "--maharera-validator")
{
    var focusedChecks = await MahaReraValidatorChecks.RunAsync();
    Console.WriteLine($"{focusedChecks} MahaRera validator checks passed (focused)");
    return;
}

// MHP-NET-078 focused runner: the canonical suite has the same pre-existing
// RED gate in RegistryTransactionPreviewCompatibilityChecks (clean-at-HEAD web
// verification-trust.ts lacks VerificationRegistryBadgeView / 'REGISTRY
// UNAVAILABLE'), owned by foreign work outside this story's exact scope. This
// filter runs ONLY this story's new service checks so they can be exercised
// explicitly without touching that gate.
if (args.Length == 1 && args[0] == "--maharera-preview")
{
    var focusedChecks = await MahaReraPreviewServiceChecks.RunAsync();
    Console.WriteLine($"{focusedChecks} MahaRera preview-service checks passed (focused)");
    return;
}

// MHP-NET-079 focused runner: the canonical suite still stops at the same
// pre-existing RED gate in RegistryTransactionPreviewCompatibilityChecks
// (clean-at-HEAD web verification-trust.ts lacks 'REGISTRY UNAVAILABLE'), which
// is outside this story's exact scope. This filter boots the real numeric
// loopback host and runs ONLY the new MahaRERA HTTP endpoint checks, so the wire
// wiring can be exercised explicitly without touching that foreign gate.
if (args.Length == 1 && args[0] == "--maharera-endpoints")
{
    await using var mahaApp = PropertyApplication.Build([], "http://127.0.0.1:0");
    await mahaApp.StartAsync();
    var mahaAddress = mahaApp.Services.GetRequiredService<IServer>()
        .Features.Get<IServerAddressesFeature>()!.Addresses.Single();
    using var mahaClient = new HttpClient { BaseAddress = new Uri(mahaAddress) };
    var focusedChecks = await MahaReraEndpointChecks.RunAsync(mahaClient, mahaApp.Services);
    Console.WriteLine($"{focusedChecks} MahaRera endpoint checks passed (focused)");
    await mahaApp.StopAsync();
    return;
}

// MHP-NET-080 focused runner: the canonical suite still stops at the same
// pre-existing RED gate in RegistryTransactionPreviewCompatibilityChecks
// (clean-at-HEAD web verification-trust.ts lacks 'REGISTRY UNAVAILABLE'), which
// is outside this story's exact scope. This filter boots the real numeric
// loopback host and runs ONLY the new MahaRERA cross-layer parity checks so the
// enum/field/locale/disclosure reconciliation can be exercised explicitly
// without touching that foreign gate.
if (args.Length == 1 && args[0] == "--maharera-compatibility")
{
    await using var mahaParityApp = PropertyApplication.Build([], "http://127.0.0.1:0");
    await mahaParityApp.StartAsync();
    var mahaParityAddress = mahaParityApp.Services.GetRequiredService<IServer>()
        .Features.Get<IServerAddressesFeature>()!.Addresses.Single();
    using var mahaParityClient = new HttpClient { BaseAddress = new Uri(mahaParityAddress) };
    var focusedChecks = await MahaReraPreviewCompatibilityChecks.RunAsync(
        mahaParityClient, mahaParityApp.Services, async () =>
        {
            using var scope = mahaParityApp.Services.CreateScope();
            return await scope.ServiceProvider.GetRequiredService<IPropertyAccess>()
                .CurrentPrincipalAsync(default) is not null;
        });
    Console.WriteLine($"{focusedChecks} MahaRERA compatibility checks passed (focused)");
    await mahaParityApp.StopAsync();
    return;
}

// MHP-NET-092 focused runner: the canonical suite still stops at the same
// pre-existing RED gate in RegistryTransactionPreviewCompatibilityChecks
// (clean-at-HEAD web verification-trust.ts lacks VerificationRegistryBadgeView),
// owned by foreign work outside this story's exact scope. This filter runs ONLY
// this story's new pure domain/validator checks so they can be exercised
// explicitly without touching that gate. No HTTP endpoint, provider or
// persistence is involved.
if (args.Length == 1 && args[0] == "--asr-validator")
{
    var focusedChecks = await AsrValidatorChecks.RunAsync();
    Console.WriteLine($"{focusedChecks} ASR validator/domain checks passed (focused)");
    return;
}

// MHP-NET-093 focused runner: the canonical suite still stops at the same
// pre-existing RED gate in RegistryTransactionPreviewCompatibilityChecks
// (clean-at-HEAD web verification-trust.ts lacks VerificationRegistryBadgeView),
// owned by foreign work outside this story's exact scope. This filter runs ONLY
// this story's new service checks against the real synthetic adapter so the
// port, service, null non-coercion, cancellation and isolation can be exercised
// explicitly without touching that gate. No HTTP endpoint, provider or
// persistence is involved.
if (args.Length == 1 && args[0] == "--asr-service")
{
    var focusedChecks = await AsrServiceChecks.RunAsync();
    Console.WriteLine($"{focusedChecks} ASR service checks passed (focused)");
    return;
}

// MHP-NET-094 focused runner: the canonical suite still stops at the same
// pre-existing RED gate in RegistryTransactionPreviewCompatibilityChecks
// (clean-at-HEAD web verification-trust.ts lacks VerificationRegistryBadgeView),
// owned by foreign work outside this story's exact scope. This filter boots
// the real numeric loopback host and runs ONLY the new MHP-NET-094 HTTP
// endpoint checks so the wire wiring can be exercised explicitly without
// touching that foreign gate.
if (args.Length == 1 && args[0] == "--asr-endpoints")
{
    await using var asrApp = PropertyApplication.Build([], "http://127.0.0.1:0");
    await asrApp.StartAsync();
    var asrAddress = asrApp.Services.GetRequiredService<IServer>()
        .Features.Get<IServerAddressesFeature>()!.Addresses.Single();
    using var asrClient = new HttpClient { BaseAddress = new Uri(asrAddress) };
    var focusedChecks = await AsrEndpointChecks.RunAsync(asrClient, asrApp.Services);
    Console.WriteLine($"{focusedChecks} ASR endpoint checks passed (focused)");
    await asrApp.StopAsync();
    return;
}

// MHP-NET-095 focused runner: the canonical suite still stops at the same
// pre-existing RED gate in RegistryTransactionPreviewCompatibilityChecks
// (clean-at-HEAD web verification-trust.ts lacks VerificationRegistryBadgeView),
// owned by foreign work outside this story's exact scope. This filter boots
// the real numeric loopback host and runs ONLY the new MHP-NET-095 cross-layer
// parity checks (contract <-> backend domain enums/null invariants <-> live
// NET094 wire <-> web verification-trust LD-04 <-> mobile ASR schema/fixtures)
// so the acceptance can be exercised explicitly without touching that foreign
// gate. No client cutover, provider, persistence, payment or device is involved.
if (args.Length == 1 && args[0] == "--asr-parity")
{
    await using var parityApp = PropertyApplication.Build([], "http://127.0.0.1:0");
    await parityApp.StartAsync();
    var parityAddress = parityApp.Services.GetRequiredService<IServer>()
        .Features.Get<IServerAddressesFeature>()!.Addresses.Single();
    using var parityClient = new HttpClient { BaseAddress = new Uri(parityAddress) };
    var focusedChecks = await AsrParityChecks.RunAsync(parityClient);
    Console.WriteLine($"{focusedChecks} ASR cross-layer parity checks passed (focused)");
    await parityApp.StopAsync();
    return;
}

// MHP-NET-096 focused runner: the canonical suite still stops at the same
// pre-existing RED gate in RegistryTransactionPreviewCompatibilityChecks
// (clean-at-HEAD web verification-trust.ts lacks VerificationRegistryBadgeView),
// owned by foreign work outside this story's exact scope. This filter runs ONLY
// the new MHP-NET-096 contract JSON consistency suite (closed seven ids, stable
// order, exact fourteen-route inventory checked against PropertyApplication.cs,
// synthetic provenance, limitations, fixture-join/no-clearance rules, forbidden
// count/price/score/PII-shaped keys and the positive/unavailable/malformed
// examples) so the acceptance can be exercised explicitly without touching that
// foreign gate. No HTTP endpoint, live source, provider, persistence or client
// cutover is involved.
if (args.Length == 1 && args[0] == "--evidence-sources")
{
    var focusedChecks = await EvidenceSourceCatalogContractChecks.RunAsync();
    Console.WriteLine($"{focusedChecks} evidence source catalog contract checks passed (focused)");
    return;
}

// MHP-NET-097 focused runner: the canonical suite still stops at the same
// pre-existing RED gate in RegistryTransactionPreviewCompatibilityChecks
// (clean-at-HEAD web verification-trust.ts lacks VerificationRegistryBadgeView),
// owned by foreign work outside this story's exact scope. This filter runs ONLY
// this story's new pure domain/validator checks so the default catalog, exact
// source filters, partial-payload rejection, unknown/duplicate/overlong inputs,
// private/mutation/entitlement fields, bounded errors and no-echo/no-property-id
// rules can be exercised explicitly without touching that gate. No HTTP endpoint,
// live source, provider, persistence or client cutover is involved.
if (args.Length == 1 && args[0] == "--evidence-source-catalog")
{
    var focusedChecks = await EvidenceSourceCatalogValidatorChecks.RunAsync();
    Console.WriteLine($"{focusedChecks} evidence source catalog validator checks passed (focused)");
    return;
}

// MHP-NET-098 focused runner: this story's application service composes the
// NET097 catalog and is checked against the accepted NET096 contract. This
// filter runs ONLY the new service checks (full catalog, exact single/multi
// filters in canonical order, 404/400 mapping, missing-evidence
// non-assessment, forbidden members, order/repeatability and cancellation) so
// the acceptance can be exercised explicitly. No HTTP endpoint, live source,
// provider, persistence or client cutover is involved.
if (args.Length == 1 && args[0] == "--evidence-source-catalog-service")
{
    var focusedChecks = await EvidenceSourceCatalogServiceChecks.RunAsync();
    Console.WriteLine($"{focusedChecks} evidence source catalog service checks passed (focused)");
    return;
}

// MHP-NET-099 focused runner: boots the real numeric loopback host and runs
// ONLY the new catalog HTTP endpoint checks (closed seven-source envelope,
// exact single/multi/all filters in canonical order, 404 without echo,
// duplicate/overlong/private/mutation/entitlement/oversized rejections with
// bounded 400s, non-GET rejection inside the closed 200/400/404 status set,
// forged headers granting nothing, unchanged neighbouring routes, DI wiring
// and determinism). The canonical suite still stops at the same pre-existing
// RED gate in RegistryTransactionPreviewCompatibilityChecks (clean-at-HEAD web
// verification-trust.ts lacks VerificationRegistryBadgeView), owned by foreign
// work outside this story's exact scope, so this filter exercises the new
// acceptance explicitly. No live provider, persistence, identity, entitlement,
// property association, client cutover or deployment is involved.
if (args.Length == 1 && args[0] == "--evidence-endpoints")
{
    await using var evidenceApp = PropertyApplication.Build([], "http://127.0.0.1:0");
    await evidenceApp.StartAsync();
    var evidenceAddress = evidenceApp.Services.GetRequiredService<IServer>()
        .Features.Get<IServerAddressesFeature>()!.Addresses.Single();
    using var evidenceClient = new HttpClient { BaseAddress = new Uri(evidenceAddress) };
    var focusedChecks = await EvidenceSourceCatalogEndpointChecks.RunAsync(
        evidenceClient, evidenceApp.Services);
    Console.WriteLine($"{focusedChecks} MHP-NET-099 endpoint checks passed (focused)");
    await evidenceApp.StopAsync();
    return;
}

    // MHP-NET-100 focused runner: boots the real numeric loopback host and runs
    // ONLY the new cross-layer parity checks (contract/domain/HTTP inventory,
    // canonical order and determinism, 404/400 bounded failures without echo,
    // web LD-01..07 mapping or recorded vocabulary differences, mobile
    // EvidenceSummarySchema fixtures/fallback, fail-closed missing coverage,
    // recursive PII/entitlement/count/price/score key scans, exact domain member
    // sets, no client copy into API source and non-vacuity predicates). No live
    // provider, persistence, identity, entitlement, property association, client
    // cutover or deployment is involved.
    if (args.Length == 1 && args[0] == "--evidence-parity")
    {
        await using var parityApp = PropertyApplication.Build([], "http://127.0.0.1:0");
        await parityApp.StartAsync();
        var parityAddress = parityApp.Services.GetRequiredService<IServer>()
            .Features.Get<IServerAddressesFeature>()!.Addresses.Single();
        using var parityClient = new HttpClient { BaseAddress = new Uri(parityAddress) };
        var focusedChecks = await EvidenceSourceCatalogParityChecks.RunAsync(
            parityClient, parityApp.Services);
        Console.WriteLine($"{focusedChecks} MHP-NET-100 evidence catalog cross-layer parity checks passed (focused)");
        await parityApp.StopAsync();
        return;
    }

// MHP-NET-082 focused runner: the canonical suite still stops at the same
// pre-existing RED gate in RegistryTransactionPreviewCompatibilityChecks
// (clean-at-HEAD web verification-trust.ts literal), owned by foreign work
// outside this story's exact scope. This filter runs ONLY this story's new
// pure domain/validator checks so they can be exercised explicitly without
// touching that gate. No HTTP endpoint, provider or persistence is involved.
if (args.Length == 1 && args[0] == "--municipal-tax-validator")
{
    var focusedChecks = await MunicipalTaxValidatorChecks.RunAsync();
    Console.WriteLine($"{focusedChecks} Municipal Tax validator checks passed (focused)");
    return;
}

// MHP-NET-083 focused runner: the canonical suite still stops at the same
// pre-existing RED gate in RegistryTransactionPreviewCompatibilityChecks
// (clean-at-HEAD web verification-trust.ts literal), owned by foreign work
// outside this story's exact scope. This filter runs ONLY this story's new
// provider/service checks so they can be exercised explicitly without touching
// that gate. No HTTP endpoint, provider, persistence or client cutover here.
if (args.Length == 1 && args[0] == "--municipal-tax-preview")
{
    var focusedChecks = await MunicipalTaxPreviewServiceChecks.RunAsync();
    Console.WriteLine($"{focusedChecks} Municipal Tax preview-service checks passed (focused)");
    return;
}

// MHP-NET-084 focused runner: the canonical suite still stops at the same
// pre-existing RED gate in RegistryTransactionPreviewCompatibilityChecks
// (clean-at-HEAD web verification-trust.ts literal), owned by foreign work
// outside this story's exact scope. This filter boots the real numeric
// loopback host and runs ONLY the new Municipal Tax HTTP endpoint checks so
// the wire wiring can be exercised explicitly without touching that gate.
if (args.Length == 1 && args[0] == "--municipal-tax-endpoints")
{
    await using var taxApp = PropertyApplication.Build([], "http://127.0.0.1:0");
    await taxApp.StartAsync();
    var taxAddress = taxApp.Services.GetRequiredService<IServer>()
        .Features.Get<IServerAddressesFeature>()!.Addresses.Single();
    using var taxClient = new HttpClient { BaseAddress = new Uri(taxAddress) };
    var focusedChecks = await MunicipalTaxEndpointChecks.RunAsync(taxClient, taxApp.Services);
    Console.WriteLine($"{focusedChecks} Municipal Tax endpoint checks passed (focused)");
    await taxApp.StopAsync();
    return;
}

// MHP-NET-085 focused runner: the canonical suite still stops at the same
// pre-existing RED gate in RegistryTransactionPreviewCompatibilityChecks
// (clean-at-HEAD web verification-trust.ts literal), owned by foreign work
// outside this story's exact scope. This filter boots the real numeric
// loopback host and runs ONLY the new Municipal Tax cross-layer parity checks
// so enum/field/locale/disclosure reconciliation is exercised explicitly
// without touching that foreign gate.
if (args.Length == 1 && args[0] == "--municipal-tax-compatibility")
{
    await using var taxParityApp = PropertyApplication.Build([], "http://127.0.0.1:0");
    await taxParityApp.StartAsync();
    var taxParityAddress = taxParityApp.Services.GetRequiredService<IServer>()
        .Features.Get<IServerAddressesFeature>()!.Addresses.Single();
    using var taxParityClient = new HttpClient { BaseAddress = new Uri(taxParityAddress) };
    var focusedChecks = await MunicipalTaxPreviewCompatibilityChecks.RunAsync(
        taxParityClient, taxParityApp.Services, async () =>
        {
            using var scope = taxParityApp.Services.CreateScope();
            return await scope.ServiceProvider.GetRequiredService<IPropertyAccess>()
                .CurrentPrincipalAsync(default) is not null;
        });
    Console.WriteLine($"{focusedChecks} Municipal Tax compatibility checks passed (focused)");
    await taxParityApp.StopAsync();
    return;
}

// MHP-NET-087 focused runner: the canonical suite still stops at the same
// pre-existing RED gate in RegistryTransactionPreviewCompatibilityChecks
// (clean-at-HEAD web verification-trust.ts literal), owned by foreign work
// outside this story's exact scope. This filter runs ONLY this story's new
// pure CERSAI domain/validator checks so they can be exercised explicitly
// without touching that gate. No HTTP endpoint, provider or persistence here.
if (args.Length == 1 && args[0] == "--cersai-validator")
{
    var focusedChecks = await CersaiValidatorChecks.RunAsync();
    Console.WriteLine($"{focusedChecks} Cersai validator checks passed (focused)");
    return;
}
// MHP-NET-088 focused runner: the canonical suite still stops at the same
// pre-existing RED gate in RegistryTransactionPreviewCompatibilityChecks
// (clean-at-HEAD web verification-trust.ts literal), owned by foreign work
// outside this story's exact scope. This filter runs ONLY this story's new
// synthetic provider/service checks so they can be exercised explicitly
// without touching that gate. No HTTP endpoint, provider, persistence or
// client cutover here (NET089 route, NET090 parity remain separate stories).
if (args.Length == 1 && args[0] == "--cersai-preview")
{
    var focusedChecks = await CersaiServiceChecks.RunAsync();
    Console.WriteLine($"{focusedChecks} Cersai preview-service checks passed (focused)");
    return;
}
// MHP-NET-089 focused runner: the canonical suite still stops at the same
// pre-existing RED gate in RegistryTransactionPreviewCompatibilityChecks
// (clean-at-HEAD web verification-trust.ts literal), owned by foreign work
// outside this story's exact scope. This filter boots the real numeric
// loopback host and runs ONLY the new CERSAI HTTP endpoint checks so the
// transport wiring can be exercised explicitly without touching that gate.
if (args.Length == 1 && args[0] == "--cersai-endpoints")
{
    await using var cersaiApp = PropertyApplication.Build([], "http://127.0.0.1:0");
    await cersaiApp.StartAsync();
    var cersaiAddress = cersaiApp.Services.GetRequiredService<IServer>()
        .Features.Get<IServerAddressesFeature>()!.Addresses.Single();
    using var cersaiClient = new HttpClient { BaseAddress = new Uri(cersaiAddress) };
    var focusedChecks = await CersaiEndpointChecks.RunAsync(cersaiClient, cersaiApp.Services);
    Console.WriteLine($"{focusedChecks} CERSAI endpoint checks passed (focused)");
    await cersaiApp.StopAsync();
    return;
}

// MHP-NET-090 focused runner: the canonical suite still stops at the same
// pre-existing RED gate in RegistryTransactionPreviewCompatibilityChecks
// (clean-at-HEAD web verification-trust.ts lacks VerificationRegistryBadgeView),
// owned by foreign work outside this story's exact scope. This filter boots the
// real numeric loopback host and runs ONLY the new MHP-NET-090 parity checks
// (contract <-> live wire <-> web verification-trust <-> mobile encumbrance
// models) so the acceptance can be exercised explicitly without touching that
// foreign gate. No client cutover or live CERSAI/provider access.
if (args.Length == 1 && args[0] == "--cersai-parity")
{
    await using var parityApp = PropertyApplication.Build([], "http://127.0.0.1:0");
    await parityApp.StartAsync();
    var parityAddress = parityApp.Services.GetRequiredService<IServer>()
        .Features.Get<IServerAddressesFeature>()!.Addresses.Single();
    using var parityClient = new HttpClient { BaseAddress = new Uri(parityAddress) };
    var focusedChecks = await CersaiParityChecks.RunAsync(parityClient);
    Console.WriteLine($"{focusedChecks} CERSAI parity checks passed (focused)");
    await parityApp.StopAsync();
    return;
}
async Task Denied(PropertyServerPrincipal? principal, string label)
{
    try
    {
        await new PropertyFoundationService(new SyntheticAccess(principal)).ResearchAvailabilityAsync();
        throw new InvalidOperationException("Unexpectedly authorized: " + label);
    }
    catch (PropertyAccessDeniedException)
    {
        Check(true, label);
    }
}

await Denied(null, "absent trusted principal denied");
await Denied(new("", "property", ["property:research:read"]), "empty subject denied");
await Denied(new(" ", "property", ["property:research:read"]), "whitespace subject denied");
await Denied(new("synthetic", "debt-free", ["property:research:read"]), "cross-app principal denied");
await Denied(new("synthetic", "property", []), "missing grant denied");
await Denied(new("synthetic", "property", ["PROPERTY:RESEARCH:READ"]), "grant case mismatch denied");

// Table-driven application-port denial/redaction suite.
var hostile = new[] { "'; DROP TABLE--", "<script>alert(1)</script>", "../../etc/passwd", "a\0b", "property:research:read\x00", "  property:research:read  " };
var denialCases = new List<(PropertyServerPrincipal? Principal, string Label, string[] Identifiers)>()
{
    (null, "null principal denied", Array.Empty<string>()),
    (new(null!, "property", ["property:research:read"]), "null subject denied", new[] { "property" }),
    (new("   ", "property", ["property:research:read"]), "whitespace subject denied", new[] { "property" }),
    (new("synthetic", null!, ["property:research:read"]), "null app denied", new[] { "synthetic" }),
    (new("synthetic", "   ", ["property:research:read"]), "whitespace app denied", new[] { "synthetic" }),
    (new("synthetic", "PROPERTY", ["property:research:read"]), "app casing mismatch denied", new[] { "synthetic", "PROPERTY" }),
    (new("synthetic", "debt-free", ["property:research:read"]), "wrong app denied", new[] { "synthetic", "debt-free" }),
    (new("synthetic", "property", null!), "null permission collection denied", new[] { "synthetic" }),
    (new("synthetic", "property", []), "empty permission collection denied", new[] { "synthetic" }),
    (new("synthetic", "property", ["PROPERTY:RESEARCH:READ"]), "grant casing mismatch denied", new[] { "synthetic" }),
};
foreach (var h in hostile)
    denialCases.Add((new(h, "property", [h]), "hostile synthetic string denied: " + h, new[] { h }));
foreach (var (principal, label, identifiers) in denialCases)
{
    try
    {
        await new PropertyFoundationService(new SyntheticAccess(principal)).ResearchAvailabilityAsync();
        throw new InvalidOperationException("Unexpectedly authorized: " + label);
    }
    catch (PropertyAccessDeniedException ex)
    {
        Check(true, label);
        foreach (var id in identifiers)
            Check(!ex.Message.Contains(id, StringComparison.Ordinal), label + " discloses no supplied identifier: " + id);
        Check(!ex.Message.Contains("synthetic", StringComparison.OrdinalIgnoreCase) || !identifiers.Contains("synthetic"),
              label + " exception redacts supplied identifiers");
    }
}
var permitted = await new PropertyFoundationService(new SyntheticAccess(
    new("synthetic", "property", ["property:research:read"]))).ResearchAvailabilityAsync();
Check(permitted.State == "UNAVAILABLE" && permitted.Reason == "SOURCE_RIGHTS_AND_OPERATIONS_PENDING"
      && permitted.Value is null, "trusted grant still yields unavailable/null; no source-rights waiver");

// Adapter that ignores a pre-cancelled token must not return a result.
using (var cancellation = new CancellationTokenSource())
{
    cancellation.Cancel();
    try
    {
        await new PropertyFoundationService(new IgnoringAccess(
            new("synthetic", "property", ["property:research:read"]))).ResearchAvailabilityAsync(cancellation.Token);
        throw new InvalidOperationException("Cancellation was ignored by service");
    }
    catch (OperationCanceledException) { Check(true, "service honors pre-cancelled token despite adapter"); }
}

// Cancellation during await propagates.
using (var cancellation = new CancellationTokenSource())
{
    var access = new DelayedAccess(new("synthetic", "property", ["property:research:read"]));
    var task = new PropertyFoundationService(access).ResearchAvailabilityAsync(cancellation.Token);
    cancellation.Cancel();
    try
    {
        await task;
        throw new InvalidOperationException("Cancellation during await ignored");
    }
    catch (OperationCanceledException) { Check(true, "service observes cancellation during await"); }
}
using (var cancellation = new CancellationTokenSource())
{
    cancellation.Cancel();
    try
    {
        await new DenyPropertyAccess().CurrentPrincipalAsync(cancellation.Token);
        throw new InvalidOperationException("Cancellation was ignored");
    }
    catch (OperationCanceledException) { Check(true, "default access adapter respects cancellation"); }
}

foreach (var unsafeAddress in new[] {
    "http://0.0.0.0:5087", "https://example.invalid", "http://127.0.0.1:5087/?token=x",
    "http://[::1]:5087/path", "http://user:pass@127.0.0.1:5087/", "http://127.0.0.1:5087#frag",
    "http://127.0.0.1:5087?x=1", "http://*:5087", "http://+:5087",
    "http://localhost:5087", "http://[::]:5087", "http://203.0.113.1:5087" })
{
    try
    {
        await using var unused = PropertyApplication.Build([], unsafeAddress);
        throw new InvalidOperationException("Unsafe bind accepted: " + unsafeAddress);
    }
    catch (ArgumentException) { Check(true, "non-local or credential-like bind rejected: " + unsafeAddress); }
}

// IPv4/IPv6 loopback explicit addresses are accepted.
foreach (var safeAddress in new[] { "http://127.0.0.1:5087", "http://[::1]:5087" })
{
    await using var safeApp = PropertyApplication.Build([], safeAddress);
    Check(safeApp is not null, "explicit loopback bind accepted: " + safeAddress);
}

// Competing environment/command-line URL settings cannot override loopback pinning.
Environment.SetEnvironmentVariable("ASPNETCORE_URLS", "http://0.0.0.0:9999");
try
{
    await using var envApp = PropertyApplication.Build(["--urls", "http://0.0.0.0:9998"], "http://127.0.0.1:5088");
    await envApp.StartAsync();
    var addrs = envApp.Services.GetRequiredService<IServer>().Features
        .Get<IServerAddressesFeature>()!.Addresses.ToArray();
    Check(addrs.Length == 1 && addrs[0].Contains("127.0.0.1:5088"), "competing env/cli urls do not override loopback pin");
}
finally
{
    Environment.SetEnvironmentVariable("ASPNETCORE_URLS", null);
}

await using var app = PropertyApplication.Build([], "http://127.0.0.1:0");
await app.StartAsync();
try
{
    var address = app.Services.GetRequiredService<IServer>().Features
        .Get<IServerAddressesFeature>()!.Addresses.Single();
    using var client = new HttpClient { BaseAddress = new Uri(address) };

    // Bounded repeatable contract check: derive expected JSON from the implemented
    // shared package export (TypeScript runs only as test tooling; never imported
    // into the .NET service). Fail loudly if node/tooling or the export is missing.
    // Resolve the artifact independently of the caller's working directory.
    string? repoRoot = Environment.GetEnvironmentVariable("PROPERTY_REPO_ROOT");
    if (string.IsNullOrWhiteSpace(repoRoot))
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, ".property-parity", "packages", "property-foundation", "dist", "public-status.js")))
            dir = dir.Parent;
        repoRoot = dir?.FullName;
    }
    if (string.IsNullOrWhiteSpace(repoRoot) || !File.Exists(Path.Combine(repoRoot, ".property-parity", "packages", "property-foundation", "dist", "public-status.js")))
        throw new InvalidOperationException("shared parity artifact not found; set PROPERTY_REPO_ROOT or prepare the local cross-layer parity projection with scripts/prepare_property_parity.py");
    var expected = await ParityArtifactChecks.ReadSharedParityAsync(repoRoot!);


    foreach (var platform in new[] { "web", "mobile_app" })
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/property/foundation");
        request.Headers.Add("x-client-platform", platform);
        request.Headers.Add("x-app-slug", "property");
        request.Headers.Add("x-permissions", "property:research:read");
        using var response = await client.SendAsync(request);
        Check(response.StatusCode == HttpStatusCode.OK, platform + " actual loopback HTTP succeeds");
        Check(JsonNode.DeepEquals(JsonNode.Parse(await response.Content.ReadAsStringAsync()), JsonNode.Parse(expected)),
              platform + " exact six-field legacy public JSON contract");
        using var scope = app.Services.CreateScope();
        var access = scope.ServiceProvider.GetRequiredService<IPropertyAccess>();
        Check(await access.CurrentPrincipalAsync(default) is null, platform + " request metadata grants no principal");
    }
    using var privateResponse = await client.GetAsync("/property/research");
    Check(privateResponse.StatusCode == HttpStatusCode.NotFound, "no raw research route exposed");

    // Non-GET methods must not invoke or expose the foundation endpoint.
    foreach (var method in new[] { HttpMethod.Post, HttpMethod.Put, HttpMethod.Patch, HttpMethod.Delete, HttpMethod.Head, HttpMethod.Options })
    {
        using var methodRequest = new HttpRequestMessage(method, "/property/foundation");
        using var methodResponse = await client.SendAsync(methodRequest);
        Check(methodResponse.StatusCode == HttpStatusCode.NotFound || methodResponse.StatusCode == HttpStatusCode.MethodNotAllowed,
              method.Method + " /property/foundation is not a successful GET");
        Check(methodResponse.StatusCode != HttpStatusCode.OK, method.Method + " /property/foundation does not return public metadata");
    }

    // Unknown and private-looking paths must not resolve.
    foreach (var path in new[] { "/", "/property", "/property/", "/admin", "/health", "/swagger", "/property/foundation/secret", "/property/research/data" })
    {
        using var unknownResponse = await client.GetAsync(path);
        Check(unknownResponse.StatusCode == HttpStatusCode.NotFound, path + " is not exposed");
    }

    // Spoofed app/platform/grant headers must not change the public response or grant a principal.
    foreach (var platform in new[] { "web", "mobile_app", "react-native", "ios", "android" })
    {
        using var spoofedRequest = new HttpRequestMessage(HttpMethod.Get, "/property/foundation");
        spoofedRequest.Headers.Add("x-client-platform", platform);
        spoofedRequest.Headers.Add("x-app-slug", "property");
        spoofedRequest.Headers.Add("x-permissions", "property:research:read");
        spoofedRequest.Headers.Add("x-device-id", "spoofed");
        using var spoofedResponse = await client.SendAsync(spoofedRequest);
        Check(spoofedResponse.StatusCode == HttpStatusCode.OK, "spoofed headers still allow public GET: " + platform);
        Check(JsonNode.DeepEquals(JsonNode.Parse(await spoofedResponse.Content.ReadAsStringAsync()), JsonNode.Parse(expected)),
              "spoofed headers do not alter shared public-status metadata: " + platform);
        using var scope = app.Services.CreateScope();
        var access = scope.ServiceProvider.GetRequiredService<IPropertyAccess>();
        Check(await access.CurrentPrincipalAsync(default) is null, "spoofed headers grant no principal: " + platform);
    }

    // Error responses must not leak stack traces, paths, or server details.
    using (var errorResponse = await client.GetAsync("/property/research"))
    {
        var body = await errorResponse.Content.ReadAsStringAsync();
        Check(!body.Contains("Exception", StringComparison.OrdinalIgnoreCase), "error body has no exception text");
        Check(!body.Contains("StackTrace", StringComparison.OrdinalIgnoreCase), "error body has no stack trace");
        Check(!body.Contains("services/property-api", StringComparison.OrdinalIgnoreCase), "error body has no source path");
        Check(!body.Contains("Microsoft.AspNetCore", StringComparison.OrdinalIgnoreCase), "error body has no framework detail");
    }

    // Accept variants: negotiated headers must not change the six-field public JSON contract.
    foreach (var accept in new[] { "application/json", "*/*", "text/html", "application/json, text/plain;q=0.9" })
    {
        using var acceptRequest = new HttpRequestMessage(HttpMethod.Get, "/property/foundation");
        acceptRequest.Headers.TryAddWithoutValidation("Accept", accept);
        using var acceptResponse = await client.SendAsync(acceptRequest);
        Check(acceptResponse.StatusCode == HttpStatusCode.OK, "Accept '" + accept + "' still succeeds");
        Check(acceptResponse.Content.Headers.ContentType?.MediaType == "application/json",
              "Accept '" + accept + "' content type is application/json");
        var acceptBody = await acceptResponse.Content.ReadAsStringAsync();
        Check(JsonNode.DeepEquals(JsonNode.Parse(acceptBody), JsonNode.Parse(expected)),
              "Accept '" + accept + "' preserves six-field schema");
    }

    // HEAD semantics: no success body leak for the foundation route.
    using (var headResponse = await client.SendAsync(new HttpRequestMessage(HttpMethod.Head, "/property/foundation")))
    {
        Check(headResponse.StatusCode == HttpStatusCode.NotFound || headResponse.StatusCode == HttpStatusCode.MethodNotAllowed || headResponse.StatusCode == HttpStatusCode.OK,
              "HEAD /property/foundation has safe status");
        var headBody = await headResponse.Content.ReadAsStringAsync();
        Check(string.IsNullOrEmpty(headBody) || headResponse.StatusCode != HttpStatusCode.OK,
              "HEAD response has no public JSON body");
    }

    // Encoded and hostile route segments must not resolve.
    foreach (var encodedPath in new[] { "/property/foundation%2fsecret", "/property/foundation%00", "/property//foundation" })
    {
        using var encodedResponse = await client.GetAsync(encodedPath);
        Check(encodedResponse.StatusCode == HttpStatusCode.NotFound || encodedResponse.StatusCode == HttpStatusCode.BadRequest,
              encodedPath + " does not resolve");
    }

    // Additional unsupported verbs.
    foreach (var verb in new[] { "TRACE", "PROPFIND" })
    {
        using var verbRequest = new HttpRequestMessage(new HttpMethod(verb), "/property/foundation");
        using var verbResponse = await client.SendAsync(verbRequest);
        Check(verbResponse.StatusCode != HttpStatusCode.OK, verb + " /property/foundation is not successful");
    }

    // PII/path leak check on 404 bodies for hostile paths.
    foreach (var hostilePath in new[] { "/property/foundation/secret", "/admin", "/swagger" })
    {
        using var hostileResponse = await client.GetAsync(hostilePath);
        var hostileBody = await hostileResponse.Content.ReadAsStringAsync();
        Check(!hostileBody.Contains("Exception", StringComparison.OrdinalIgnoreCase), hostilePath + " no exception text");
        Check(!hostileBody.Contains("services/property-api", StringComparison.OrdinalIgnoreCase), hostilePath + " no source path");
    }

    // Origin and credential isolation (MHP-NET-014).
    checks += await OriginBoundaryChecks.RunAsync(client, JsonNode.Parse(expected)!);

    // Bounded concurrent metadata independence (MHP-NET-023).
    checks += await ConcurrentMetadataChecks.RunAsync(client, JsonNode.Parse(expected)!);

    // Bounded malformed HTTP handling (MHP-NET-016): raw TcpClient to ephemeral loopback.
    checks += await MalformedHttpChecks.RunAsync(address);

    // Client disconnect recovery (MHP-NET-017): abort/cancel/dispose then healthy request.
    checks += await DisconnectRecoveryChecks.RunAsync(address);

    // GET /property/preview/search through the real loopback host (MHP-NET-028).
    checks += await DiscoveryPreviewSearchChecks.RunAsync(client);

    // GET /property/preview/listings/{id} through the real loopback host (MHP-NET-029).
    checks += await DiscoveryPreviewDetailChecks.RunAsync(client);

    // MHP-NET-030: web/mobile preview compatibility against the accepted NET026
    // examples over both real loopback routes. The resolver exposes the live host's
    // default IPropertyAccess so forged-header checks prove research stays denied.
    checks += await DiscoveryPreviewCompatibilityChecks.RunAsync(client, async () =>
    {
        using var scope = app.Services.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<IPropertyAccess>()
            .CurrentPrincipalAsync(default) is not null;
    });

    // MHP-NET-033: real numeric-loopback HTTP checks for the synthetic locality
    // coverage and cohort-suppressed guidance endpoints, plus host DI proof.
    checks += await LocalityGuidanceEndpointChecks.RunAsync(client, app.Services);

    // MHP-NET-034: real numeric-loopback HTTP checks for the stateless intent
    // evaluation endpoint, including bounded 400s and no persistence/PII echo.
    checks += await IntentPreviewEndpointChecks.RunAsync(client, app.Services);

    // MHP-NET-035: accepted NET031 web/mobile JSON compatibility over the real
    // locality-guidance and intent-evaluation loopback routes. The principal
    // resolver exposes the live host's default IPropertyAccess so forged-header
    // checks prove research stays denied without any test-only authorization.
    checks += await IntentAndGuidanceCompatibilityChecks.RunAsync(client, async () =>
    {
        using var scope = app.Services.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<IPropertyAccess>()
            .CurrentPrincipalAsync(default) is not null;
    });

    // MHP-NET-039: real numeric-loopback HTTP checks for POST
    // /property/preview/listings/compare, including bounded 400s, null money
    // preservation, no persistence/PII echo and unchanged neighbouring routes.
    checks += await ShortlistCompareEndpointChecks.RunAsync(client, app.Services);

    // MHP-NET-044: real numeric-loopback HTTP checks for POST
    // /property/preview/inquiries/validate, including bounded 400s for parse
    // errors, unknown/private fields and false consent, no persistence or PII
    // echo, and unchanged neighbouring routes.
    checks += await InquiryPreviewEndpointChecks.RunAsync(client, app.Services);

    // MHP-NET-049: real numeric-loopback HTTP checks for POST
    // /property/preview/seller-draft/validate, including bounded 400s for parse
    // errors, oversized bodies, unknown/private fields and false consent, with
    // no persistence or PII echo and unchanged neighbouring routes.
    checks += await SellerDraftPreviewEndpointChecks.RunAsync(client, app.Services);

    // MHP-NET-054: real numeric-loopback HTTP checks for POST
    // /property/preview/verification/evaluate and GET
    // /property/preview/verification/summary/{listingId}, including bounded
    // 400/403/404 responses for malformed, oversized, duplicate-key and
    // unknown-field requests, with no persistence or PII echo.
    checks += await VerificationTrustEndpointChecks.RunAsync(client, app.Services);

    // MHP-NET-059: real numeric-loopback HTTP checks for GET
    // /property/preview/locale/catalog and POST /property/preview/locale/format-units,
    // including bounded 400s for malformed/oversized/duplicate-key/unknown-field
    // requests, strict locale rejection, exact arithmetic, no echo or persistence.
    checks += await LocaleAndUnitsEndpointChecks.RunAsync(client, app.Services);

    // MHP-NET-064: real numeric-loopback HTTP checks for GET
    // /property/preview/registry/transactions and /property/preview/registry/
    // encumbrance, including accepted NET061 examples, strict lang/listing-id
    // rejection, bounded client-safe 400/404 responses and no persistence/PII
    // echo. No client cutover or live registry access is involved.
    checks += await RegistryTransactionEndpointChecks.RunAsync(client, app.Services);

    // MHP-NET-069: real numeric-loopback HTTP checks for GET
    // /property/preview/ror/extract and GET /property/preview/ror/mutations,
    // including accepted NET066 examples, strict listing-id/locale rejection,
    // bounded client-safe 400/404 responses, UNAVAILABLE-vs-zero non-coercion,
    // non-color mutation indicators, no persistence or PII echo and unchanged
    // neighbouring routes. No live revenue-office access or client cutover.
    checks += await RecordOfRightsEndpointChecks.RunAsync(client, app.Services);

    // MHP-NET-074: real numeric-loopback HTTP checks for GET
    // /property/preview/court/records and GET /property/preview/court/tribunals,
    // including every accepted NET071 example, strict listing-id/locale
    // rejection, bounded client-safe 400/403/404 responses, non-color stay and
    // no-clean-litigation indicators, no persistence or PII echo and unchanged
    // neighbouring routes. No live eCourts/DRT access or client cutover.
    checks += await CourtRecordEndpointChecks.RunAsync(client, app.Services);

    // MHP-NET-079: real numeric-loopback HTTP checks for GET
    // /property/preview/maharera/projects and /property/preview/maharera/promoters,
    // including every accepted NET076 example, exact application/json;
    // charset=utf-8 media type, strict registration-number/locale rejection,
    // bounded client-safe 400/403/404 responses, non-color compliance/certificate
    // indicators, no persistence or PII echo and unchanged neighbouring routes.
    // No live MahaRERA portal access or client cutover.
    checks += await MahaReraEndpointChecks.RunAsync(client, app.Services);

    // MHP-NET-084: real numeric-loopback HTTP checks for GET
    // /property/preview/tax/assessment and /property/preview/tax/dues,
    // including every accepted NET081 example, exact application/json;
    // charset=utf-8 media type, strict PTIN/authority/year/locale rejection,
    // bounded client-safe 400/403/404 responses, non-color dues-status
    // indicator, null non-coercion, verbatim statutory boundary notices and
    // unchanged neighbouring routes. No live municipal portal, payment,
    // provider, persistence or client cutover.
    checks += await MunicipalTaxEndpointChecks.RunAsync(client, app.Services);

    // MHP-NET-089: real numeric-loopback HTTP checks for GET
    // /property/preview/encumbrance/cersai and /property/preview/encumbrance/charges,
    // including every accepted NET086 request/response example, exact
    // application/json; charset=utf-8 media type, strict asset/survey/locale
    // rejection, closed 400/403/404 envelopes with no echo, fixture parity,
    // null non-coercion, verbatim statutory boundary disclosures and unchanged
    // neighbouring routes. No live CERSAI portal, identity, provider,
    // persistence, payment or client cutover.
    checks += await CersaiEndpointChecks.RunAsync(client, app.Services);

    // MHP-NET-090: focused parity of the live CERSAI wire against the accepted
    // NET086 contract, the read-only web verification-trust badge vocabulary and
    // the mobile encumbrance/CERSAI view model. Closed codes, non-color
    // indicators and the full statutory disclosure set must reconcile; malformed
    // or unauthorized inputs remain bounded 400/403/404 with no echo. No client
    // cutover or live CERSAI/provider access.
    checks += await CersaiParityChecks.RunAsync(client);

    // MHP-NET-080: accepted NET076 web/mobile contract parity over the real
    // MahaRERA loopback routes. Closed enums, field names, BCP-47 locales and
    // verbatim statutory disclosures are reconciled with the .NET domain and
    // the read-only web verification-trust badges / mobile compliance models;
    // no client cutover, live MahaRERA access or provider is involved.
    checks += await MahaReraPreviewCompatibilityChecks.RunAsync(client, app.Services, async () =>
    {
        using var scope = app.Services.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<IPropertyAccess>()
            .CurrentPrincipalAsync(default) is not null;
    });

    // MHP-NET-085: accepted NET081 web/mobile contract parity over the real
    // Municipal Tax assessment/dues loopback routes. Closed enums, field names,
    // BCP-47 locales and verbatim statutory municipal boundary disclosures are
    // reconciled with the .NET domain and the read-only web verification-trust
    // badges / mobile tax boundary models; no client cutover, live municipal
    // portal, payment or provider is involved.
    checks += await MunicipalTaxPreviewCompatibilityChecks.RunAsync(client, app.Services, async () =>
    {
        using var scope = app.Services.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<IPropertyAccess>()
            .CurrentPrincipalAsync(default) is not null;
    });

    // MHP-NET-075: accepted NET071 web/mobile compatibility over the real
    // court records and tribunals loopback routes. Litigation record metadata,
    // non-color stay/no-clean-badge indicators, forged-header denial, recursive
    // private-field absence, consumer boundary copy and unchanged neighbouring
    // routes are checked read-only; no client cutover or live eCourts/DRT access.
    checks += await CourtRecordPreviewCompatibilityChecks.RunAsync(client, async () =>
    {
        using var scope = app.Services.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<IPropertyAccess>()
            .CurrentPrincipalAsync(default) is not null;
    });

    // MHP-NET-070: accepted NET066 web/mobile compatibility over the real RoR
    // extract and mutations loopback routes. Revenue fixture metadata, non-color
    // indicators, forged-header denial, recursive private-field absence and
    // unchanged neighbouring routes are checked read-only; no client cutover.
    checks += await RecordOfRightsPreviewCompatibilityChecks.RunAsync(client, async () =>
    {
        using var scope = app.Services.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<IPropertyAccess>()
            .CurrentPrincipalAsync(default) is not null;
    });

    // MHP-NET-093: synthetic ASR Ready Reckoner provider, stamp-duty guidance
    // service and price-independence mapper over the app-owned read port, driven
    // through the accepted NET091 examples with exact golden JSON, null
    // non-coercion, operation isolation, null reader/cancellation and verbatim
    // LD-04. No HTTP endpoint, provider, persistence or client cutover in this
    // slice (NET094 routes and NET095 parity remain separate stories).
    checks += await AsrServiceChecks.RunAsync();

    // MHP-NET-094: real numeric-loopback HTTP checks for GET
    // /property/preview/valuation/asr and /property/preview/valuation/stamp-duty,
    // including every accepted NET091 example, the two contract-shape-only
    // NOT_INDEXED 404s, transport-only 400/403 cases, no-echo, closed
    // envelopes, DI scoping and unchanged neighbouring routes. No live
    // provider, persistence, payment, client cutover or device is involved.
    checks += await AsrEndpointChecks.RunAsync(client, app.Services);

    // MHP-NET-095: cross-layer parity proof for the accepted NET091 contract.
    // Compares the frozen backend unit enums and UNAVAILABLE/NOT_INDEXED null
    // invariants, every live NET094 projection, the web verification-trust LD-04
    // literals and the mobile ASR schema/fixtures; fails closed on any unit,
    // null non-coercion or LD-04 divergence. The two NOT_INDEXED shapes remain
    // contract-shape-only bounded 404s because they are not live lookup ids.
    checks += await AsrParityChecks.RunAsync(client);

    // MHP-NET-096: contract JSON consistency for the seven-source evidence
    // catalog. It reads the accepted contract, asserts closed ids/stable order,
    // the exact fourteen-route inventory against PropertyApplication.cs, synthetic
    // provenance, limitations, no-clearance/no-fixture-join rules, forbidden
    // count/price/score/PII-shaped keys and the positive/unavailable/malformed
    // examples. No endpoint, live source or client cutover is exercised.
    checks += await EvidenceSourceCatalogContractChecks.RunAsync();

    // MHP-NET-097: pure typed evidence source catalog domain types and strict
    // input validator. Exercises the default catalog, exact single/multi source
    // filters, partial-payload rejection, unknown names, duplicates, overlong
    // inputs, private/mutation/entitlement fields, bounded client-safe errors,
    // no-echo and the no-property-id rule. No HTTP endpoint, live source,
    // provider, persistence or client cutover is exercised here
    // (the catalog is planning/metadata only; a route would be a separate story).
    checks += await EvidenceSourceCatalogValidatorChecks.RunAsync();

    // MHP-NET-098: application service over the NET097 catalog, composed and
    // checked against the accepted NET096 contract JSON. Exercises the full
    // catalog, exact single/multi filters in canonical order, 404/400 mapping
    // for unknown/malformed input, missing-evidence non-assessment, forbidden
    // count/price/score/PII/property members, order/repeatability and
    // cancellation. Pure: no HTTP endpoint, live source, provider, persistence
    // or client cutover.
    checks += await EvidenceSourceCatalogServiceChecks.RunAsync();

    // MHP-NET-099: real numeric-loopback HTTP checks for GET
    // /property/preview/evidence/sources. The endpoint serves the accepted
    // NET096 contract envelope through the frozen NET097 validator and the
    // NET098 service: full catalog, exact single/multi/all filters in
    // canonical order, 404 without echo for unknown ids, bounded 400s for
    // duplicates/overlong/private/mutation/entitlement/oversized inputs,
    // non-GET rejection inside the closed status set, forged-header denial,
    // unchanged neighbouring routes, DI wiring and determinism. No live
    // provider, persistence, identity, entitlement, property association,
    // client cutover or deployment is involved.
    checks += await EvidenceSourceCatalogEndpointChecks.RunAsync(client, app.Services);

    // MHP-NET-100: cross-layer coverage/disclosure parity over the same real
    // loopback endpoint. Re-runs the inventory/filter/failure contract, then
    // reconciles the domain and HTTP catalogs with the accepted contract, the
    // implemented route map, the ignored web LD-01..07 array and the mobile
    // EvidenceSummarySchema fixtures/fallback. Records genuine vocabulary
    // differences, proves missing coverage is never zero/clearance, scans all
    // responses for PII/entitlement/count/price/score keys at any depth, pins
    // stable canonical order and keeps client code private/unmodified.
    checks += await EvidenceSourceCatalogParityChecks.RunAsync(client, app.Services);

    // MHP-NET-065: accepted NET061 web/mobile compatibility over the real
    // registry transactions and encumbrance loopback routes. Web verification
    // badge and mobile bottom-sheet summary vocabularies are read-only; the
    // resolver exposes the live host's default IPropertyAccess so forged-header
    // checks prove research stays denied without any test-only authorization.
    checks += await RegistryTransactionPreviewCompatibilityChecks.RunAsync(client, async () =>
    {
        using var scope = app.Services.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<IPropertyAccess>()
            .CurrentPrincipalAsync(default) is not null;
    });

    // MHP-NET-060: accepted NET056 web/mobile compatibility over the real
    // loopback catalog and format routes. The resolver exposes the live host's
    // default IPropertyAccess so forged-header checks prove research stays denied.
    checks += await LocaleAndUnitsPreviewCompatibilityChecks.RunAsync(client, async () =>
    {
        using var scope = app.Services.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<IPropertyAccess>()
            .CurrentPrincipalAsync(default) is not null;
    });

    // MHP-NET-055: accepted NET051 web/mobile JSON compatibility over the real
    // verification evaluate and summary loopback routes. The resolver exposes
    // the live host's default IPropertyAccess so forged-header checks prove
    // research stays denied without any test-only authorization.
    checks += await VerificationTrustPreviewCompatibilityChecks.RunAsync(client, async () =>
    {
        using var scope = app.Services.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<IPropertyAccess>()
            .CurrentPrincipalAsync(default) is not null;
    });

    // MHP-NET-045: accepted NET041 web/mobile JSON compatibility over the real
    // loopback inquiry route. The resolver exposes the live host's default
    // IPropertyAccess so forged-header checks prove research stays denied without
    // any test-only authorization or client/shared-package modification.
    checks += await InquiryPreviewCompatibilityChecks.RunAsync(client, async () =>
    {
        using var scope = app.Services.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<IPropertyAccess>()
            .CurrentPrincipalAsync(default) is not null;
    });

    // MHP-NET-050: accepted NET046 web/mobile JSON compatibility over the real
    // loopback seller-draft route. The resolver exposes the live host's default
    // IPropertyAccess so forged-header checks prove research stays denied without
    // any test-only authorization or client/shared-package modification.
    checks += await SellerDraftPreviewCompatibilityChecks.RunAsync(client, async () =>
    {
        using var scope = app.Services.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<IPropertyAccess>()
            .CurrentPrincipalAsync(default) is not null;
    });

    // MHP-NET-040: accepted NET036 web/mobile JSON compatibility over the real
    // loopback compare route. The resolver exposes the live host's default
    // IPropertyAccess so forged-header checks prove research stays denied without
    // any test-only authorization or client/shared-package modification.
    checks += await ShortlistCompareCompatibilityChecks.RunAsync(client, async () =>
    {
        using var scope = app.Services.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<IPropertyAccess>()
            .CurrentPrincipalAsync(default) is not null;
    });
    }
    finally { await app.StopAsync(); }

// Actual-host DI scope isolation: two concurrent CreateScope instances from the
// SAME PropertyApplication.Services. Registered production types only; no test-only
// authorization switches. Default adapter (DenyPropertyAccess) yields no principal.
await using var scopeHost = PropertyApplication.Build([], "http://127.0.0.1:0");
await scopeHost.StartAsync();
try
{
    var rootServices = scopeHost.Services;

    using var scope1 = rootServices.CreateScope();
    using var scope2 = rootServices.CreateScope();

    var access1First = scope1.ServiceProvider.GetRequiredService<IPropertyAccess>();
    var access1Second = scope1.ServiceProvider.GetRequiredService<IPropertyAccess>();
    var access2 = scope2.ServiceProvider.GetRequiredService<IPropertyAccess>();
    var service1First = scope1.ServiceProvider.GetRequiredService<PropertyFoundationService>();
    var service1Second = scope1.ServiceProvider.GetRequiredService<PropertyFoundationService>();
    var service2 = scope2.ServiceProvider.GetRequiredService<PropertyFoundationService>();

    Check(!ReferenceEquals(access1First, access2), "access instances differ across scopes");
    Check(!ReferenceEquals(service1First, service2), "service instances differ across scopes");
    Check(ReferenceEquals(access1First, access1Second), "access resolves consistently within one scope");
    Check(ReferenceEquals(service1First, service1Second), "service resolves consistently within one scope");

    Check(await access1First.CurrentPrincipalAsync(default) is null, "scope 1 default adapter yields no principal");
    Check(await access2.CurrentPrincipalAsync(default) is null, "scope 2 default adapter yields no principal");

    try { await service1First.ResearchAvailabilityAsync(); throw new InvalidOperationException("scope 1 unexpectedly authorized"); }
    catch (PropertyAccessDeniedException) { Check(true, "scope 1 ResearchAvailabilityAsync denies safely"); }
    try { await service2.ResearchAvailabilityAsync(); throw new InvalidOperationException("scope 2 unexpectedly authorized"); }
    catch (PropertyAccessDeniedException) { Check(true, "scope 2 ResearchAvailabilityAsync denies safely"); }

    var scopeAddress = rootServices.GetRequiredService<IServer>().Features
        .Get<IServerAddressesFeature>()!.Addresses.Single();
    using var scopeClient = new HttpClient { BaseAddress = new Uri(scopeAddress) };
    var httpTasks = new[] { "web", "mobile_app", "react-native", "ios", "android" }
        .Select(async platform =>
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, "/property/foundation");
            request.Headers.Add("x-client-platform", platform);
            request.Headers.Add("x-app-slug", "property");
            request.Headers.Add("x-permissions", "property:research:read");
            using var response = await scopeClient.SendAsync(request);
            Check(response.StatusCode == HttpStatusCode.OK, platform + " concurrent HTTP metadata succeeds");
            using var httpScope = rootServices.CreateScope();
            var httpAccess = httpScope.ServiceProvider.GetRequiredService<IPropertyAccess>();
            Check(await httpAccess.CurrentPrincipalAsync(default) is null,
                  platform + " concurrent public metadata grants no principal");
        })
        .ToArray();
    await Task.WhenAll(httpTasks);
}
finally
{
    await scopeHost.StopAsync();
}

// Repeated start-dispose cycles on ephemeral loopback ports must release listeners
// and leave no hung tasks; cancellation during start must not leak.
for (var cycle = 0; cycle < 5; cycle++)
{
    await using var cycledApp = PropertyApplication.Build([], "http://127.0.0.1:0");
    await cycledApp.StartAsync();
    var cycledAddress = cycledApp.Services.GetRequiredService<IServer>().Features
        .Get<IServerAddressesFeature>()!.Addresses.Single();
    Check(!string.IsNullOrWhiteSpace(cycledAddress), "cycle " + cycle + " host started on ephemeral port");
    using var cycledClient = new HttpClient { BaseAddress = new Uri(cycledAddress) };
    using var cycledResponse = await cycledClient.GetAsync("/property/foundation");
    Check(cycledResponse.StatusCode == HttpStatusCode.OK, "cycle " + cycle + " serves contract");
    await cycledApp.StopAsync();
    Check(true, "cycle " + cycle + " stopped cleanly");
}

// Cancellation during StartAsync must not leave a running host.
using (var cancelSource = new CancellationTokenSource())
{
    cancelSource.Cancel();
    await using var cancelledApp = PropertyApplication.Build([], "http://127.0.0.1:0");
    try
    {
        await cancelledApp.StartAsync(cancelSource.Token);
        await cancelledApp.StopAsync();
        Check(true, "cancelled start completed then stopped without leak");
    }
    catch (OperationCanceledException)
    {
        Check(true, "start honors pre-cancelled token");
    }
}

// Restart on a fresh instance rebinds and serves.
await using var firstInstance = PropertyApplication.Build([], "http://127.0.0.1:0");
await firstInstance.StartAsync();
await firstInstance.StopAsync();
await firstInstance.DisposeAsync();
await using var secondInstance = PropertyApplication.Build([], "http://127.0.0.1:0");
await secondInstance.StartAsync();
var secondAddress = secondInstance.Services.GetRequiredService<IServer>().Features
    .Get<IServerAddressesFeature>()!.Addresses.Single();
using var secondClient = new HttpClient { BaseAddress = new Uri(secondAddress) };
using var secondResponse = await secondClient.GetAsync("/property/foundation");
Check(secondResponse.StatusCode == HttpStatusCode.OK, "restart instance serves contract");
await secondInstance.StopAsync();

checks += await ConfigurationIsolationChecks.RunAsync();

// Child-tool stdout/stderr drain without pipe deadlock (MHP-NET-018).
checks += await ToolOutputChecks.RunAsync();

// Child-tool cancellation semantics (MHP-NET-019).
checks += await ToolCancellationChecks.RunAsync();

// Pre-cancelled launch must not start child (MHP-NET-021).
checks += await PreCancelledLaunchChecks.RunAsync();

// Pipe-drain deadline must remain effective while descendant holds pipes (MHP-NET-022).
checks += await PipeDrainDeadlineChecks.RunAsync();

// Late grant after cancellation must not bypass cancellation; uncancelled call stays unavailable/null (MHP-NET-024).
checks += await LateGrantCancellationChecks.RunAsync();

// Split UTF-8 sequences on both streams exact decode and stream separation (MHP-NET-025).
checks += await SplitUnicodeOutputChecks.RunAsync();

// Shared parity artifact fail-closed checks (MHP-NET-020).
checks += await ParityArtifactChecks.RunAsync();

// Typed, bounded discovery-preview query validation (MHP-NET-027): real validator
// behavior against the accepted NET-026 examples and explicit boundary cases.
checks += await DiscoveryPreviewQueryChecks.RunAsync();

// MHP-NET-032: pure typed buyer-intent/locality-guidance validators against the
// accepted NET-031 examples, negative/security cases and cohort suppression.
checks += await IntentAndGuidanceValidatorChecks.RunAsync();

// MHP-NET-037: pure typed shortlist-comparison validators and result models against
// the accepted NET-036 request examples, negative/security cases and boundary rules.
checks += await ShortlistAndCompareValidatorChecks.RunAsync();

// MHP-NET-042: pure typed inquiry-draft validators and reciprocal-introduction
// domain types against all accepted NET-041 request examples, negative/security
// cases and bounded client-safe errors. No HTTP endpoint or persistence here.
checks += await InquiryAndIntroductionValidatorChecks.RunAsync();

// MHP-NET-047: pure typed seller-draft validators and domain types against the
// accepted NET046 request/response examples, negative/security cases and bounded
// client-safe errors. No HTTP endpoint, file upload or persistence here.
checks += await SellerDraftValidatorChecks.RunAsync();

// MHP-NET-052: pure typed verification-trust domain models and validators against
// the accepted NET051 request/response examples, negative/security cases, closed
// envelope and non-coercion rules. No HTTP endpoint, entitlement grant or persistence.
checks += await VerificationTrustValidatorChecks.RunAsync();

// MHP-NET-057: pure typed locale-catalog, Devanagari numeral and Maharashtra
// land-unit domain models and validators against every accepted NET056 example,
// with strict locale, non-coercion, hostile-payload and bounded-error checks.
// No HTTP endpoint, identity, persistence or client cutover in this slice.
checks += await LocaleAndUnitsValidatorChecks.RunAsync();

// MHP-NET-062: pure typed registry transaction, encumbrance status and Index II
// deed domain models and validators against every accepted NET061 example,
// with strict listing-id/locale rejection, hostile-payload, closed-envelope
// and non-coercion checks. No HTTP endpoint, provider, persistence or
// client cutover in this slice (NET063 service, NET064 route, NET065 parity).
checks += await RegistryTransactionValidatorChecks.RunAsync();

// MHP-NET-102: pure typed synthetic market sample preview, typed request and
// errors, and a pure validator against every accepted NET101 example with
// contract parity, closed-vocabulary, partial-payload, hostile-payload, no-echo,
// bounded-error and immutability checks. No HTTP endpoint, real data, entitlement,
// title inference, property-count inference, provider or client cutover in this
// slice (NET103 classifier, NET104 aggregation, NET105 service, NET106 route later).
checks += await MarketSampleValidatorChecks.RunAsync();

// MHP-NET-103: pure eligibility classifier over the accepted typed request,
// with contract parity for the seven closed reason codes, all document kinds,
// bundle/fractional allocation states, explicit supersession, duplicate
// documentKey dedup, rate-sample exclusion precedence, envelope rejection,
// determinism, order independence, immutability and no suppression behaviour.
// No HTTP endpoint, live source, provider, persistence, entitlement, title
// inference, property-count inference, deployment or client cutover in this
// slice (NET104 aggregation, NET105 service, NET106 route later).
checks += await MarketSampleEligibilityChecks.RunAsync();

// MHP-NET-104: pure recorded-area normalization over the accepted NET101 area
// units/bases and NET056 exact locale helpers, with the full basis x unit matrix,
// exact rational conversions, half-up 6-decimal rendering that preserves basis,
// integer results that are never rounded, zero/negative/overflow rejection,
// flat-plot denominator reconciliation, determinism, immutability and exact
// round trips. No HTTP endpoint, live source, provider, persistence, entitlement,
// title inference, property-count inference, deployment or client cutover in this
// slice (NET105 service, NET106 route later).
checks += await MarketAreaNormalizationChecks.RunAsync();

// MHP-NET-105: pure explicit synthetic documentKey deduplication and
// correction resolution. Reuses the accepted MHP-NET-103 envelope and
// per-record eligibility, adds exact-key duplicate equivalence, conflicting-
// duplicate exclusion, explicit supersedes chains/cycles/ambiguous multi-
// superseder components, joint-party once semantics, deterministic ordinal
// grouping and closed vocabularies. No HTTP endpoint, live source, provider,
// persistence, entitlement, title inference, property-count inference,
// deployment or client cutover in this slice (NET106 route/parity later).
checks += await MarketSaleDeduplicationChecks.RunAsync();

// MHP-NET-106: pure comparable cohort selection over the accepted MHP-NET-102
// typed request. Reuses the reviewed MHP-NET-103 envelope/eligibility,
// MHP-NET-105 explicit-key deduplication/correction resolution and
// MHP-NET-104 exact-rational area normalization; selects only counted, rate-
// eligible keys that match the requested class, basis, geography precision and
// inclusive window exactly; assigns one explicit per-basis size band from exact
// normalized area; reports closed exclusion reason counts with no document
// identifiers/keys/private values and per-band count/rate states under the
// proposed synthetic 5/10 thresholds. No median/mean/percentile, statistical
// conclusion, title, ownership or property-count inference is produced. No
// HTTP endpoint, live source, provider, persistence, entitlement or client
// cutover in this slice.
checks += await MarketComparableSelectionChecks.RunAsync();

// MHP-NET-107: pure per-transaction registered-rate statistics over the accepted
// MHP-NET-101 normalized rates. Computes the unweighted mean, median and
// linear-interpolated P25/P75 with sample n using decimal bounded arithmetic and
// a defined 2-decimal half-up output precision; includes every input (no silent
// outlier removal) and fails closed with no metric on empty/invalid input. No
// HTTP endpoint, live source, provider, persistence, entitlement or client
// cutover in this slice.
checks += await MarketRateStatisticsChecks.RunAsync();

// MHP-NET-108: pure synthetic metric-suppression policy over the accepted
// MHP-NET-101 aggregate shape. Applies the proposed n>=10 price / n>=5 count
// fixture floors, thin/missing/partial/restricted coverage suppression, exact
// ZERO_RECORDED zero-vs-missing rules and the distinct price/count/ASR/asking
// labels and denominators; validates the five accepted contract goldens
// offline. No HTTP endpoint, live source, provider, persistence, entitlement,
// statistical computation, title inference or property-count inference.
checks += await MarketMetricSuppressionChecks.RunAsync();

// MHP-NET-067: pure typed Record of Rights (7/12), cultivable-area and Ferfar
// mutation domain models and validators against every accepted NET066 request
// example, with strict listing-id/locale rejection, hostile-payload, closed
// envelope, exact integer area conversion and bounded client-safe errors.
// No HTTP endpoint, identity, persistence or client cutover in this slice.
checks += await RecordOfRightsValidatorChecks.RunAsync();

// MHP-NET-072: pure typed Court Record domain models, case-status/stay-flag
// enums and litigation validators against every accepted NET071 request/response
// example, with strict listing-id/locale rejection, hostile-payload, closed
// envelope, catalog/non-color-indicator parity and bounded client-safe errors.
// No HTTP endpoint, identity, persistence or client cutover in this slice.
checks += await CourtRecordValidatorChecks.RunAsync();

// MHP-NET-077: pure typed MahaRERA domain models, registration-status/certificate/
// promoter/compliance enums and validators against every accepted NET076 request
// example, with strict P521 registration-number/locale rejection, hostile-payload,
// closed-envelope, catalog parity and bounded client-safe errors. No HTTP endpoint,
// provider, persistence or client cutover in this slice (NET078/079/080 later).
checks += await MahaReraValidatorChecks.RunAsync();

// MHP-NET-087: pure typed CERSAI security-interest domain models, charge-type
// and satisfaction enums, and strict asset-id/survey-number validators against
// every accepted NET086 request/response/rejection example, with exact fixture
// goldens, closed-envelope classification, verbatim statutory disclosures and
// bounded client-safe errors. No HTTP endpoint, provider, persistence or
// client cutover in this slice (NET088 service, NET089 route, NET090 parity).
checks += await CersaiValidatorChecks.RunAsync();
// MHP-NET-088: synthetic CERSAI security-interest / charge-register service
// over the app-owned read port, driven through the accepted NET086 examples
// with closed charge types, anonymized lenders, exact satisfaction states,
// non-color indicators and verbatim statutory disclosures. No HTTP route,
// provider, persistence or client cutover in this slice (NET089/090 separate).
checks += await CersaiServiceChecks.RunAsync();
// MHP-NET-082: pure typed Municipal Property Tax domain models, assessment
// status/challan/payment enums and validators against every accepted NET081
// example, with strict PTIN/authority/assessment-year/locale rejection,
// catalog parity, non-coercion, hostile-payload and bounded client-safe errors.
// No HTTP endpoint, provider, persistence or client cutover in this slice
// (the synthetic provider, routes and parity remain separate later stories).
// MHP-NET-092: pure typed ASR Ready Reckoner domain models, guidance unit
// enums and stamp-duty query validators against every accepted NET091
// request/response/rejection example, with closed-envelope classification,
// exact fixture goldens, verbatim LD-04 parity and non-coercion. No HTTP
// endpoint, provider, persistence or client cutover in this slice
// (NET093 service, NET094 route and NET095 parity remain separate stories).
checks += await AsrValidatorChecks.RunAsync();

checks += await MunicipalTaxValidatorChecks.RunAsync();

// MHP-NET-083: synthetic Municipal Property Tax provider and challan-receipt
// service over the app-owned read port, driven through the accepted NET081
// examples with PTIN, authority, assessment year, non-color dues-status
// indicator, rateable value, paid receipts, outstanding dues breakdown and a
// client-safe 404 for unknown ids. No HTTP route, provider, persistence,
// payment or client cutover in this slice.
checks += await MunicipalTaxPreviewServiceChecks.RunAsync();

// MHP-NET-073: synthetic Court Record provider and tribunal disclosure service
// over the app-owned read port, driven through the accepted NET071 examples
// with CNR case index, court complex, hearing stage, non-color interim-stay
// indicators, verbatim disclosures and a client-safe 404 for unknown ids.
// No HTTP route, provider, persistence or client cutover in this slice.
checks += await CourtRecordPreviewServiceChecks.RunAsync();

// MHP-NET-078: synthetic MahaRERA project/promoter/compliance service over
// the app-owned read port, driven through the accepted NET076 examples with
// the P521 registration number, anonymized promoter entity, proposed/extended
// completion dates, non-color compliance/certificate indicators, verbatim
// statutory disclosures and a bounded client-safe 404 for unknown ids. No HTTP
// route, provider, persistence or client cutover in this slice (NET079/080
// remain separate stories).
checks += await MahaReraPreviewServiceChecks.RunAsync();

// MHP-NET-068: synthetic Record of Rights (7-12) extract provider and
// mutation history service over the app-owned read port, driven through
// the accepted NET066 examples with survey/gat and locality, exact area
// breakdown, Aakar assessment, anonymized occupant role, non-color mutation
// indicators and a client-safe 404 for unknown ids. No HTTP route, provider,
// persistence or client cutover in this slice (NET069/070 remain separate).
checks += await RecordOfRightsPreviewServiceChecks.RunAsync();

// MHP-NET-063: synthetic registry transaction history provider and
// encumbrance evaluation service over the app-owned read port, driven through
// the accepted NET061 examples with SRO office metadata, document/registration
// details, anonymized party roles, non-color status indicators and client-safe
// 404 for unknown ids. No HTTP route, provider, persistence or client cutover
// in this slice (NET064 route, NET065 parity remain separate).
checks += await RegistryTransactionPreviewServiceChecks.RunAsync();

// MHP-NET-058: synthetic bilingual catalog provider and Maharashtra land-unit
// formatting service through the app-owned read port and real synthetic adapter.
// No HTTP route, identity, persistence or client cutover in this slice.
checks += await LocaleAndUnitsPreviewServiceChecks.RunAsync();

// MHP-NET-053: synthetic verification-trust evaluation service over the
// app-owned read port, driven through the accepted NET051 examples with
// synthetic provenance, explicit non-guarantee of title, unavailable-vs-zero
// distinction and safe unknown-listing errors. No HTTP route or persistence.
checks += await VerificationTrustPreviewServiceChecks.RunAsync();

// MHP-NET-048: synthetic seller-draft evaluation service over the app-owned
// read port, assembled against the accepted NET046 request/response examples
// with zero-document, UNAVAILABLE publication and ownership-boundary disclosure
// checks. No HTTP endpoint, file upload or persistence here.
checks += await SellerDraftPreviewServiceChecks.RunAsync();

// MHP-NET-043: synthetic inquiry preview service over the app-owned read port,
// assembled against all accepted NET041 response examples with absent-catalog
// safe-error and cancellation discriminators. No HTTP endpoint or persistence.
checks += await InquiryPreviewServiceChecks.RunAsync();

// MHP-NET-038: synthetic multi-listing read and comparison projection service
// driven through the real application service and catalogue adapter.
checks += await ShortlistCompareServiceChecks.RunAsync();

Console.WriteLine($"{checks} contract and real HTTP checks passed");

sealed class SyntheticAccess(PropertyServerPrincipal? principal) : IPropertyAccess
{
    public ValueTask<PropertyServerPrincipal?> CurrentPrincipalAsync(CancellationToken cancellationToken) =>
        ValueTask.FromResult(principal);
}

sealed class IgnoringAccess(PropertyServerPrincipal? principal) : IPropertyAccess
{
    public ValueTask<PropertyServerPrincipal?> CurrentPrincipalAsync(CancellationToken cancellationToken) =>
        ValueTask.FromResult(principal);
}

sealed class DelayedAccess(PropertyServerPrincipal? principal) : IPropertyAccess
{
    public async ValueTask<PropertyServerPrincipal?> CurrentPrincipalAsync(CancellationToken cancellationToken)
    {
        await Task.Delay(Timeout.Infinite, cancellationToken);
        return principal;
    }
}
