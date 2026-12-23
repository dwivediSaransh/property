using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using Property.Api.Application;
using Property.Api.Domain;
using Property.Api.Infrastructure;

namespace Property.Api;

public static class PropertyApplication
{
    public static WebApplication Build(string[] args, string address = "http://127.0.0.1:5087")
    {
        // This candidate is deliberately local and unmounted. External binding,
        // TLS/proxy/auth deployment and consumer cutover require their own slice.
        if (!Uri.TryCreate(address, UriKind.Absolute, out var uri)
            || uri.Scheme != "http" || !IPAddress.TryParse(uri.Host, out var ip)
            || !IPAddress.IsLoopback(ip) || uri.UserInfo.Length != 0
            || uri.AbsolutePath != "/" || uri.Query.Length != 0 || uri.Fragment.Length != 0)
        {
            throw new ArgumentException("An explicit loopback HTTP address is required", nameof(address));
        }

        // Competing command-line (--urls) and environment (ASPNETCORE_URLS /
        // Kestrel endpoints) settings must never widen the listener. In-memory
        // configuration is appended last and therefore takes precedence, pinning
        // the single explicit loopback address regardless of caller input.
        var builder = WebApplication.CreateSlimBuilder(args);
        // Remove every external configuration source (appsettings, environment,
        // command line) so Kestrel:Endpoints overrides (including
        // Kestrel__Endpoints__* env vars and appsettings Kestrel sections) cannot
        // add a listener outside the explicit requested loopback address.
        builder.Configuration.Sources.Clear();
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["urls"] = address,
            ["ASPNETCORE_URLS"] = address,
        });
        builder.WebHost.UseUrls(address);
        builder.Services.AddScoped<IPropertyAccess, DenyPropertyAccess>();
        builder.Services.AddScoped<PropertyFoundationService>();
        // Immutable synthetic reader can be shared; orchestration stays scoped.
        builder.Services.AddSingleton<IDiscoveryPreviewRead, SyntheticDiscoveryPreviewRead>();
        builder.Services.AddScoped<DiscoveryPreviewService>();
        // MHP-NET-033: app-owned synthetic locality reader (immutable) with scoped
        // orchestration. No source, identity, provider or persistence is registered.
        builder.Services.AddSingleton<ILocalityGuidanceRead, SyntheticLocalityGuidanceRead>();
        builder.Services.AddScoped<LocalityGuidanceService>();
        // MHP-NET-034: scoped, stateless intent orchestration reusing the same
        // app-owned locality port. No persistence, identity or provider is added.
        builder.Services.AddScoped<IntentPreviewService>();
        // MHP-NET-038/039: immutable synthetic shortlist catalogue is shared;
        // comparison orchestration stays scoped. No shortlist session, identity,
        // persistence or provider is registered for the stateless preview.
        builder.Services.AddSingleton<IShortlistCompareRead, SyntheticShortlistCompareRead>();
        builder.Services.AddScoped<ShortlistCompareService>();
        // MHP-NET-044: the accepted NET041 inquiry evaluation service and its
        // app-owned immutable fixture reader. The transport edge below shapes the
        // untrusted JSON; no identity, provider, persistence or queue is added.
        builder.Services.AddSingleton<IInquiryPreviewRead, SyntheticInquiryPreviewRead>();
        builder.Services.AddScoped<InquiryPreviewService>();
        // MHP-NET-049: stateless seller-draft preview reuses the accepted NET047
        // validator/service and NET048 immutable reader. Only the transport edge
        // below shapes untrusted JSON; no identity, provider, persistence, queue
        // or upload service is registered.
        builder.Services.AddSingleton<ISellerDraftPreviewRead, SyntheticSellerDraftPreviewRead>();
        builder.Services.AddScoped<SellerDraftPreviewService>();
        // MHP-NET-054: stateless verification-trust preview reuses the accepted
        // NET052 validator and NET053 service with an immutable fixture reader.
        // No identity, provider, persistence, queue or entitlement grant is added.
        builder.Services.AddSingleton<IVerificationTrustPreviewRead, SyntheticVerificationTrustPreviewRead>();
        builder.Services.AddScoped<VerificationTrustPreviewService>();
        // MHP-NET-059: stateless locale/unit preview reuses the accepted NET056
        // contract, the NET057 validator/domain and the NET058 service with an
        // immutable synthetic reader. The transport edge below shapes untrusted
        // input; no identity, provider, persistence or external call is added.
        builder.Services.AddSingleton<ILocaleAndUnitsPreviewRead, SyntheticLocaleAndUnitsPreviewRead>();
        builder.Services.AddScoped<LocaleAndUnitsPreviewService>();
        // MHP-NET-064: stateless registry transaction/encumbrance preview reuses
        // the accepted NET062 validator/service and NET063 immutable fixture
        // reader. Only the transport edge below shapes untrusted query input;
        // no identity, provider, persistence or live registry call is added.
        builder.Services.AddSingleton<IRegistryTransactionPreviewRead, SyntheticRegistryTransactionPreviewRead>();
        builder.Services.AddScoped<RegistryTransactionPreviewService>();
        // MHP-NET-069: stateless RoR (7-12) extract/mutation preview over the
        // accepted NET066 contract, NET067 validator and NET068 service. The
        // immutable synthetic reader is shared; orchestration stays scoped.
        // No identity, provider, persistence or live revenue-office call.
        builder.Services.AddSingleton<IRecordOfRightsPreviewRead, SyntheticRecordOfRightsPreviewRead>();
        builder.Services.AddScoped<RecordOfRightsPreviewService>();
        // MHP-NET-074: stateless Court Record/tribunal preview reuses the
        // accepted NET071 contract, NET072 validator/domain and NET073 service
        // with an immutable synthetic reader. Only the transport edge below
        // shapes untrusted query input; no identity, provider, persistence or
        // live eCourts/CIS/DRT call is added.
        builder.Services.AddSingleton<ICourtRecordPreviewRead, SyntheticCourtRecordPreviewRead>();
        builder.Services.AddScoped<CourtRecordPreviewService>();
        // MHP-NET-079: stateless MahaRERA project/promoter preview reuses the
        // accepted NET076 contract, NET077 validator/domain and NET078 service
        // with an immutable synthetic reader. Only the transport edge below
        // shapes untrusted query input; no identity, provider, persistence or
        // live MahaRERA portal call is added.
        builder.Services.AddSingleton<IMahaReraPreviewRead, SyntheticMahaReraPreviewRead>();
        builder.Services.AddScoped<MahaReraPreviewService>();
        // MHP-NET-084: stateless Municipal Property Tax assessment/dues preview
        // reuses the accepted NET081 contract, NET082 validator/domain and NET083
        // service with an immutable synthetic read adapter. Only the transport
        // edge below shapes untrusted query input; no identity, provider,
        // persistence, payment or live PMC/PCMC portal call is added.
        builder.Services.AddSingleton<IMunicipalTaxPreviewRead, SyntheticMunicipalTaxPreviewRead>();
        builder.Services.AddScoped<MunicipalTaxPreviewService>();
        // MHP-NET-089: stateless CERSAI security-interest / charge-register
        // preview reuses the accepted NET086 contract, the NET087 domain and
        // validator and the NET088 app-owned service with an immutable
        // synthetic read port. Only the transport edge below shapes untrusted
        // query input; no identity, provider, persistence, payment or live
        // CERSAI portal call is added.
        builder.Services.AddSingleton<ICersaiPreviewRead, SyntheticCersaiPreviewRead>();
        builder.Services.AddScoped<CersaiPreviewService>();
        // MHP-NET-094: stateless synthetic ASR valuation and stamp-duty
        // guidance routes over the same numeric loopback host. The immutable
        // reader is shared; orchestration stays scoped. Only the transport
        // edge below shapes untrusted query input; no identity, provider,
        // persistence, payment or live IGR e-ASR call is registered.
        builder.Services.AddSingleton<IAsrValuationPreviewRead, SyntheticAsrValuationPreviewRead>();
        builder.Services.AddScoped<AsrValuationPreviewService>();
        // MHP-NET-099: stateless evidence catalog service reuses the accepted
        // NET097 validator and NET098 composition. No reader, persistence,
        // identity, provider or outbound dependency is registered for the
        // read-only preview endpoint; the service has zero constructor deps.
        builder.Services.AddScoped<EvidenceSourceCatalogService>();
        var app = builder.Build();
        app.MapGet("/property/foundation", (PropertyFoundationService service) => service.PublicStatus());
        app.MapGet("/property/preview/search", async (
            HttpContext context, DiscoveryPreviewService service, CancellationToken cancellationToken) =>
        {
            var query = context.Request.Query;
            var request = new DiscoverySearchRequest(
                query["vocabulary"], query["locality"], query["propertyType"], query["propertyClass"],
                query["budgetMin"], query["budgetMax"], query["page"], query["pageSize"], query["lang"]);
            var result = await service.SearchAsync(request, cancellationToken);
            return Results.Json(result, statusCode: result.Error is null ? 200 : 400);
        });
        // GET /property/preview/listings/{id}: bounded synthetic detail via the
        // same app-owned port/service. Success is the accepted projection at the
        // wire top level; a validation miss is a client-safe {error} envelope.
        app.MapGet("/property/preview/listings/{id}", async (
            string id, HttpContext context, DiscoveryPreviewService service, CancellationToken cancellationToken) =>
        {
            var query = context.Request.Query;
            var request = new DiscoveryDetailRequest(query["vocabulary"], id, query["lang"]);
            var result = await service.GetDetailAsync(request, cancellationToken);
            return result.Error is null
                ? Results.Json(result.Detail, statusCode: 200)
                : Results.Json(new { error = result.Error }, statusCode: 400);
        });
        // MHP-NET-033: bounded synthetic locality coverage over the same numeric
        // loopback host. Unsupported lang degrades to en with explicit metadata;
        // a well-formed unknown id is 404 and a hostile id is 400, both client-safe.
        app.MapGet("/property/preview/localities", async (
            HttpContext context, LocalityGuidanceService service, CancellationToken cancellationToken) =>
        {
            var result = await service.ListAsync(
                context.Request.Query["lang"].FirstOrDefault(), cancellationToken);
            return Results.Json(result, statusCode: 200);
        });
        app.MapGet("/property/preview/localities/{id}", async (
            string id, HttpContext context, LocalityGuidanceService service, CancellationToken cancellationToken) =>
        {
            var result = await service.GetAsync(
                id, context.Request.Query["lang"].FirstOrDefault(), cancellationToken);
            return result.Error is null
                ? Results.Json(result.Response, statusCode: 200)
                : Results.Json(new { error = result.Error },
                    statusCode: result.Error.Code == IntentAndGuidanceErrorCodes.UnknownLocalityId
                        ? StatusCodes.Status404NotFound
                        : StatusCodes.Status400BadRequest);
        });
        // MHP-NET-034: stateless POST intent evaluation on the same loopback
        // host. The service bounds the body, validates with the accepted pure
        // validator and emits a typed client-safe 200 or 400 projection.
        app.MapPost("/property/preview/intent/evaluate", async (
            HttpContext context, IntentPreviewService service, CancellationToken cancellationToken) =>
        {
            var result = await service.EvaluateAsync(context.Request.Body, cancellationToken);
            return result.Error is null
                ? Results.Json(result.Response, statusCode: result.StatusCode)
                : Results.Json(result.Error, statusCode: result.StatusCode);
        });
        // MHP-NET-039: stateless POST comparison on the same numeric loopback
        // host. The transport edge bounds the body and shapes the untrusted JSON;
        // the accepted NET037 validator and NET038 projection own all domain
        // decisions. No value is persisted, logged, mutated or echoed back.
        app.MapPost("/property/preview/listings/compare", async (
            HttpContext context, ShortlistCompareService service, CancellationToken cancellationToken) =>
        {
            var (request, parseError) = await ParseCompareAsync(context.Request.Body, cancellationToken);
            if (parseError is not null)
                return Results.Json(new { error = parseError }, statusCode: StatusCodes.Status400BadRequest);
            var result = await service.CompareAsync(request, cancellationToken);
            return result.Error is null
                ? Results.Json(result.Response, statusCode: StatusCodes.Status200OK)
                : Results.Json(new { error = result.Error }, statusCode: StatusCodes.Status400BadRequest);
        });
        // MHP-NET-044: stateless POST inquiry validation on the same numeric
        // loopback host. The edge bounds and shapes untrusted JSON before the
        // accepted NET042 validator and NET043 service decide domain outcomes.
        // Domain rejections keep the full NET041 envelope (so clients can read
        // every client-safe error) but use 400; parse-level failures get a small
        // bounded error envelope. Nothing is persisted, queued, sent or logged.
        app.MapPost("/property/preview/inquiries/validate", async (
            HttpContext context, InquiryPreviewService service, CancellationToken cancellationToken) =>
        {
            var (request, transportError) = await ParseInquiryAsync(context.Request.Body, cancellationToken);
            if (transportError is not null)
                return Results.Json(new { error = transportError }, statusCode: StatusCodes.Status400BadRequest);
            var evaluation = await service.EvaluateAsync(request, cancellationToken);
            return Results.Json(evaluation, statusCode: evaluation.Validation.Valid
                ? StatusCodes.Status200OK
                : StatusCodes.Status400BadRequest);
        });
        // MHP-NET-049: stateless POST seller-draft validation on the numeric
        // loopback host. The edge caps and shapes untrusted JSON before the
        // accepted NET047 validator and NET048 service decide domain outcomes.
        // Parse-level failures get a small bounded transport envelope; domain
        // rejections keep the full NET046 REJECTED envelope with client-safe
        // errors. Nothing is persisted, queued, uploaded, logged or echoed.
        app.MapPost("/property/preview/seller-draft/validate", async (
            HttpContext context, SellerDraftPreviewService service, CancellationToken cancellationToken) =>
        {
            var (request, transportError) = await ParseSellerDraftAsync(context.Request.Body, cancellationToken);
            if (transportError is not null)
                return Results.Json(new { error = transportError }, statusCode: StatusCodes.Status400BadRequest);
            var result = await service.EvaluateAsync(request, cancellationToken);
            return Results.Json(result, statusCode: result.Error is null
                ? StatusCodes.Status200OK
                : StatusCodes.Status400BadRequest);
        });
        // MHP-NET-054: stateless POST verification evaluation on the same numeric
        // loopback host. The edge caps and shapes untrusted JSON before the
        // accepted NET052 validator and NET053 service decide domain outcomes.
        // Rejections are bounded client-safe envelopes; nothing is persisted,
        // granted, logged or echoed back.
        app.MapPost("/property/preview/verification/evaluate", async (
            HttpContext context, VerificationTrustPreviewService service, CancellationToken cancellationToken) =>
        {
            var (request, errorCode) = await ParseVerificationAsync(context.Request.Body, cancellationToken);
            if (errorCode is not null)
                return VerificationTransportFailure(errorCode);
            var result = await service.EvaluateAsync(request, cancellationToken);
            return VerificationResult(result);
        });
        // MHP-NET-054: bounded GET verification summary. Only the allowed
        // 'vocabulary' query parameter is accepted; every other query key is a
        // client-safe UNKNOWN_FIELDS_PRESENT. A catch-all segment keeps a hostile
        // encoded path id inside the bounded validator instead of an open 404.
        app.MapGet("/property/preview/verification/summary/{**listingId}", async (
            string listingId, HttpContext context, VerificationTrustPreviewService service,
            CancellationToken cancellationToken) =>
        {
            var query = context.Request.Query;
            var unknown = query.Keys
                .Where(key => !string.Equals(key, VerificationTrustLimits.FieldVocabulary, StringComparison.Ordinal))
                .ToArray();
            var request = new VerificationSummaryRequest(
                listingId,
                query[VerificationTrustLimits.FieldVocabulary].FirstOrDefault(),
                [],
                unknown);
            var result = await service.SummarizeAsync(request, cancellationToken);
            return VerificationResult(result);
        });
        // MHP-NET-059: stateless GET catalog on the same numeric loopback host.
        // Only the closed 'lang' query key is read; every other key is an
        // unknown field for the accepted NET057 validator, never echoed. Absent
        // lang defaults to en; a present unsupported/malformed value is a
        // bounded client-safe 400 with no fixture id or catalog.
        app.MapGet("/property/preview/locale/catalog", async (
            HttpContext context, LocaleAndUnitsPreviewService service, CancellationToken cancellationToken) =>
        {
            var query = context.Request.Query;
            var lang = LocaleAndUnitsLimits.FieldLang;
            // NET056: unknown query keys are ignored but never echoed (only the
            // closed 'lang' value is projected). Private/PII keys are likewise
            // never read into the response. Unsupported lang stays a strict 400.
            var request = new LocaleCatalogQueryRequest(
                query[lang].FirstOrDefault(), query.ContainsKey(lang), []);
            var result = await service.GetCatalogAsync(request, cancellationToken);
            return LocaleCatalogResultResponse(result);
        });
        // MHP-NET-059: stateless POST unit formatting. The edge caps the body,
        // rejects duplicate/malformed JSON and collects unknown keys before the
        // accepted NET057 validator and NET058 service decide every domain
        // outcome. Nothing is persisted, logged, echoed or sent externally.
        app.MapPost("/property/preview/locale/format-units", async (
            HttpContext context, LocaleAndUnitsPreviewService service, CancellationToken cancellationToken) =>
        {
            var (request, transportError) = await ParseFormatUnitsAsync(context.Request.Body, cancellationToken);
            if (transportError is not null)
                return LocaleTransportFailure(transportError);
            var result = await service.FormatAsync(request, cancellationToken);
            return LocaleFormatResultResponse(result);
        });
        // MHP-NET-064: stateless GET of the synthetic Index II deed history.
        // Only the closed listingId/lang keys are read. Private and mutation
        // keys are classified by the accepted validator; every other key is
        // ignored and never echoed. No persistence, identity or provider call.
        app.MapGet("/property/preview/registry/transactions", async (
            HttpContext context, RegistryTransactionPreviewService service, CancellationToken cancellationToken) =>
        {
            var (request, transportError) = RegistryQuery(context.Request.Query);
            if (transportError is not null)
                return RegistryTransportFailure(transportError);
            var result = await service.GetTransactionsAsync(request, cancellationToken);
            return RegistryResult(result);
        });
        // MHP-NET-064: stateless GET of the synthetic encumbrance certificate.
        // Same closed query edge and bounded client-safe outcomes; the service
        // fixes the operation discriminator so a caller cannot cross envelopes.
        app.MapGet("/property/preview/registry/encumbrance", async (
            HttpContext context, RegistryTransactionPreviewService service, CancellationToken cancellationToken) =>
        {
            var (request, transportError) = RegistryQuery(context.Request.Query);
            if (transportError is not null)
                return RegistryTransportFailure(transportError);
            var result = await service.GetEncumbranceAsync(request, cancellationToken);
            return RegistryResult(result);
        });
        // MHP-NET-069: stateless GET of the bounded synthetic 7/12 extract.
        // Only the closed listingId/lang keys are read; private, mutation and
        // unknown keys are classified by the accepted NET067 validator and
        // never echoed. No persistence, identity or revenue-office call.
        app.MapGet("/property/preview/ror/extract", async (
            HttpContext context, RecordOfRightsPreviewService service, CancellationToken cancellationToken) =>
        {
            var (request, transportError) = RorQuery(context.Request.Query);
            if (transportError is not null)
                return RorTransportFailure(transportError);
            var result = await service.GetExtractAsync(request, cancellationToken);
            return RorResult(result);
        });
        // MHP-NET-069: stateless GET of the bounded synthetic Ferfar register.
        // includeHistory is a JSON boolean literal on the wire: bare true/false
        // only; a quoted string literal is rejected, never coerced. The service
        // fixes the operation discriminator so a caller cannot cross envelopes.
        app.MapGet("/property/preview/ror/mutations", async (
            HttpContext context, RecordOfRightsPreviewService service, CancellationToken cancellationToken) =>
        {
            var (request, transportError) = RorQuery(context.Request.Query);
            if (transportError is not null)
                return RorTransportFailure(transportError);
            var result = await service.GetMutationsAsync(request, cancellationToken);
            return RorResult(result);
        });
        // MHP-NET-074: stateless GET of the bounded synthetic Court Record
        // preview. Only closed listingId/lang keys are read; a wrong-type
        // numeric listing id is rejected at the edge, and private, mutation
        // and source-rights-assertion keys are classified by the accepted
        // NET072 validator without echo. No persistence, identity or live
        // eCourts/CIS/DRT call.
        app.MapGet("/property/preview/court/records", async (
            HttpContext context, CourtRecordPreviewService service, CancellationToken cancellationToken) =>
        {
            if (context.Request.QueryString.Value is { Length: > CourtMaxQueryBytes })
                return CourtTransportFailure(CourtRecordErrorCodes.InvalidPayloadSize);
            var (request, transportError) = CourtQuery(context.Request.Query);
            if (transportError is not null)
                return CourtTransportFailure(transportError);
            var result = await service.GetRecordsAsync(request, cancellationToken);
            return CourtResult(result);
        });
        // MHP-NET-074: stateless GET of the bounded synthetic tribunal scope
        // preview. The same closed query edge is used; the service fixes the
        // operation discriminator so a caller cannot cross the two envelopes.
        app.MapGet("/property/preview/court/tribunals", async (
            HttpContext context, CourtRecordPreviewService service, CancellationToken cancellationToken) =>
        {
            if (context.Request.QueryString.Value is { Length: > CourtMaxQueryBytes })
                return CourtTransportFailure(CourtRecordErrorCodes.InvalidPayloadSize);
            var (request, transportError) = CourtQuery(context.Request.Query);
            if (transportError is not null)
                return CourtTransportFailure(transportError);
            var result = await service.GetTribunalsAsync(request, cancellationToken);
            return CourtResult(result);
        });
        // MHP-NET-079: stateless GET of the bounded synthetic MahaRERA project
        // registration preview. Only closed registrationNumber/lang keys are
        // read; a wrong-type numeric registration id is rejected at the edge,
        // and private, mutation and source-rights-assertion keys are classified
        // by the accepted NET077 validator without echo. No persistence,
        // identity, provider or live MahaRERA portal call.
        app.MapGet("/property/preview/maharera/projects", async (
            HttpContext context, MahaReraPreviewService service, CancellationToken cancellationToken) =>
        {
            if (context.Request.QueryString.Value is { Length: > MahaMaxQueryBytes })
                return MahaTransportFailure(MahaReraErrorCodes.InvalidPayloadSize);
            var (request, transportError) = MahaQuery(context.Request.Query);
            if (transportError is not null)
                return MahaTransportFailure(transportError);
            var result = await service.GetProjectsAsync(request, cancellationToken);
            return MahaResult(result);
        });
        // MHP-NET-079: stateless GET of the bounded synthetic promoter entity
        // preview. The same closed query edge is used; the service fixes the
        // operation discriminator so a caller cannot cross the two envelopes.
        // The promoter identity stays an anonymized closed code with no PII.
        app.MapGet("/property/preview/maharera/promoters", async (
            HttpContext context, MahaReraPreviewService service, CancellationToken cancellationToken) =>
        {
            if (context.Request.QueryString.Value is { Length: > MahaMaxQueryBytes })
                return MahaTransportFailure(MahaReraErrorCodes.InvalidPayloadSize);
            var (request, transportError) = MahaQuery(context.Request.Query);
            if (transportError is not null)
                return MahaTransportFailure(transportError);
            var result = await service.GetPromotersAsync(request, cancellationToken);
            return MahaResult(result);
        });
        // MHP-NET-084: stateless GET of the bounded synthetic municipal tax
        // assessment preview. Only closed ptin/authority/assessmentYear/lang
        // keys are read; private, mutation and source-rights assertion keys are
        // forwarded to the accepted NET081 validator for classification. No
        // persistence, identity, provider, payment or live portal call.
        app.MapGet("/property/preview/tax/assessment", async (
            HttpContext context, MunicipalTaxPreviewService service, CancellationToken cancellationToken) =>
        {
            if (context.Request.QueryString.Value is { Length: > MunicipalTaxMaxQueryBytes })
                return MunicipalTransportFailure(MunicipalTaxErrorCodes.InvalidPayloadSize);
            var (request, transportError) = MunicipalQuery(context.Request.Query);
            if (transportError is not null)
                return MunicipalTransportFailure(transportError);
            var result = await service.GetAssessmentAsync(request, cancellationToken);
            return MunicipalTaxResult(result);
        });
        // MHP-NET-084: stateless GET of the bounded synthetic dues/clearance
        // preview. The same closed query edge is used; the service fixes the
        // operation discriminator so a caller cannot cross the two envelopes.
        app.MapGet("/property/preview/tax/dues", async (
            HttpContext context, MunicipalTaxPreviewService service, CancellationToken cancellationToken) =>
        {
            if (context.Request.QueryString.Value is { Length: > MunicipalTaxMaxQueryBytes })
                return MunicipalTransportFailure(MunicipalTaxErrorCodes.InvalidPayloadSize);
            var (request, transportError) = MunicipalQuery(context.Request.Query);
            if (transportError is not null)
                return MunicipalTransportFailure(transportError);
            var result = await service.GetDuesAsync(request, cancellationToken);
            return MunicipalTaxResult(result);
        });
        // MHP-NET-089: stateless GET of the bounded synthetic CERSAI
        // security-interest preview. Only closed assetId/lang keys are read;
        // every other key is forwarded without its value to the accepted
        // NET088 validator, which rejects private/source-rights/mutation
        // assertions and unknown keys. No persistence, identity, provider,
        // payment or live CERSAI portal call.
        app.MapGet("/property/preview/encumbrance/cersai", async (
            HttpContext context, CersaiPreviewService service, CancellationToken cancellationToken) =>
        {
            if (context.Request.QueryString.Value is { Length: > CersaiMaxQueryBytes })
                return CersaiTransportFailure(CersaiErrorCodes.InvalidPayloadSize);
            var (request, transportError) = CersaiQuery(context.Request.Query);
            if (transportError is not null)
                return CersaiTransportFailure(transportError);
            var result = await service.GetSecurityInterestsAsync(request, cancellationToken);
            return CersaiResult(result);
        });
        // MHP-NET-089: stateless GET of the bounded synthetic charge-register
        // preview. The same closed query edge is used; surveyNumber is optional
        // on this operation and the service fixes the operation discriminator
        // so a caller cannot cross the two envelopes. The unindexed fixture
        // projects an empty charges[] with NOT_INDEXED coverage, never a
        // satisfied or clear conclusion.
        app.MapGet("/property/preview/encumbrance/charges", async (
            HttpContext context, CersaiPreviewService service, CancellationToken cancellationToken) =>
        {
            if (context.Request.QueryString.Value is { Length: > CersaiMaxQueryBytes })
                return CersaiTransportFailure(CersaiErrorCodes.InvalidPayloadSize);
            var (request, transportError) = CersaiQuery(context.Request.Query);
            if (transportError is not null)
                return CersaiTransportFailure(transportError);
            var result = await service.GetChargesAsync(request, cancellationToken);
            return CersaiResult(result);
        });
        // MHP-NET-094: stateless synthetic ASR Ready Reckoner and stamp-duty
        // guidance preview over the same numeric loopback host. The route owns
        // the operation discriminator; the transport edge caps the raw query,
        // shapes the closed listingId/lang envelope without coercion and
        // forwards unknown/private/mutation/source-rights keys to the frozen
        // NET092 validator. Every rejection is a bounded client-safe 400/403/404
        // envelope with no echo, no projection and no port call.
        app.Map("/property/preview/valuation/asr", async (
            HttpContext context, AsrValuationPreviewService service,
            CancellationToken cancellationToken) =>
            await AsrPreviewAsync(context, service,
                AsrValuationLimits.OperationGetAsrValuation, cancellationToken));
        app.Map("/property/preview/valuation/stamp-duty", async (
            HttpContext context, AsrValuationPreviewService service,
            CancellationToken cancellationToken) =>
            await AsrPreviewAsync(context, service,
                AsrValuationLimits.OperationGetStampDutyGuidance, cancellationToken));
        // MHP-NET-099: bounded synthetic evidence source catalog over the same
        // numeric loopback host. Only the reviewed GET route exists. The route
        // uses app.Map (not MapGet) and owns the method discriminator so every
        // non-GET method is rejected with the closed 400 MALFORMED_REQUEST
        // envelope instead of a 405 outside the contract's closed status set
        // (200/400/404). The transport caps the raw query, rejects repeated
        // non-filter keys, forwards only the closed sourceFilter values plus
        // every supplied key name to the frozen NET097 validator and maps the
        // NET098 service result to the NET096 wire example. No live provider,
        // persistence, identity, entitlement, property association or client
        // cutover is added; source fixtures stay namespaced and never joined.
        app.Map("/property/preview/evidence/sources", async (
            HttpContext context, EvidenceSourceCatalogService service,
            CancellationToken cancellationToken) =>
            await EvidenceCatalogPreviewAsync(context, service, cancellationToken));
        return app;
    }

    // MHP-NET-039 transport boundary. The body is capped before parsing so an
    // oversized payload is rejected without any of its content being echoed or
    // logged. Parse-level codes reuse the established Property.Api vocabulary
    // from the sibling intent preview; every domain outcome still comes from the
    // accepted NET037 validator and its NET036 error-code set.
    private const int CompareMaxPayloadBytes = 16 * 1024;

    private static readonly JsonDocumentOptions CompareParseOptions = new()
    {
        AllowTrailingCommas = false,
        CommentHandling = JsonCommentHandling.Disallow,
        MaxDepth = 16,
    };

    private static async ValueTask<(CompareRequest? Request, ShortlistCompareError? Error)> ParseCompareAsync(
        Stream body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        cancellationToken.ThrowIfCancellationRequested();

        var raw = await ReadCompareBoundedAsync(body, cancellationToken);
        if (raw is null)
            return (null, ParseError(IntentAndGuidanceErrorCodes.InvalidPayloadSize,
                "Request body exceeds the supported size."));

        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(raw, CompareParseOptions);
        }
        catch (JsonException)
        {
            return (null, ParseError(IntentAndGuidanceErrorCodes.InvalidJson,
                "Request body is not valid JSON."));
        }

        using (document)
        {
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
                return (null, ParseError(IntentAndGuidanceErrorCodes.InvalidJson,
                    "Request body is not a JSON object."));

            // Recursive key walking is deliberate: a forbidden key nested in an
            // otherwise allowed object is classified before any id is analysed.
            var unknown = new List<string?>();
            CollectCompareKeys(root, unknown);

            return (new CompareRequest(CompareListingIds(root), CompareText(root, "lang"), unknown), null);
        }
    }

    private static ShortlistCompareError ParseError(string code, string message) => new(code, message);

    private static async ValueTask<byte[]?> ReadCompareBoundedAsync(
        Stream body, CancellationToken cancellationToken)
    {
        using var buffer = new MemoryStream();
        var chunk = new byte[4096];
        int read;
        while ((read = await body.ReadAsync(chunk, cancellationToken)) > 0)
        {
            if (buffer.Length + read > CompareMaxPayloadBytes)
                return null;
            buffer.Write(chunk, 0, read);
        }
        return buffer.ToArray();
    }

    private static void CollectCompareKeys(JsonElement element, List<string?> keys)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            foreach (var property in element.EnumerateObject())
            {
                if (!ShortlistCompareVocabularies.RequestFields.Contains(
                        property.Name, StringComparer.Ordinal))
                    keys.Add(property.Name);
                CollectCompareKeys(property.Value, keys);
            }
        }
        else if (element.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in element.EnumerateArray())
                CollectCompareKeys(item, keys);
        }
    }

    private static string? CompareText(JsonElement root, string name) =>
        root.TryGetProperty(name, out var value)
            ? value.ValueKind switch
            {
                JsonValueKind.String => value.GetString(),
                JsonValueKind.Null => null,
                _ => value.GetRawText(),
            }
            : null;

    // A non-array listingIds value becomes one malformed id rather than a
    // wildcard; null and non-string members stay null/raw so the pure validator
    // rejects them without any server-side coercion or fixture fallback.
    private static IReadOnlyList<string?>? CompareListingIds(JsonElement root)
    {
        if (!root.TryGetProperty("listingIds", out var value))
            return null;
        if (value.ValueKind == JsonValueKind.Null)
            return null;
        if (value.ValueKind != JsonValueKind.Array)
            return [value.GetRawText()];
        var ids = new List<string?>(value.GetArrayLength());
        foreach (var item in value.EnumerateArray())
            ids.Add(item.ValueKind switch
            {
                JsonValueKind.String => item.GetString(),
                JsonValueKind.Null => null,
                _ => item.GetRawText(),
            });
        return ids;
    }

    // MHP-NET-044 transport boundary. The body is capped before any byte is
    // parsed so an oversized payload is rejected without being echoed or logged.
    // Parse-level codes are the two transport codes already present in the
    // accepted NET041 closed error-code set; every domain outcome still comes
    // from the accepted NET042 validator and NET043 service.
    private const int InquiryMaxPayloadBytes = 16 * 1024;

    private static readonly JsonDocumentOptions InquiryParseOptions = new()
    {
        AllowTrailingCommas = false,
        CommentHandling = JsonCommentHandling.Disallow,
        MaxDepth = 16,
    };

    private sealed record InquiryTransportError(
        [property: JsonPropertyName("code")] string Code,
        [property: JsonPropertyName("message")] string Message,
        [property: JsonPropertyName("clientSafe")] bool ClientSafe);

    private static InquiryTransportError InquiryParseError(string code) =>
        new(code, InquiryErrorCodes.ClientMessages[code], true);

    private static async ValueTask<(InquiryDraftRequest? Request, InquiryTransportError? Error)> ParseInquiryAsync(
        Stream body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        cancellationToken.ThrowIfCancellationRequested();

        var raw = await ReadInquiryBoundedAsync(body, cancellationToken);
        if (raw is null)
            return (null, InquiryParseError(InquiryErrorCodes.PayloadTooLarge));

        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(raw, InquiryParseOptions);
        }
        catch (JsonException)
        {
            return (null, InquiryParseError(InquiryErrorCodes.MalformedJson));
        }

        using (document)
        {
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
                return (null, InquiryParseError(InquiryErrorCodes.MalformedJson));

            // Recursive key walking is deliberate: a forbidden or unknown key
            // nested in an otherwise allowed object is classified before any
            // analysed value could be echoed or acted upon.
            var unknown = new List<string>();
            CollectInquiryKeys(root, unknown);

            return (new InquiryDraftRequest(
                InquiryText(root, InquiryLimits.FieldListingId),
                InquiryMessage(root, InquiryLimits.FieldMessage),
                InquiryConsent(root, InquiryLimits.FieldConsent),
                unknown), null);
        }
    }

    private static async ValueTask<byte[]?> ReadInquiryBoundedAsync(
        Stream body, CancellationToken cancellationToken)
    {
        using var buffer = new MemoryStream();
        var chunk = new byte[4096];
        int read;
        while ((read = await body.ReadAsync(chunk, cancellationToken)) > 0)
        {
            if (buffer.Length + read > InquiryMaxPayloadBytes)
                return null;
            buffer.Write(chunk, 0, read);
        }
        return buffer.ToArray();
    }

    private static void CollectInquiryKeys(JsonElement element, List<string> keys)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            foreach (var property in element.EnumerateObject())
            {
                if (!InquiryVocabularies.RequestFields.Contains(property.Name, StringComparer.Ordinal))
                    keys.Add(property.Name);
                CollectInquiryKeys(property.Value, keys);
            }
        }
        else if (element.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in element.EnumerateArray())
                CollectInquiryKeys(item, keys);
        }
    }

    // A non-string listing keeps its raw text so the closed validator reports
    // INVALID_LISTING_ID rather than coercing a number/object into a catalog id.
    private static string? InquiryText(JsonElement root, string name) =>
        root.TryGetProperty(name, out var value)
            ? value.ValueKind switch
            {
                JsonValueKind.String => value.GetString(),
                JsonValueKind.Null => null,
                _ => value.GetRawText(),
            }
            : null;

    // A non-string message is treated as absent so the validator reports
    // MESSAGE_REQUIRED; no object/array text is ever accepted as a message body.
    private static string? InquiryMessage(JsonElement root, string name) =>
        root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;

    // Consent is valid only when the wire value is exactly JSON true. False,
    // missing, null and non-boolean values all map to the same CONSENT_REQUIRED
    // outcome; no supplied value is echoed into a client message.
    private static bool? InquiryConsent(JsonElement root, string name) =>
        root.TryGetProperty(name, out var value)
            ? value.ValueKind switch
            {
                JsonValueKind.True => true,
                JsonValueKind.False => false,
                _ => null,
            }
            : null;

    // MHP-NET-049 transport boundary. NET046 reserves maxRequestBytes=8192 and
    // a closed request envelope. Transport-only codes live here, deliberately
    // outside the closed NET046 domain code set; no rejected byte is echoed or
    // logged and no transport failure reaches the domain validator.
    private const int SellerDraftMaxPayloadBytes = 8192;

    private static readonly JsonDocumentOptions SellerDraftParseOptions = new()
    {
        AllowTrailingCommas = false,
        CommentHandling = JsonCommentHandling.Disallow,
        MaxDepth = 16,
    };

    private const string SellerDraftMalformedJson = "MALFORMED_JSON";
    private const string SellerDraftPayloadTooLarge = "PAYLOAD_TOO_LARGE";

    private sealed record SellerDraftTransportError(
        [property: JsonPropertyName("code")] string Code,
        [property: JsonPropertyName("message")] string Message,
        [property: JsonPropertyName("clientSafe")] bool ClientSafe);

    private static SellerDraftTransportError SellerDraftParseError(string code) =>
        new(code,
            code == SellerDraftPayloadTooLarge
                ? "Payload exceeds the bounded preview limit."
                : "Malformed JSON request.",
            true);

    private static async ValueTask<(SellerDraftRequest? Request, SellerDraftTransportError? Error)> ParseSellerDraftAsync(
        Stream body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        cancellationToken.ThrowIfCancellationRequested();

        var raw = await ReadSellerDraftBoundedAsync(body, cancellationToken);
        if (raw is null)
            return (null, SellerDraftParseError(SellerDraftPayloadTooLarge));

        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(raw, SellerDraftParseOptions);
        }
        catch (JsonException)
        {
            return (null, SellerDraftParseError(SellerDraftMalformedJson));
        }

        using (document)
        {
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
                return (null, SellerDraftParseError(SellerDraftMalformedJson));

            // Recursive key walking is deliberate: a private, mutation or
            // unknown key nested inside an accepted field is classified by the
            // pure validator before any analysed value could be echoed.
            var unknown = new List<string>();
            CollectSellerDraftKeys(root, unknown);

            return (new SellerDraftRequest(
                SellerDraftText(root, SellerLimits.FieldPropertyType),
                SellerDraftText(root, SellerLimits.FieldLocalityId),
                SellerDraftText(root, SellerLimits.FieldVillageName),
                SellerDraftText(root, SellerLimits.FieldSellerRole),
                SellerDraftBoolean(root, SellerLimits.FieldSharePhotos),
                SellerDraftBoolean(root, SellerLimits.FieldConsent),
                SellerDraftPrice(root, SellerLimits.FieldExpectedPrice, out var pricePresent),
                pricePresent,
                unknown), null);
        }
    }

    private static async ValueTask<byte[]?> ReadSellerDraftBoundedAsync(
        Stream body, CancellationToken cancellationToken)
    {
        using var buffer = new MemoryStream();
        var chunk = new byte[4096];
        int read;
        while ((read = await body.ReadAsync(chunk, cancellationToken)) > 0)
        {
            if (buffer.Length + read > SellerDraftMaxPayloadBytes)
                return null;
            buffer.Write(chunk, 0, read);
        }
        return buffer.ToArray();
    }

    private static void CollectSellerDraftKeys(JsonElement element, List<string> keys)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            foreach (var property in element.EnumerateObject())
            {
                if (!SellerVocabularies.RequestFields.Contains(property.Name, StringComparer.Ordinal))
                    keys.Add(property.Name);
                CollectSellerDraftKeys(property.Value, keys);
            }
        }
        else if (element.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in element.EnumerateArray())
                CollectSellerDraftKeys(item, keys);
        }
    }

    // A non-string value keeps its raw text so the closed validator rejects it
    // rather than the transport coercing a number/object into a vocabulary id.
    private static string? SellerDraftText(JsonElement root, string name) =>
        root.TryGetProperty(name, out var value)
            ? value.ValueKind switch
            {
                JsonValueKind.String => value.GetString(),
                JsonValueKind.Null => null,
                _ => value.GetRawText(),
            }
            : null;

    // Consent and sharePhotos are valid only for an exact JSON boolean; false,
    // missing, null and string/number values are never coerced into consent.
    private static bool? SellerDraftBoolean(JsonElement root, string name) =>
        root.TryGetProperty(name, out var value)
            ? value.ValueKind switch
            {
                JsonValueKind.True => true,
                JsonValueKind.False => false,
                _ => null,
            }
            : null;

    // Presence is kept distinct from value: an absent key is REQUIRED, while a
    // present null/decimal/numeric-string/overflow is INVALID or TOO_LARGE. No
    // absent or malformed value is ever rendered as zero, and no coercion to a
    // fixture or price takes place here.
    private static long? SellerDraftPrice(JsonElement root, string name, out bool present)
    {
        present = root.TryGetProperty(name, out var value);
        if (!present || value.ValueKind != JsonValueKind.Number)
            return null;
        if (value.TryGetInt64(out var integer))
            return integer;
        if (value.TryGetDecimal(out var decimalValue)
            && decimalValue > SellerLimits.MaxExpectedPriceRupees)
            return SellerLimits.MaxExpectedPriceRupees + 1;
        // Exponent forms such as 1e40 exceed decimal's range; a finite double
        // still proves the value is above the INR boundary without coercion.
        if (value.TryGetDouble(out var doubleValue)
            && double.IsFinite(doubleValue)
            && doubleValue > SellerLimits.MaxExpectedPriceRupees)
            return SellerLimits.MaxExpectedPriceRupees + 1;
        return null;
    }

    // MHP-NET-054 transport boundary. NET051 reserves maxBodyBytes=16384, a
    // closed request envelope and duplicate-key rejection. Transport-only codes
    // are the two INVALID_* codes already in the closed NET051 set; every domain
    // outcome still comes from the accepted NET052 validator and NET053 service.
    private const int VerificationMaxPayloadBytes = VerificationTrustLimits.MaxBodyBytes;

    private static readonly JsonDocumentOptions VerificationParseOptions = new()
    {
        AllowTrailingCommas = false,
        CommentHandling = JsonCommentHandling.Disallow,
        MaxDepth = 16,
    };

    // Wire-shape field sets for the three nested NET051 evidence objects. The
    // top-level closed set comes from the accepted domain vocabulary; these are
    // transport shape only and add no domain rule.
    private static readonly string[] VerificationRegistryFields =
        ["state", "recordedTransactions", "scope"];
    private static readonly string[] VerificationCourtFields =
        ["state", "scope", "checkedAt"];
    private static readonly string[] VerificationRorFields =
        ["state", "extractKind", "scope", "checkedAt"];

    private static async ValueTask<(VerificationEvaluateRequest? Request, string? ErrorCode)> ParseVerificationAsync(
        Stream body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        cancellationToken.ThrowIfCancellationRequested();

        var raw = await ReadVerificationBoundedAsync(body, cancellationToken);
        if (raw is null)
            return (null, VerificationTrustErrorCodes.InvalidPayloadSize);

        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(raw, VerificationParseOptions);
        }
        catch (JsonException)
        {
            return (null, VerificationTrustErrorCodes.InvalidJson);
        }

        using (document)
        {
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
                return (null, VerificationTrustErrorCodes.InvalidJson);

            // Walk the whole tree: a forbidden or unknown key nested inside an
            // accepted object is classified before any value is analysed, and a
            // duplicate key is malformed JSON rather than a last-wins coercion.
            var unknown = new List<string>();
            if (CollectVerificationKeys(root, "root", unknown))
                return (null, VerificationTrustErrorCodes.InvalidJson);

            return (new VerificationEvaluateRequest(
                VerificationText(root, VerificationTrustLimits.FieldListingId),
                VerificationText(root, VerificationTrustLimits.FieldVocabulary),
                VerificationRegistry(root),
                VerificationCourt(root),
                VerificationRor(root),
                unknown), null);
        }
    }

    private static async ValueTask<byte[]?> ReadVerificationBoundedAsync(
        Stream body, CancellationToken cancellationToken)
    {
        using var buffer = new MemoryStream();
        var chunk = new byte[4096];
        int read;
        while ((read = await body.ReadAsync(chunk, cancellationToken)) > 0)
        {
            if (buffer.Length + read > VerificationMaxPayloadBytes)
                return null;
            buffer.Write(chunk, 0, read);
        }
        return buffer.ToArray();
    }

    // Returns true on a duplicate key; accumulates every key outside the closed
    // wire shape so the pure validator owns private/mutation/unknown precedence.
    private static bool CollectVerificationKeys(JsonElement element, string context, List<string> unknown)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            var allowed = context switch
            {
                "root" => VerificationVocabularies.RequestFields,
                "registry" => VerificationRegistryFields,
                "court" => VerificationCourtFields,
                "ror" => VerificationRorFields,
                _ => Array.Empty<string>(),
            };
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var property in element.EnumerateObject())
            {
                if (!seen.Add(property.Name)) return true;
                if (!allowed.Contains(property.Name, StringComparer.Ordinal)) unknown.Add(property.Name);
                var nested = property.Name switch
                {
                    VerificationTrustLimits.FieldRegistryCoverage => "registry",
                    VerificationTrustLimits.FieldCourtCheck => "court",
                    VerificationTrustLimits.FieldRorExtract => "ror",
                    _ => "none",
                };
                if (CollectVerificationKeys(property.Value, nested, unknown)) return true;
            }
        }
        else if (element.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in element.EnumerateArray())
                if (CollectVerificationKeys(item, "none", unknown)) return true;
        }
        return false;
    }

    private static JsonElement? VerificationObject(JsonElement root, string name) =>
        root.ValueKind == JsonValueKind.Object
        && root.TryGetProperty(name, out var value)
        && value.ValueKind == JsonValueKind.Object
            ? value
            : null;

    // Non-string values keep their raw text so the closed validator rejects
    // them rather than the transport coercing a number/object into a vocabulary
    // id. Null and absent stay distinct for count and timestamp presence.
    private static string? VerificationText(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var value)
            ? value.ValueKind switch
            {
                JsonValueKind.String => value.GetString(),
                JsonValueKind.Null => null,
                _ => value.GetRawText(),
            }
            : null;

    private static (bool Present, string? Value) VerificationTimestamp(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var value)
            ? (true, value.ValueKind switch
            {
                JsonValueKind.String => value.GetString(),
                JsonValueKind.Null => null,
                _ => value.GetRawText(),
            })
            : (false, null);

    private static VerificationRegistryCoverageRequest VerificationRegistry(JsonElement root)
    {
        var obj = VerificationObject(root, VerificationTrustLimits.FieldRegistryCoverage);
        if (obj is null) return new(null, null, false, null);
        var element = obj.Value;
        var present = element.TryGetProperty("recordedTransactions", out var count);
        // A non-integer or out-of-range numeric count becomes a negative marker
        // that the accepted validator rejects as INVALID_REGISTRY_COUNT; no
        // value is coerced into a fixture or a zero.
        long? parsedCount = present && count.ValueKind == JsonValueKind.Number
            ? count.TryGetInt64(out var integer) ? integer : -1
            : null;
        return new VerificationRegistryCoverageRequest(
            VerificationText(element, "state"), parsedCount, present,
            VerificationText(element, "scope"));
    }

    private static VerificationCourtCheckRequest VerificationCourt(JsonElement root)
    {
        var obj = VerificationObject(root, VerificationTrustLimits.FieldCourtCheck);
        if (obj is null) return new(null, null, false, null);
        var (present, value) = VerificationTimestamp(obj.Value, "checkedAt");
        return new VerificationCourtCheckRequest(
            VerificationText(obj.Value, "state"), VerificationText(obj.Value, "scope"), present, value);
    }

    private static VerificationRorExtractRequest VerificationRor(JsonElement root)
    {
        var obj = VerificationObject(root, VerificationTrustLimits.FieldRorExtract);
        if (obj is null) return new(null, null, null, false, null);
        var (present, value) = VerificationTimestamp(obj.Value, "checkedAt");
        return new VerificationRorExtractRequest(
            VerificationText(obj.Value, "state"), VerificationText(obj.Value, "extractKind"),
            VerificationText(obj.Value, "scope"), present, value);
    }

    private static IResult VerificationTransportFailure(string code) =>
        Results.Json(
            new { error = new { code, message = VerificationTrustErrorCodes.ClientMessages[code], clientSafe = true } },
            statusCode: StatusCodes.Status400BadRequest);

    // Success is the bounded NET051 projection at the wire top level; failure
    // is a client-safe error envelope with the contract's 400/403/404 mapping.
    private static IResult VerificationResult(VerificationTrustResult result)
    {
        if (result.Valid)
        {
            object payload = result.Evaluation is not null ? result.Evaluation : result.Summary!;
            return Results.Json(payload, statusCode: StatusCodes.Status200OK);
        }
        var error = result.Error!;
        return Results.Json(
            new { error = new { code = error.Code, message = error.Message, clientSafe = true } },
            statusCode: error.Code switch
            {
                VerificationTrustErrorCodes.UnknownListingId => StatusCodes.Status404NotFound,
                VerificationTrustErrorCodes.EntitlementDenied => StatusCodes.Status403Forbidden,
                _ => StatusCodes.Status400BadRequest,
            });
    }

    // MHP-NET-059 transport boundary. The accepted NET056 contract fixes a
    // 16384-byte body cap, a flat closed request envelope, duplicate-key
    // rejection and client-safe 400s. Parse-level failures use the contract's
    // MALFORMED_REQUEST/OVERSIZED_REQUEST codes; every domain outcome still
    // comes from the accepted NET057 validator and NET058 service.
    private const int LocaleMaxPayloadBytes = LocaleAndUnitsLimits.MaxBodyBytes;

    private static readonly JsonDocumentOptions LocaleParseOptions = new()
    {
        AllowTrailingCommas = false,
        CommentHandling = JsonCommentHandling.Disallow,
        MaxDepth = 16,
    };

    private static readonly string[] LocaleRequestFields =
    [
        LocaleAndUnitsLimits.FieldLocale, LocaleAndUnitsLimits.FieldValue,
        LocaleAndUnitsLimits.FieldFromUnit, LocaleAndUnitsLimits.FieldToUnit,
        LocaleAndUnitsLimits.FieldNumeralSystem,
    ];

    private static async ValueTask<(FormatUnitsRequest? Request, string? ErrorCode)> ParseFormatUnitsAsync(
        Stream body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        cancellationToken.ThrowIfCancellationRequested();

        var raw = await ReadLocaleBoundedAsync(body, cancellationToken);
        if (raw is null)
            return (null, LocaleAndUnitsErrorCodes.OversizedRequest);

        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(raw, LocaleParseOptions);
        }
        catch (JsonException)
        {
            return (null, LocaleAndUnitsErrorCodes.MalformedRequest);
        }

        using (document)
        {
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
                return (null, LocaleAndUnitsErrorCodes.MalformedRequest);

            // A duplicate key is malformed JSON, never last-wins coercion. Every
            // key outside the flat closed envelope is accumulated for the pure
            // validator, which owns private/mutation/unknown precedence.
            var unknown = new List<string>();
            if (CollectLocaleKeys(root, unknown))
                return (null, LocaleAndUnitsErrorCodes.MalformedRequest);

            // A missing key stays absent; a present null stays a present key with
            // no numeric content so the validator rejects instead of defaulting 0.
            var valuePresent = root.TryGetProperty(LocaleAndUnitsLimits.FieldValue, out var valueElement);
            decimal? numeric = null;
            string? valueText = null;
            if (valuePresent)
            {
                switch (valueElement.ValueKind)
                {
                    case JsonValueKind.Number:
                        if (valueElement.TryGetDecimal(out var parsed)) numeric = parsed;
                        else valueText = valueElement.GetRawText();
                        break;
                    case JsonValueKind.String:
                        valueText = valueElement.GetString();
                        break;
                    case JsonValueKind.Null:
                        break;
                    default:
                        valueText = valueElement.GetRawText();
                        break;
                }
            }

            return (new FormatUnitsRequest(
                LocaleText(root, LocaleAndUnitsLimits.FieldLocale),
                numeric,
                valueText,
                valuePresent,
                LocaleText(root, LocaleAndUnitsLimits.FieldFromUnit),
                LocaleText(root, LocaleAndUnitsLimits.FieldToUnit),
                LocaleText(root, LocaleAndUnitsLimits.FieldNumeralSystem),
                unknown), null);
        }
    }

    private static async ValueTask<byte[]?> ReadLocaleBoundedAsync(
        Stream body, CancellationToken cancellationToken)
    {
        using var buffer = new MemoryStream();
        var chunk = new byte[4096];
        int read;
        while ((read = await body.ReadAsync(chunk, cancellationToken)) > 0)
        {
            if (buffer.Length + read > LocaleMaxPayloadBytes)
                return null;
            buffer.Write(chunk, 0, read);
        }
        return buffer.ToArray();
    }

    private static bool CollectLocaleKeys(JsonElement element, List<string> unknown)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var property in element.EnumerateObject())
            {
                if (!seen.Add(property.Name)) return true;
                if (!LocaleRequestFields.Contains(property.Name, StringComparer.Ordinal))
                    unknown.Add(property.Name);
                if (CollectLocaleKeys(property.Value, unknown)) return true;
            }
        }
        else if (element.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in element.EnumerateArray())
                if (CollectLocaleKeys(item, unknown)) return true;
        }
        return false;
    }

    // Non-string values keep raw text so the accepted validator rejects them
    // rather than the transport coercing a number/object into a vocabulary id.
    private static string? LocaleText(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var value)
            ? value.ValueKind switch
            {
                JsonValueKind.String => value.GetString(),
                JsonValueKind.Null => null,
                _ => value.GetRawText(),
            }
            : null;

    private static IResult LocaleTransportFailure(string code) =>
        Results.Json(
            new { error = new { code, message = LocaleAndUnitsErrorCodes.ClientMessages[code], clientSafe = true } },
            statusCode: StatusCodes.Status400BadRequest);

    // Success is the exact accepted NET056 response envelope at the wire top
    // level; failures carry only the bounded {error:{code,message,clientSafe}}.
    private static IResult LocaleCatalogResultResponse(LocaleCatalogResult result)
    {
        if (!result.Valid)
            return LocaleResultFailure(result.Error!);
        return Results.Json(new
        {
            locale = result.Locale,
            resolvedLocale = result.ResolvedLocale,
            usedEnglishFallback = result.UsedEnglishFallback,
            reviewStatus = result.ReviewStatus,
            messages = result.Messages,
            pendingHumanGates = result.PendingHumanGates,
            provenance = result.Provenance,
        }, statusCode: StatusCodes.Status200OK);
    }

    private static IResult LocaleFormatResultResponse(LocaleFormatResult result)
    {
        if (!result.Valid)
            return LocaleResultFailure(result.Error!);
        object representation = result.IsExactInteger
            ? result.Result
            : new { numerator = result.Numerator, denominator = result.Denominator, decimalAt6Scale = result.Result };
        return Results.Json(new
        {
            locale = result.Locale,
            normalizedValue = result.NormalizedValue,
            fromUnit = result.FromUnit,
            toUnit = result.ToUnit,
            result = result.Result,
            resultRepresentation = representation,
            display = result.Display,
            provenance = result.Provenance,
        }, statusCode: StatusCodes.Status200OK);
    }

    private static IResult LocaleResultFailure(LocaleAndUnitsError error) =>
        Results.Json(
            new { error = new { code = error.Code, message = error.Message, clientSafe = error.ClientSafe } },
            statusCode: StatusCodes.Status400BadRequest);

    // ---- MHP-NET-064 transport edge for the two registry preview routes. ----
    // The query is shaped into the accepted NET062 request record without any
    // coercion. A duplicate closed key is a client-safe INVALID_QUERY; private
    // and mutation keys go to the validator for its closed denial codes; other
    // unknown keys are ignored, never echoed. Collection is capped just above
    // the contract limit so the validator still sees an oversized field count.
    private static (RegistryTransactionQueryRequest? Request, string? ErrorCode) RegistryQuery(
        IQueryCollection query)
    {
        var listing = query[RegistryTransactionLimits.FieldListingId];
        var lang = query[RegistryTransactionLimits.FieldLang];
        if (listing.Count > 1 || lang.Count > 1)
            return (null, RegistryTransactionErrorCodes.InvalidQuery);

        var unknown = new List<string>();
        foreach (var key in query.Keys)
        {
            if (string.Equals(key, RegistryTransactionLimits.FieldListingId, StringComparison.Ordinal)
                || string.Equals(key, RegistryTransactionLimits.FieldLang, StringComparison.Ordinal))
                continue;
            if (unknown.Count > RegistryTransactionLimits.MaxUnknownFields) break;
            unknown.Add(key);
        }
        return (new RegistryTransactionQueryRequest(
            listing.Count == 1 ? listing[0] : null,
            listing.Count > 0,
            lang.Count == 1 ? lang[0] : null,
            lang.Count > 0,
            null,
            unknown), null);
    }

    private static IResult RegistryTransportFailure(string code) =>
        Results.Json(
            new { error = new { code, message = RegistryTransactionErrorCodes.ClientMessages[code], clientSafe = true } },
            statusCode: StatusCodes.Status400BadRequest);

    // Success is the exact NET061 wire projection at the top level; a failure
    // carries only the bounded {error:{code,message,clientSafe}} envelope and
    // never the service's boundary, fixture statement or rejected input.
    private static IResult RegistryResult(RegistryTransactionServiceResult result)
    {
        if (!result.Valid)
            return Results.Json(
                new { error = new { code = result.Error!.Code, message = result.Error.Message, clientSafe = true } },
                statusCode: result.Status);
        object payload = result.Transactions is not null
            ? RegistryTransactionsWire(result.Transactions)
            : RegistryEncumbranceWire(result.Encumbrance!);
        return Results.Json(payload, statusCode: result.Status);
    }

    private static object RegistryProvenanceWire(RegistryTransactionProvenance provenance) => new
    {
        kind = provenance.Kind,
        notLive = provenance.NotLive,
        sourceRightsApproved = provenance.SourceRightsApproved,
    };

    private static object RegistrySroWire(SroJurisdiction sro) => new
    {
        sroCode = sro.SroCode,
        sroOfficeName = sro.SroOfficeName,
        district = sro.District,
        taluka = sro.Taluka,
        state = sro.State,
        book = sro.Book,
        jurisdictionNotice = sro.JurisdictionNotice,
        sourceRightsStatus = sro.SourceRightsStatus,
    };

    // The unavailable notice is wire-visible only when the fixture genuinely
    // lacked coverage; an absent notice is omitted rather than emitted as null.
    private static object RegistryDisclosuresWire(RegistryTransactionDisclosures disclosures)
    {
        if (disclosures.UnavailableNotice is null)
            return new
            {
                maharashtraIgrESearchNotice = disclosures.MaharashtraIgrESearchNotice,
                noTitleGuarantee = disclosures.NoTitleGuarantee,
                noResultIsNotNoEncumbrance = disclosures.NoResultIsNotNoEncumbrance,
                syntheticOnlyNotice = disclosures.SyntheticOnlyNotice,
            };
        return new
        {
            maharashtraIgrESearchNotice = disclosures.MaharashtraIgrESearchNotice,
            noTitleGuarantee = disclosures.NoTitleGuarantee,
            noResultIsNotNoEncumbrance = disclosures.NoResultIsNotNoEncumbrance,
            unavailableNotice = disclosures.UnavailableNotice,
            syntheticOnlyNotice = disclosures.SyntheticOnlyNotice,
        };
    }

    private static object RegistryDeedWire(IndexIiDeedEntry deed) => new
    {
        deedId = deed.DeedId,
        documentNumber = deed.DocumentNumber,
        registrationDate = deed.RegistrationDate,
        deedType = deed.DeedType,
        consideration = new
        {
            amount = deed.Consideration.Amount,
            currency = deed.Consideration.Currency,
            purpose = deed.Consideration.Purpose,
            availability = deed.Consideration.Availability,
            notice = deed.Consideration.Notice,
        },
        parties = deed.Parties.Select(party => new { role = party.Role, displayName = party.DisplayName }).ToArray(),
        propertyReference = deed.PropertyReference,
        sroCode = deed.SroCode,
        sourceLabel = deed.SourceLabel,
    };

    private static object RegistryAmountWire(ConsiderationAmountEntry amount) => new
    {
        deedId = amount.DeedId,
        amount = amount.Amount,
        currency = amount.Currency,
        purpose = amount.Purpose,
        availability = amount.Availability,
        notice = amount.Notice,
    };

    private static object RegistryTransactionsWire(RegistryTransactionsEnvelope envelope) => new
    {
        listingId = envelope.ListingId,
        locale = envelope.Locale,
        provenance = RegistryProvenanceWire(envelope.Provenance),
        coverage = new
        {
            state = envelope.Coverage.State,
            countLabel = envelope.Coverage.CountLabel,
            notice = envelope.Coverage.Notice,
            recordedTransactions = envelope.Coverage.RecordedTransactions,
            syntheticWindow = new
            {
                from = envelope.Coverage.WindowFrom,
                to = envelope.Coverage.WindowTo,
                asOf = envelope.Coverage.AsOf,
            },
        },
        sroJurisdiction = RegistrySroWire(envelope.SroJurisdiction),
        transactions = envelope.Transactions.Select(RegistryDeedWire).ToArray(),
        disclosures = RegistryDisclosuresWire(envelope.Disclosures),
        pendingHumanGates = envelope.PendingHumanGates,
    };

    private static object RegistryEncumbranceWire(EncumbranceEnvelope envelope) => new
    {
        listingId = envelope.ListingId,
        locale = envelope.Locale,
        provenance = RegistryProvenanceWire(envelope.Provenance),
        encumbrance = new
        {
            status = envelope.Encumbrance.Status,
            indicator = new
            {
                symbol = envelope.Encumbrance.Indicator.Symbol,
                shape = envelope.Encumbrance.Indicator.Shape,
                textLabel = envelope.Encumbrance.Indicator.TextLabel,
                ariaLabel = envelope.Encumbrance.Indicator.AriaLabel,
                colorAlone = envelope.Encumbrance.Indicator.ColorAlone,
            },
            explanation = envelope.Encumbrance.Explanation,
        },
        ecCertificate = new
        {
            certificateNumber = envelope.EcCertificate.CertificateNumber,
            periodFrom = envelope.EcCertificate.PeriodFrom,
            periodTo = envelope.EcCertificate.PeriodTo,
            sroJurisdiction = RegistrySroWire(envelope.EcCertificate.SroJurisdiction),
            coverage = envelope.EcCertificate.Coverage,
        },
        considerationAmounts = envelope.ConsiderationAmounts.Select(RegistryAmountWire).ToArray(),
        reviewStatus = envelope.ReviewStatus,
        disclosures = RegistryDisclosuresWire(envelope.Disclosures),
        pendingHumanGates = envelope.PendingHumanGates,
    };

    // ---- MHP-NET-069 transport edge for the two RoR preview routes. ----
    // The query is shaped into the accepted NET067 request record without any
    // coercion. A duplicate closed key is a client-safe INVALID_QUERY; private,
    // mutation and unknown keys go to the validator for its closed denial
    // codes. Presence stays separate from value so an absent key is never a
    // false default and no rejected key/value is ever echoed.
    private static (RecordOfRightsQueryRequest? Request, string? ErrorCode) RorQuery(
        IQueryCollection query)
    {
        var listing = query[RecordOfRightsLimits.FieldListingId];
        var lang = query[RecordOfRightsLimits.FieldLang];
        var history = query[RecordOfRightsLimits.FieldIncludeHistory];
        if (listing.Count > 1 || lang.Count > 1 || history.Count > 1)
            return (null, RecordOfRightsErrorCodes.InvalidQuery);

        var unknown = new List<string>();
        foreach (var key in query.Keys)
        {
            if (string.Equals(key, RecordOfRightsLimits.FieldListingId, StringComparison.Ordinal)
                || string.Equals(key, RecordOfRightsLimits.FieldLang, StringComparison.Ordinal)
                || string.Equals(key, RecordOfRightsLimits.FieldIncludeHistory, StringComparison.Ordinal))
                continue;
            if (unknown.Count > RecordOfRightsLimits.MaxUnknownFields) break;
            unknown.Add(key);
        }

        // A JSON boolean literal is the bare token true/false; a JSON string
        // literal arrives quoted. Detect the quoting here so the accepted
        // validator rejects the string form instead of coercing it to a bool.
        var historyRaw = history.Count == 1 ? history[0] : null;
        var stringLiteral = historyRaw is not null
            && historyRaw.Length >= 2
            && historyRaw[0] == '\"'
            && historyRaw[^1] == '\"';
        if (stringLiteral)
            historyRaw = historyRaw![1..^1];

        return (new RecordOfRightsQueryRequest(
            listing.Count == 1 ? listing[0] : null,
            listing.Count > 0,
            lang.Count == 1 ? lang[0] : null,
            lang.Count > 0,
            historyRaw,
            history.Count > 0,
            stringLiteral,
            null,
            unknown), null);
    }

    private static IResult RorTransportFailure(string code) =>
        Results.Json(
            new { error = new { code, message = RecordOfRightsErrorCodes.ClientMessages[code], clientSafe = true } },
            statusCode: StatusCodes.Status400BadRequest);

    // Success is the accepted NET066 wire envelope at the top level; a failure
    // carries only the bounded {error:{code,message,clientSafe}} and never the
    // service boundary, internal fixture statement or rejected input.
    private static IResult RorResult(RorServiceResult result)
    {
        if (!result.Valid)
            return Results.Json(
                new { error = new { code = result.Error!.Code, message = result.Error.Message, clientSafe = true } },
                statusCode: result.Status);
        object payload = result.Extract is not null
            ? RorExtractWire(result.Extract)
            : RorMutationsWire(result.Mutations!);
        return Results.Json(payload, statusCode: StatusCodes.Status200OK);
    }

    private static object RorProvenanceWire(RecordOfRightsProvenance provenance) => new
    {
        kind = provenance.Kind,
        notLive = provenance.NotLive,
        sourceRightsStatus = RecordOfRightsLimits.SourceRightsNotApproved,
        statement = provenance.Statement,
    };

    // The unavailable notice is wire-visible only when the fixture genuinely
    // lacked coverage; an absent notice is omitted rather than emitted as null.
    private static object RorDisclosuresWire(RorDisclosures disclosures)
    {
        var common = new
        {
            maharashtraLandRevenueCodeNotice = disclosures.MaharashtraLandRevenueCodeNotice,
            fiscalLiabilityNotice = disclosures.FiscalLiabilityNotice,
            noCleanTitleGuarantee = disclosures.NoCleanTitleGuarantee,
            surveyBoundaryNotice = disclosures.SurveyBoundaryNotice,
            anonymizationNotice = disclosures.AnonymizationNotice,
            syntheticOnlyNotice = disclosures.SyntheticOnlyNotice,
            provenanceOnlyNotice = disclosures.ProvenanceOnlyNotice,
        };
        return disclosures.UnavailableNotice is null
            ? (object)common
            : new
            {
                common.maharashtraLandRevenueCodeNotice,
                common.fiscalLiabilityNotice,
                common.noCleanTitleGuarantee,
                common.surveyBoundaryNotice,
                common.anonymizationNotice,
                unavailableNotice = disclosures.UnavailableNotice,
                common.syntheticOnlyNotice,
                common.provenanceOnlyNotice,
            };
    }

    private static object RorIndicatorWire(MutationIndicator indicator) => new
    {
        symbol = indicator.Symbol,
        shape = indicator.Shape,
        textLabel = indicator.TextLabel,
        ariaLabel = indicator.AriaLabel,
        colorAlone = indicator.ColorAlone,
    };

    // objectionNotice is emitted only for a pending/pencil entry; a certified
    // entry never carries an objection marker it did not earn.
    private static object RorMutationWire(RorMutationEntry entry) =>
        entry.ObjectionNotice is null
            ? (object)new
            {
                entry.EntryNumber,
                entry.Status,
                entry.Summary,
                nonColorIndicator = RorIndicatorWire(entry.NonColorIndicator),
            }
            : new
            {
                entry.EntryNumber,
                entry.Status,
                entry.Summary,
                objectionNotice = entry.ObjectionNotice,
                nonColorIndicator = RorIndicatorWire(entry.NonColorIndicator),
            };

    private static object RorExtractWire(RorExtractEnvelope envelope)
    {
        var extract = envelope.Extract;
        return new
        {
            listingId = envelope.ListingId,
            locale = envelope.Locale,
            provenance = RorProvenanceWire(envelope.Provenance),
            extract = new
            {
                state = extract.State,
                extractKind = extract.ExtractKind,
                extractDate = extract.ExtractDate,
                extractDateStatus = extract.ExtractDateStatus,
                extractDateNotice = extract.ExtractDateNotice,
                surveyGatNumber = extract.SurveyGatNumber,
                hissaNumber = extract.HissaNumber,
                village = extract.Village,
                taluka = extract.Taluka,
                district = extract.District,
                cultivableArea = new
                {
                    guntha = extract.CultivableArea.Guntha,
                    sqFt = extract.CultivableArea.SqFt,
                    acreNumerator = extract.CultivableArea.AcreNumerator,
                    acreDenominator = extract.CultivableArea.AcreDenominator,
                    unitSource = extract.CultivableArea.UnitSource,
                },
                potKharaba = extract.PotKharaba,
                occupantRole = extract.OccupantRole,
                occupantRoleLabel = extract.OccupantRoleLabel,
                aakarAssessment = extract.AakarAssessment is null
                    ? null
                    : new
                    {
                        amountInr = extract.AakarAssessment.AmountInr,
                        period = extract.AakarAssessment.Period,
                        description = extract.AakarAssessment.Description,
                    },
            },
            mutations = envelope.Mutations.Select(RorMutationWire).ToArray(),
            disclosures = RorDisclosuresWire(envelope.Disclosures),
            pendingHumanGates = envelope.PendingHumanGates,
        };
    }

    // mutationEntries stays null for UNAVAILABLE coverage so an unavailable
    // register is never an empty-but-verified list on the wire.
    private static object RorMutationsWire(RorMutationsEnvelope envelope) => new
    {
        listingId = envelope.ListingId,
        locale = envelope.Locale,
        provenance = RorProvenanceWire(envelope.Provenance),
        coverage = new
        {
            state = envelope.Coverage.State,
            countLabel = envelope.Coverage.CountLabel,
            notice = envelope.Coverage.Notice,
        },
        mutationEntries = envelope.MutationEntries?.Select(RorMutationWire).ToArray(),
        disclosures = RorDisclosuresWire(envelope.Disclosures),
        pendingHumanGates = envelope.PendingHumanGates,
    };

    // ---- MHP-NET-074 transport edge for the two Court Record preview routes. ----
    // The raw encoded query is capped before shaping so an oversized request
    // never reaches a fixture lookup and no rejected content is echoed or logged.
    private const int CourtMaxQueryBytes = 4 * 1024;

    private static (CourtRecordQueryRequest? Request, string? ErrorCode) CourtQuery(
        IQueryCollection query)
    {
        var listing = query[CourtRecordLimits.FieldListingId];
        var lang = query[CourtRecordLimits.FieldLang];
        if (listing.Count > 1 || lang.Count > 1)
            return (null, CourtRecordErrorCodes.InvalidQuery);

        var listingRaw = listing.Count == 1 ? listing[0] : null;
        // A JSON number in the accepted NET071 wrong-type example arrives on a
        // GET query as an all-digit token. It can never be a closed fixture id;
        // classify that shape as the contract's non-string INVALID_LISTING_ID
        // before the pure validator sees it (400, no echo, no projection).
        if (listingRaw is not null && listingRaw.Length > 0
            && listingRaw.All(character => character is >= '0' and <= '9'))
            return (null, CourtRecordErrorCodes.InvalidListingId);

        var unknown = new List<string>();
        foreach (var key in query.Keys)
        {
            if (string.Equals(key, CourtRecordLimits.FieldListingId, StringComparison.Ordinal)
                || string.Equals(key, CourtRecordLimits.FieldLang, StringComparison.Ordinal))
                continue;
            if (unknown.Count > CourtRecordLimits.MaxUnknownFields) break;
            unknown.Add(key);
        }
        return (new CourtRecordQueryRequest(
            listingRaw,
            listing.Count > 0,
            lang.Count == 1 ? lang[0] : null,
            lang.Count > 0,
            null,
            unknown), null);
    }

    private static IResult CourtTransportFailure(string code) =>
        Results.Json(
            new { error = new { code, message = CourtRecordErrorCodes.ClientMessages[code], clientSafe = true } },
            statusCode: StatusCodes.Status400BadRequest);

    // Success emits only the bounded NET071 wire projection at the top level;
    // a failure carries only {error:{code,message,clientSafe}} with the status
    // fixed by the accepted NET072 service (400/403/404) -- never the internal
    // fixture statement, a rejected value or any private key.
    private static IResult CourtResult(CourtRecordPreviewResult result)
    {
        if (!result.Valid)
            return Results.Json(
                new { error = new { code = result.Error!.Code, message = result.Error.Message, clientSafe = true } },
                statusCode: result.Status);
        object payload = result.Records is not null
            ? CourtRecordsWire(result.Records)
            : CourtTribunalsWire(result.Tribunals!);
        return Results.Json(payload, statusCode: StatusCodes.Status200OK);
    }

    // The internal boolean discriminator and provenance statement stay off the
    // wire: the contract exposes sourceRightsStatus NOT_APPROVED only.
    private static object CourtProvenanceWire(CourtRecordProvenance provenance) => new
    {
        kind = provenance.Kind,
        notLive = provenance.NotLive,
        sourceRightsStatus = CourtRecordLimits.SourceRightsNotApproved,
    };

    // Non-color accessibility indicator: symbol/shape/text/aria with
    // colorAlone=false; never a color-only or clean-litigation marker.
    private static object CourtIndicatorWire(CourtIndicator indicator) => new
    {
        symbol = indicator.Symbol,
        shape = indicator.Shape,
        textLabel = indicator.TextLabel,
        ariaLabel = indicator.AriaLabel,
        colorAlone = indicator.ColorAlone,
    };

    private static object CourtDisclosuresWire(CourtDisclosures disclosures)
    {
        var wire = new Dictionary<string, string>
        {
            ["zeroMatchesNotice"] = disclosures.ZeroMatchesNotice,
            ["courtNonClearanceNotice"] = disclosures.CourtNonClearanceNotice,
            ["noCleanLitigationBadgeNotice"] = disclosures.NoCleanLitigationBadgeNotice,
            ["nonExhaustiveScopeNotice"] = disclosures.NonExhaustiveScopeNotice,
            ["legalAdviceNotice"] = disclosures.LegalAdviceNotice,
            ["privacyNotice"] = disclosures.PrivacyNotice,
            ["entitlementNotice"] = disclosures.EntitlementNotice,
            ["syntheticOnlyNotice"] = disclosures.SyntheticOnlyNotice,
            ["provenanceOnlyNotice"] = disclosures.ProvenanceOnlyNotice,
        };
        if (disclosures.UnavailableNotice is not null)
            wire["unavailableNotice"] = disclosures.UnavailableNotice;
        if (disclosures.MarathiDraftNotice is not null)
            wire["marathiDraftNotice"] = disclosures.MarathiDraftNotice;
        return wire;
    }

    // Localized labels are emitted only for the mr locale; every stay entry
    // carries its non-color indicator regardless of locale.
    private static object CourtRecordWireEntryWire(CourtRecordWireEntry entry)
    {
        var wire = new Dictionary<string, object>
        {
            ["cnr"] = entry.Cnr,
            ["filingYear"] = entry.FilingYear,
            ["courtComplex"] = entry.CourtComplex,
            ["caseClassification"] = entry.CaseClassification,
        };
        if (entry.CaseClassificationLabel is not null)
            wire["caseClassificationLabel"] = entry.CaseClassificationLabel;
        wire["partyRole"] = entry.PartyRole;
        if (entry.PartyRoleLabel is not null)
            wire["partyRoleLabel"] = entry.PartyRoleLabel;
        wire["interimStay"] = entry.InterimStay;
        if (entry.InterimStayLabel is not null)
            wire["interimStayLabel"] = entry.InterimStayLabel;
        wire["hearingStage"] = entry.HearingStage;
        wire["sourceRightsStatus"] = entry.SourceRightsStatus;
        wire["interimStayIndicator"] = CourtIndicatorWire(entry.InterimStayIndicator);
        return wire;
    }

    private static object CourtRecordsWire(CourtRecordsEnvelope envelope) => new
    {
        listingId = envelope.ListingId,
        locale = envelope.Locale,
        provenance = CourtProvenanceWire(envelope.Provenance),
        coverage = new
        {
            state = envelope.Coverage.State,
            countLabel = envelope.Coverage.CountLabel,
            notice = envelope.Coverage.Notice,
        },
        records = envelope.Records.Select(CourtRecordWireEntryWire).ToArray(),
        disclosures = CourtDisclosuresWire(envelope.Disclosures),
        pendingHumanGates = envelope.PendingHumanGates,
    };

    private static object CourtTribunalsWire(CourtTribunalsEnvelope envelope) => new
    {
        listingId = envelope.ListingId,
        locale = envelope.Locale,
        provenance = CourtProvenanceWire(envelope.Provenance),
        tribunalScope = new
        {
            indexedTribunals = envelope.TribunalScope.IndexedTribunals,
            unindexedTribunals = envelope.TribunalScope.UnindexedTribunals,
        },
        jurisdictionScope = new
        {
            coveredJurisdictions = envelope.JurisdictionScope.CoveredJurisdictions,
            excludedJurisdictions = envelope.JurisdictionScope.ExcludedJurisdictions,
        },
        dateScope = new
        {
            coveredDateWindow = envelope.DateScope.CoveredDateWindow,
            excludedDateBoundaries = envelope.DateScope.ExcludedDateBoundaries,
        },
        noCleanLitigationBadge = CourtIndicatorWire(envelope.NoCleanLitigationBadge),
        disclosures = CourtDisclosuresWire(envelope.Disclosures),
        pendingHumanGates = envelope.PendingHumanGates,
    };

    // ---- MHP-NET-079 transport edge for the two MahaRERA preview routes. ----
    // The raw encoded query is capped before shaping so an oversized request
    // never reaches a fixture lookup and no rejected content is echoed or logged.
    private const int MahaMaxQueryBytes = 4 * 1024;

    private static (MahaReraQueryRequest? Request, string? ErrorCode) MahaQuery(
        IQueryCollection query)
    {
        var registration = query[MahaReraLimits.FieldRegistrationNumber];
        var lang = query[MahaReraLimits.FieldLang];
        if (registration.Count > 1 || lang.Count > 1)
            return (null, MahaReraErrorCodes.InvalidQuery);

        var registrationRaw = registration.Count == 1 ? registration[0] : null;
        // A JSON number in the accepted NET076 wrong-type example arrives on a
        // GET query as an all-digit token. It can never be a closed P521 fixture
        // id; classify it as the contract's non-string INVALID_REGISTRATION_NUMBER
        // before the pure validator sees it (400, no echo, no projection).
        if (registrationRaw is not null && registrationRaw.Length > 0
            && registrationRaw.All(character => character is >= '0' and <= '9'))
            return (null, MahaReraErrorCodes.InvalidRegistrationNumber);

        var unknown = new List<string>();
        foreach (var key in query.Keys)
        {
            if (string.Equals(key, MahaReraLimits.FieldRegistrationNumber, StringComparison.Ordinal)
                || string.Equals(key, MahaReraLimits.FieldLang, StringComparison.Ordinal))
                continue;
            if (unknown.Count > MahaReraLimits.MaxUnknownFields) break;
            unknown.Add(key);
        }
        return (new MahaReraQueryRequest(
            registrationRaw,
            registration.Count > 0,
            lang.Count == 1 ? lang[0] : null,
            lang.Count > 0,
            null,
            unknown), null);
    }

    private static IResult MahaTransportFailure(string code) =>
        Results.Json(
            new { error = new { code, message = MahaReraErrorCodes.ClientMessages[code], clientSafe = true } },
            statusCode: StatusCodes.Status400BadRequest);

    // Success emits only the bounded NET076 wire projection at the top level;
    // a failure carries only {error:{code,message,clientSafe}} with the status
    // fixed by the accepted NET078 service (400/403/404) -- never the internal
    // fixture statement, a rejected value or any private key.
    private static IResult MahaResult(MahaReraPreviewResult result)
    {
        if (!result.Valid)
            return Results.Json(
                new { error = new { code = result.Error!.Code, message = result.Error.Message, clientSafe = true } },
                statusCode: result.Status);
        object payload = result.Projects is not null
            ? MahaProjectsWire(result.Projects)
            : MahaPromotersWire(result.Promoters!);
        return Results.Json(payload, statusCode: StatusCodes.Status200OK);
    }

    // The internal provenance statement stays off the wire: only the contract's
    // kind/notLive/sourceRightsStatus are projected, matching the accepted
    // court/registry envelope idiom.
    private static object MahaProvenanceWire(MahaReraProvenance provenance) => new
    {
        kind = provenance.Kind,
        notLive = provenance.NotLive,
        sourceRightsStatus = provenance.SourceRightsStatus,
    };

    private static object MahaIndicatorWire(MahaIndicator indicator) => new
    {
        symbol = indicator.Symbol,
        shape = indicator.Shape,
        textLabel = indicator.TextLabel,
        ariaLabel = indicator.AriaLabel,
        colorAlone = indicator.ColorAlone,
    };

    private static object MahaDisclosuresWire(MahaReraDisclosures disclosures) => new
    {
        reraNonCertificationNotice = disclosures.ReraNonCertificationNotice,
        noCleanTitleNotice = disclosures.NoCleanTitleNotice,
        mandatoryDisclosureNotice = disclosures.MandatoryDisclosureNotice,
        unindexedComplaintsNotice = disclosures.UnindexedComplaintsNotice,
        developerDeclarationNotice = disclosures.DeveloperDeclarationNotice,
        missingDocumentCaveat = disclosures.MissingDocumentCaveat,
        zeroMatchesNotice = disclosures.ZeroMatchesNotice,
        unavailableNotice = disclosures.UnavailableNotice,
        nonExhaustiveScopeNotice = disclosures.NonExhaustiveScopeNotice,
        legalAdviceNotice = disclosures.LegalAdviceNotice,
        privacyNotice = disclosures.PrivacyNotice,
        entitlementNotice = disclosures.EntitlementNotice,
        syntheticOnlyNotice = disclosures.SyntheticOnlyNotice,
        provenanceOnlyNotice = disclosures.ProvenanceOnlyNotice,
        marathiDraftNotice = disclosures.MarathiDraftNotice,
    };

    private static object MahaProjectWire(MahaReraProjectWireEntry entry)
    {
        // Optional contract fields are emitted only when the domain actually
        // carries them: a null count/date is never coerced to zero/epoch and a
        // non-provisional extension never gains a provisional marker.
        var wire = new Dictionary<string, object?>
        {
            ["registrationNumber"] = entry.RegistrationNumber,
            ["registrationStatus"] = entry.RegistrationStatus,
            ["district"] = entry.District,
            ["locality"] = entry.Locality,
            ["sanctionedBuildingCount"] = entry.SanctionedBuildingCount,
            ["proposedCompletionDate"] = entry.ProposedCompletionDate,
            ["extendedCompletionDate"] = entry.ExtendedCompletionDate,
            ["certificateStatus"] = entry.CertificateStatus,
            ["sourceRightsStatus"] = entry.SourceRightsStatus,
            ["extensionApplicationFiled"] = entry.ExtensionApplicationFiled,
            ["complianceIndicator"] = entry.ComplianceIndicator,
            // Non-color accessibility metadata; never a color-only badge.
            ["complianceIndicatorDetail"] = MahaIndicatorWire(entry.ComplianceIndicatorIndicator),
            ["certificateStatusIndicator"] = MahaIndicatorWire(entry.CertificateStatusIndicator),
        };
        if (entry.ExtendedDateProvisional is not null)
            wire["extendedDateProvisional"] = entry.ExtendedDateProvisional;
        if (entry.RegistrationStatusLabel is not null)
            wire["registrationStatusLabel"] = entry.RegistrationStatusLabel;
        if (entry.CertificateStatusLabel is not null)
            wire["certificateStatusLabel"] = entry.CertificateStatusLabel;
        return wire;
    }

    private static object MahaProjectsWire(MahaReraProjectsEnvelope envelope) => new
    {
        registrationNumber = envelope.RegistrationNumber,
        locale = envelope.Locale,
        provenance = MahaProvenanceWire(envelope.Provenance),
        coverage = new
        {
            state = envelope.Coverage.State,
            countLabel = envelope.Coverage.CountLabel,
            notice = envelope.Coverage.Notice,
        },
        projects = envelope.Projects.Select(MahaProjectWire).ToArray(),
        disclosures = MahaDisclosuresWire(envelope.Disclosures),
        pendingHumanGates = envelope.PendingHumanGates,
    };

    private static object MahaPromoterWire(MahaReraPromoterWireEntry entry) => new
    {
        registrationNumber = entry.RegistrationNumber,
        promoterEntity = entry.PromoterEntity,
        declarationSummary = entry.DeclarationSummary,
        legalLimitation = entry.LegalLimitation,
        registrationStatus = entry.RegistrationStatus,
        sourceRightsStatus = entry.SourceRightsStatus,
    };

    private static object MahaPromotersWire(MahaReraPromotersEnvelope envelope) => new
    {
        registrationNumber = envelope.RegistrationNumber,
        locale = envelope.Locale,
        provenance = MahaProvenanceWire(envelope.Provenance),
        coverage = new
        {
            state = envelope.Coverage.State,
            countLabel = envelope.Coverage.CountLabel,
            notice = envelope.Coverage.Notice,
        },
        promoters = envelope.Promoters.Select(MahaPromoterWire).ToArray(),
        disclosures = MahaDisclosuresWire(envelope.Disclosures),
        pendingHumanGates = envelope.PendingHumanGates,
    };

    // ---- MHP-NET-084 transport edge for the two municipal tax routes. ----
    // The raw encoded query is capped before shaping so an oversized request
    // never reaches a fixture lookup and no rejected content is echoed or logged.
    private const int MunicipalTaxMaxQueryBytes = 4 * 1024;

    private static (MunicipalTaxQueryRequest? Request, string? ErrorCode) MunicipalQuery(
        IQueryCollection query)
    {
        var ptin = query[MunicipalTaxLimits.FieldPtin];
        var authority = query[MunicipalTaxLimits.FieldAuthority];
        var year = query[MunicipalTaxLimits.FieldAssessmentYear];
        var lang = query[MunicipalTaxLimits.FieldLang];
        if (ptin.Count > 1 || authority.Count > 1 || year.Count > 1 || lang.Count > 1)
            return (null, MunicipalTaxErrorCodes.InvalidQuery);

        // Only the four closed keys are read. Every other key is forwarded,
        // without its value, to the accepted NET082 validator, which rejects
        // private/source-rights/mutation assertions and ignores truly unknown
        // keys. No rejected key or value is echoed by this transport layer.
        var unknown = new List<string>();
        foreach (var key in query.Keys)
        {
            if (string.Equals(key, MunicipalTaxLimits.FieldPtin, StringComparison.Ordinal)
                || string.Equals(key, MunicipalTaxLimits.FieldAuthority, StringComparison.Ordinal)
                || string.Equals(key, MunicipalTaxLimits.FieldAssessmentYear, StringComparison.Ordinal)
                || string.Equals(key, MunicipalTaxLimits.FieldLang, StringComparison.Ordinal))
                continue;
            if (unknown.Count > MunicipalTaxLimits.MaxUnknownFields) break;
            unknown.Add(key);
        }
        return (new MunicipalTaxQueryRequest(
            ptin.Count == 1 ? ptin[0] : null,
            ptin.Count > 0,
            authority.Count == 1 ? authority[0] : null,
            authority.Count > 0,
            year.Count == 1 ? year[0] : null,
            year.Count > 0,
            lang.Count == 1 ? lang[0] : null,
            lang.Count > 0,
            null,
            unknown), null);
    }

    private static IResult MunicipalTransportFailure(string code) =>
        Results.Json(
            new { error = new { code, message = MunicipalTaxErrorCodes.ClientMessages[code], clientSafe = true } },
            statusCode: StatusCodes.Status400BadRequest);

    // Success emits only the bounded NET081 wire projection at the top level;
    // a failure carries only {error:{code,message,clientSafe}} with the status
    // fixed by the accepted NET083 service (400/403/404) -- never the internal
    // fixture statement, a rejected value or any private key.
    private static IResult MunicipalTaxResult(MunicipalTaxPreviewResult result)
    {
        if (!result.Valid)
            return Results.Json(
                new { error = new { code = result.Error!.Code, message = result.Error.Message, clientSafe = true } },
                statusCode: result.Status);
        object payload = result.Assessment is not null
            ? MunicipalAssessmentWire(result.Assessment)
            : MunicipalDuesWire(result.Dues!);
        return Results.Json(payload, statusCode: StatusCodes.Status200OK);
    }

    private static object MunicipalIndicatorWire(MunicipalTaxStatusIndicator indicator) => new
    {
        code = indicator.Code,
        symbol = indicator.Symbol,
        shape = indicator.Shape,
        ariaLabel = indicator.AriaLabel,
        colorAlone = indicator.ColorAlone,
        meaning = indicator.Meaning,
    };

    private static object MunicipalDisclosuresWire(MunicipalTaxDisclosures disclosures) => new
    {
        statutoryReceiptNotice = disclosures.StatutoryReceiptNotice,
        titleNonCertificationNotice = disclosures.TitleNonCertificationNotice,
        buildingRegularisationNotice = disclosures.BuildingRegularisationNotice,
        unindexedNotice = disclosures.UnindexedNotice,
        disputedNotice = disclosures.DisputedNotice,
        legalAdviceNotice = disclosures.LegalAdviceNotice,
        privacyNotice = disclosures.PrivacyNotice,
        entitlementNotice = disclosures.EntitlementNotice,
        syntheticOnlyNotice = disclosures.SyntheticOnlyNotice,
        provenanceOnlyNotice = disclosures.ProvenanceOnlyNotice,
        marathiDraftNotice = disclosures.MarathiDraftNotice,
    };

    private static object MunicipalReceiptWire(TaxReceipt receipt) => new
    {
        challanNumber = receipt.ChallanNumber,
        receiptDate = receipt.ReceiptDate,
        amountPaidInr = receipt.AmountPaidInr,
        paymentMode = receipt.PaymentMode,
        status = receipt.Status,
        sourceRightsStatus = receipt.SourceRightsStatus,
    };

    private static object MunicipalDuesBreakdownWire(DuesBreakdown dues) => new
    {
        arrearsPrincipalInr = dues.ArrearsPrincipalInr,
        penaltyInr = dues.PenaltyInr,
        interestInr = dues.InterestInr,
        rebateAppliedInr = dues.RebateAppliedInr,
        totalOutstandingInr = dues.TotalOutstandingInr,
        currency = dues.Currency,
    };

    private static object MunicipalAssessmentWire(MunicipalTaxAssessmentEnvelope envelope)
    {
        // Optional contract fields are emitted only when the domain carries
        // them: a null ARV/date is never coerced to zero/epoch and a status
        // notice appears only for the two states whose copy requires a denial
        // of a nil-liability / final-adjudication conclusion.
        var wire = new Dictionary<string, object?>
        {
            ["ptin"] = envelope.Ptin,
            ["authority"] = envelope.Authority,
            ["authorityName"] = envelope.AuthorityName,
            ["city"] = envelope.City,
            ["locality"] = envelope.Locality,
            ["assessmentYear"] = envelope.AssessmentYear,
            ["assessmentStatus"] = envelope.AssessmentStatus,
            ["statusIndicator"] = MunicipalIndicatorWire(envelope.StatusIndicator),
            ["sourceRightsStatus"] = envelope.SourceRightsStatus,
            ["provenance"] = envelope.Provenance,
            ["legalBoundaryDisclosures"] = MunicipalDisclosuresWire(envelope.LegalBoundaryDisclosures),
            ["annualRateableValueInr"] = envelope.AnnualRateableValueInr,
            ["currency"] = envelope.Currency,
            ["lastBillDate"] = envelope.LastBillDate,
            ["lastReceiptDate"] = envelope.LastReceiptDate,
            ["receiptHistory"] = envelope.ReceiptHistory.Select(MunicipalReceiptWire).ToArray(),
        };
        if (envelope.DisputedNotice is not null) wire["disputedNotice"] = envelope.DisputedNotice;
        if (envelope.UnindexedNotice is not null) wire["unindexedNotice"] = envelope.UnindexedNotice;
        return wire;
    }

    private static object MunicipalDuesWire(MunicipalTaxDuesEnvelope envelope)
    {
        var wire = new Dictionary<string, object?>
        {
            ["ptin"] = envelope.Ptin,
            ["authority"] = envelope.Authority,
            ["authorityName"] = envelope.AuthorityName,
            ["city"] = envelope.City,
            ["locality"] = envelope.Locality,
            ["assessmentYear"] = envelope.AssessmentYear,
            ["assessmentStatus"] = envelope.AssessmentStatus,
            ["statusIndicator"] = MunicipalIndicatorWire(envelope.StatusIndicator),
            ["sourceRightsStatus"] = envelope.SourceRightsStatus,
            ["provenance"] = envelope.Provenance,
            ["legalBoundaryDisclosures"] = MunicipalDisclosuresWire(envelope.LegalBoundaryDisclosures),
            ["objectionFiled"] = envelope.ObjectionFiled,
            ["objectionReference"] = envelope.ObjectionReference,
            ["duesBreakdown"] = envelope.DuesBreakdown is null ? null : MunicipalDuesBreakdownWire(envelope.DuesBreakdown),
        };
        if (envelope.DisputedNotice is not null) wire["disputedNotice"] = envelope.DisputedNotice;
        if (envelope.UnindexedNotice is not null) wire["unindexedNotice"] = envelope.UnindexedNotice;
        return wire;
    }
    // ---- MHP-NET-089 transport edge for the two CERSAI preview routes. ----
    // The raw encoded query is capped before shaping so an oversized request
    // never reaches a fixture lookup and no rejected content is echoed or
    // logged. Only the three closed keys are read; every other key is
    // forwarded without its value to the accepted NET088 validator.
    private const int CersaiMaxQueryBytes = 4 * 1024;

    private static (CersaiQueryRequest? Request, string? ErrorCode) CersaiQuery(
        IQueryCollection query)
    {
        var assetId = query[CersaiLimits.FieldAssetId];
        var surveyNumber = query[CersaiLimits.FieldSurveyNumber];
        var lang = query[CersaiLimits.FieldLang];
        if (assetId.Count > 1 || surveyNumber.Count > 1 || lang.Count > 1)
            return (null, CersaiErrorCodes.InvalidQuery);

        // A JSON number in the accepted NET086 wrong-type example arrives on a
        // GET query as an all-digit token. It can never be a closed CER- id, so
        // classify it as the contract's non-string INVALID_ASSET_ID before the
        // pure validator sees it (400, no echo, no projection).
        var rawAssetId = assetId.Count == 1 ? assetId[0] : null;
        if (rawAssetId is not null && rawAssetId.Length > 0
            && rawAssetId.All(character => character is >= '0' and <= '9'))
            return (null, CersaiErrorCodes.InvalidAssetId);

        var unknown = new List<string>();
        foreach (var key in query.Keys)
        {
            if (string.Equals(key, CersaiLimits.FieldAssetId, StringComparison.Ordinal)
                || string.Equals(key, CersaiLimits.FieldSurveyNumber, StringComparison.Ordinal)
                || string.Equals(key, CersaiLimits.FieldLang, StringComparison.Ordinal))
                continue;
            if (unknown.Count > CersaiLimits.MaxUnknownFields) break;
            unknown.Add(key);
        }
        return (new CersaiQueryRequest(
            assetId.Count == 1 ? assetId[0] : null,
            assetId.Count > 0,
            surveyNumber.Count == 1 ? surveyNumber[0] : null,
            surveyNumber.Count > 0,
            lang.Count == 1 ? lang[0] : null,
            lang.Count > 0,
            null,
            unknown), null);
    }

    private static IResult CersaiTransportFailure(string code) =>
        Results.Json(
            new { error = new { code, message = CersaiErrorCodes.ClientMessages[code], clientSafe = true } },
            statusCode: StatusCodes.Status400BadRequest);

    // Success emits only the bounded NET086 wire projection at the top level;
    // a failure carries only {error:{code,message,clientSafe}} with the status
    // fixed by the accepted NET088 service (400/403/404) -- never the internal
    // provenance statement, a rejected value or any private key.
    private static IResult CersaiResult(CersaiPreviewResult result)
    {
        if (!result.Valid)
            return Results.Json(
                new { error = new { code = result.Error!.Code, message = result.Error.Message, clientSafe = true } },
                statusCode: result.Status);
        object payload = result.SecurityInterests is not null
            ? CersaiSecurityInterestsWire(result.SecurityInterests)
            : CersaiChargesWire(result.Charges!);
        return Results.Json(payload, statusCode: StatusCodes.Status200OK);
    }

    private static object CersaiProvenanceWire(CersaiProvenance provenance) => new
    {
        kind = provenance.Kind,
        notLive = provenance.NotLive,
        sourceRightsStatus = provenance.SourceRightsStatus,
    };

    private static object CersaiCoverageWire(CersaiCoverage coverage) => new
    {
        state = coverage.State,
        countLabel = coverage.CountLabel,
        notice = coverage.Notice,
    };

    private static object CersaiSecurityInterestsWire(CersaiSecurityInterestEnvelope envelope)
    {
        var wire = new Dictionary<string, object?>
        {
            ["assetId"] = envelope.AssetId,
            ["locale"] = envelope.Locale,
            ["provenance"] = CersaiProvenanceWire(envelope.Provenance),
            ["coverage"] = CersaiCoverageWire(envelope.Coverage),
            ["securityInterests"] = envelope.SecurityInterests.Select(CersaiSecurityInterestWireEntry).ToArray(),
            ["disclosures"] = CersaiDisclosuresWire(envelope.Disclosures),
            ["pendingHumanGates"] = envelope.PendingHumanGates,
        };
        return wire;
    }

    private static object CersaiSecurityInterestWireEntry(CersaiSecurityInterestWireEntry entry) => new
    {
        entry.ChargeId,
        ChargeType = entry.ChargeType,
        entry.LenderCode,
        entry.RegistrationDate,
        entry.RegistrationNumber,
        entry.SatisfactionStatus,
        entry.SatisfactionDate,
        entry.ChargeAmountINR,
        entry.SourceRightsStatus,
    };

    private static object CersaiChargesWire(CersaiChargesEnvelope envelope)
    {
        var wire = new Dictionary<string, object?>
        {
            ["assetId"] = envelope.AssetId,
            ["surveyNumber"] = envelope.SurveyNumber,
            ["locale"] = envelope.Locale,
            ["provenance"] = CersaiProvenanceWire(envelope.Provenance),
            ["coverage"] = CersaiCoverageWire(envelope.Coverage),
            ["charges"] = envelope.Charges.Select(CersaiChargeWireEntry).ToArray(),
            ["disclosures"] = CersaiDisclosuresWire(envelope.Disclosures),
            ["pendingHumanGates"] = envelope.PendingHumanGates,
        };
        return wire;
    }

    private static object CersaiChargeWireEntry(CersaiChargeWireEntry entry) => new
    {
        entry.AssetId,
        entry.SurveyNumber,
        entry.ChargeId,
        entry.ChargeType,
        entry.LenderCode,
        entry.RegistrationDate,
        entry.SatisfactionStatus,
        entry.SatisfactionDate,
        entry.NonColorIndicator,
        entry.SourceRightsStatus,
    };

    private static object CersaiDisclosuresWire(CersaiDisclosures disclosures) => new
    {
        sarfaesiRegistrationNotice = disclosures.SarfaesiRegistrationNotice,
        noCleanEncumbranceNotice = disclosures.NoCleanEncumbranceNotice,
        notIndexedFailClosedNotice = disclosures.NotIndexedFailClosedNotice,
        noSatisfactionGuaranteeNotice = disclosures.NoSatisfactionGuaranteeNotice,
        noPriorityOrEnforceabilityNotice = disclosures.NoPriorityOrEnforceabilityNotice,
        drtExclusionNotice = disclosures.DrtExclusionNotice,
        strictZeroDefectNotice = disclosures.StrictZeroDefectNotice,
        ecScopeNotice = disclosures.EcScopeNotice,
        legalAdviceNotice = disclosures.LegalAdviceNotice,
        privacyNotice = disclosures.PrivacyNotice,
        mandatoryDisclosureNotice = disclosures.MandatoryDisclosureNotice,
        noPaymentOrValuationClaim = disclosures.NoPaymentOrValuationClaim,
    };

    // ---- MHP-NET-094 transport edge for the two ASR valuation routes. ----
    // The route owns the operation discriminator (the service also re-asserts
    // it from the method). The raw query is capped before shaping so an
    // oversized request never reaches a fixture lookup and no rejected value
    // is echoed. Duplicate closed keys are rejected. Unknown/private/
    // mutation/source-rights keys are collected by key only and forwarded to
    // the frozen NET092 validator, which owns closed classification and
    // precedence. No value is coerced, defaulted, logged or echoed.
    private const int AsrMaxQueryBytes = 4 * 1024;

    private static readonly JsonSerializerOptions AsrWireOptions = new(JsonSerializerDefaults.Web);

    private const string AsrWireContentType = "application/json; charset=utf-8";

    private static async ValueTask<IResult> AsrPreviewAsync(
        HttpContext context,
        AsrValuationPreviewService service,
        string operation,
        CancellationToken cancellationToken)
    {
        if (!HttpMethods.IsGet(context.Request.Method))
            return AsrTransportFailure(AsrValuationErrorCodes.InvalidQuery);

        if (context.Request.QueryString.Value is { Length: > AsrMaxQueryBytes })
            return AsrTransportFailure(AsrValuationErrorCodes.InvalidQuery);

        var (request, transportError) = AsrQuery(context.Request.Query, operation);
        if (request is null)
            return AsrTransportFailure(transportError ?? AsrValuationErrorCodes.InvalidQuery);

        var result = operation == AsrValuationLimits.OperationGetStampDutyGuidance
            ? await service.GetStampDutyGuidanceAsync(request, cancellationToken)
            : await service.GetAsrValuationAsync(request, cancellationToken);

        if (result.Valid && result.Projection is not null)
            return Results.Text(
                JsonSerializer.Serialize(result.Projection, AsrWireOptions),
                AsrWireContentType,
                statusCode: StatusCodes.Status200OK);

        var error = result.Error ?? new AsrValuationError(
            AsrValuationErrorCodes.InvalidQuery,
            AsrValuationLimits.FieldRequest,
            AsrValuationErrorCodes.ClientMessages[AsrValuationErrorCodes.InvalidQuery]);
        return Results.Text(
            JsonSerializer.Serialize(
                new { error = new { code = error.Code, message = error.Message, clientSafe = true } },
                AsrWireOptions),
            AsrWireContentType,
            statusCode: error.Status);
    }

    private static (AsrValuationQueryRequest? Request, string? ErrorCode) AsrQuery(
        IQueryCollection query, string operation)
    {
        var listing = query[AsrValuationLimits.FieldListingId];
        var lang = query[AsrValuationLimits.FieldLang];
        if (listing.Count > 1 || lang.Count > 1)
            return (null, AsrValuationErrorCodes.InvalidQuery);

        var unknown = new List<string>();
        foreach (var key in query.Keys)
        {
            if (string.Equals(key, AsrValuationLimits.FieldListingId, StringComparison.Ordinal)
                || string.Equals(key, AsrValuationLimits.FieldLang, StringComparison.Ordinal))
                continue;
            if (unknown.Count > AsrValuationLimits.MaxUnknownFields)
                return (null, AsrValuationErrorCodes.UnknownFieldsPresent);
            unknown.Add(key);
        }

        return (new AsrValuationQueryRequest(
            listing.Count == 1 ? listing[0] : null,
            listing.Count > 0,
            lang.Count == 1 ? lang[0] : null,
            lang.Count > 0,
            "GET",
            operation == AsrValuationLimits.OperationGetStampDutyGuidance
                ? AsrValuationLimits.PathStampDutyGuidance
                : AsrValuationLimits.PathAsrValuation,
            operation,
            unknown), null);
    }

    private static IResult AsrTransportFailure(string code) =>
        Results.Text(
            JsonSerializer.Serialize(
                new { error = new { code, message = AsrValuationErrorCodes.ClientMessages[code], clientSafe = true } },
                AsrWireOptions),
            AsrWireContentType,
            statusCode: StatusCodes.Status400BadRequest);

    // ---- MHP-NET-099 transport edge for the synthetic evidence catalog. ----
    // The route is GET-only by behavior: every other method is rejected with
    // the closed 400 MALFORMED_REQUEST envelope because the NET096 contract
    // closes the status set at 200/400/404 and a 405 would leave it. The raw
    // query is capped before any key is read, repeated non-filter keys are a
    // hostile duplicate, and every supplied key name (including sourceFilter)
    // is forwarded to the frozen NET097 validator so private/mutation/
    // entitlement names, empty or overlong names and duplicate/overlong source
    // ids are rejected with one bounded error. No value is echoed, defaulted,
    // logged or coerced; the service owns every domain outcome.
    private const int EvidenceCatalogMaxQueryBytes = 4 * 1024;

    private const string EvidenceCatalogFieldSourceFilter = "sourceFilter";

    private static readonly JsonSerializerOptions EvidenceCatalogWireOptions = new(JsonSerializerDefaults.Web);

    private const string EvidenceCatalogWireContentType = "application/json; charset=utf-8";

    private static async ValueTask<IResult> EvidenceCatalogPreviewAsync(
        HttpContext context,
        EvidenceSourceCatalogService service,
        CancellationToken cancellationToken)
    {
        if (!HttpMethods.IsGet(context.Request.Method))
            return EvidenceCatalogTransportFailure(EvidenceSourceCatalogValidator.CodeMalformedRequest, "request");
        if (context.Request.QueryString.Value is { Length: > EvidenceCatalogMaxQueryBytes })
            return EvidenceCatalogTransportFailure(EvidenceSourceCatalogValidator.CodeMalformedRequest, "request");

        var query = context.Request.Query;
        var keys = new List<string>(query.Count);
        foreach (var key in query.Keys)
            keys.Add(key);

        // A repeated non-filter key is a hostile duplicate. A repeated
        // sourceFilter key is an array value; the validator rejects repeated
        // ids inside that array, so the duplicate-id rule still holds.
        foreach (var key in keys)
        {
            if (!string.Equals(key, EvidenceCatalogFieldSourceFilter, StringComparison.Ordinal)
                && query[key].Count > 1)
                return EvidenceCatalogTransportFailure(EvidenceSourceCatalogValidator.CodeMalformedRequest, "request");
        }

        var sourceFilter = query[EvidenceCatalogFieldSourceFilter];
        var filterValues = sourceFilter.Select(value => value ?? string.Empty).ToArray();
        var request = new EvidenceSourceCatalogQueryRequest(
            filterValues.Length == 0 ? null : filterValues,
            filterValues.Length > 0,
            keys,
            keys.Count > 0);

        var result = await service.GetCatalogAsync(request, cancellationToken);
        if (result.IsSuccess && result.Catalog is not null)
            return Results.Text(
                JsonSerializer.Serialize(EvidenceCatalogWire(result.Catalog), EvidenceCatalogWireOptions),
                EvidenceCatalogWireContentType,
                statusCode: StatusCodes.Status200OK);

        var error = result.Errors.Length switch
        {
            1 => result.Errors[0],
            _ => new EvidenceSourceCatalogError(
                EvidenceSourceCatalogValidator.CodeMalformedRequest,
                "request",
                "Malformed request. No catalog or value is echoed."),
        };
        return Results.Text(
            JsonSerializer.Serialize(EvidenceCatalogFailureWire(error, result.StatusCode), EvidenceCatalogWireOptions),
            EvidenceCatalogWireContentType,
            statusCode: result.StatusCode);
    }

    // Success is the exact NET096 positive example: a closed seven-source
    // inventory in stable order (or the exact filtered subset in canonical
    // order), synthetic provenance and the three boundary flags. No per-source
    // payload, count, price, score, PII or property identifier is emitted; a
    // filtered response never contains an unfiltered source.
    private static object EvidenceCatalogWire(EvidenceSourceCatalog catalog)
    {
        var sources = catalog.Sources;
        return new Dictionary<string, object?>
        {
            ["available"] = true,
            ["sourceIds"] = sources.Select(source => source.Id).ToArray(),
            ["routePaths"] = catalog.RoutePaths.ToArray(),
            ["syntheticProvenance"] = new Dictionary<string, object?>
            {
                ["kind"] = EvidenceSourceCatalog.ProvenanceKind,
                ["notLive"] = true,
                ["noSourceRightsClaim"] = true,
            },
            ["noClearance"] = sources.All(source => source.NoClearance),
            ["fixtureJoinProhibited"] = sources.All(source => source.FixtureJoinProhibited),
            ["propertyAssociation"] = sources.Any(source => source.PropertyAssociation),
        };
    }

    // Failure is the NET096 unavailable/malformed envelope without the
    // illustrative requestedSourceId: the validator forbids echoing any
    // rejected value, so the rejected id never appears in code or message.
    private static object EvidenceCatalogFailureWire(
        EvidenceSourceCatalogError error, int statusCode) => new Dictionary<string, object?>
    {
        ["available"] = false,
        ["errorCode"] = error.Code,
        ["httpStatus"] = statusCode,
        ["message"] = error.Message,
        ["echo"] = false,
        ["data"] = null,
        ["clearance"] = null,
    };

    private static IResult EvidenceCatalogTransportFailure(string code, string field)
    {
        var error = new EvidenceSourceCatalogError(
            code,
            field,
            code == EvidenceSourceCatalogValidator.CodeMalformedRequest
                ? "Malformed request. No catalog or value is echoed."
                : "Unknown source id. The closed catalog contains seven sources.");
        return Results.Text(
            JsonSerializer.Serialize(EvidenceCatalogFailureWire(error, StatusCodes.Status400BadRequest), EvidenceCatalogWireOptions),
            EvidenceCatalogWireContentType,
            statusCode: StatusCodes.Status400BadRequest);
    }
}
