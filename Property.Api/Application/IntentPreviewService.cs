using System.Text.Json;
using System.Text.Json.Serialization;
using Property.Api.Domain;

namespace Property.Api.Application;

// MHP-NET-034: application orchestration for the stateless guest buyer-intent
// preview. The only inputs are a bounded request body and the app-owned locality
// read port; the accepted NET-032 validator and NET-031 domain types are reused
// without modification. No identity, provider, persistence, saved search, alert,
// contact collection, clock or randomness is involved, and no value is logged.
public sealed class IntentPreviewService
{
    private static readonly JsonDocumentOptions ParseOptions = new()
    {
        AllowTrailingCommas = false,
        CommentHandling = JsonCommentHandling.Disallow,
        MaxDepth = 16,
    };

    private readonly ILocalityGuidanceRead reader;

    public IntentPreviewService(ILocalityGuidanceRead reader) =>
        this.reader = reader ?? throw new ArgumentNullException(nameof(reader));

    public async ValueTask<IntentEvaluateResult> EvaluateAsync(
        Stream body, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(body);
        cancellationToken.ThrowIfCancellationRequested();

        var raw = await ReadBoundedAsync(body, cancellationToken);
        if (raw is null)
            return IntentEvaluateResult.Failure(Error(IntentAndGuidanceErrorCodes.InvalidPayloadSize));

        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(raw, ParseOptions);
        }
        catch (JsonException)
        {
            return IntentEvaluateResult.Failure(Error(IntentAndGuidanceErrorCodes.InvalidJson));
        }

        using (document)
        {
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
                return IntentEvaluateResult.Failure(Error(IntentAndGuidanceErrorCodes.InvalidJson));

            // Recursive key walking is deliberate: a forbidden key nested inside
            // an otherwise allowed object is still rejected before evaluation.
            var unknown = new List<string>();
            CollectKeys(root, unknown);

            var request = new IntentEvaluateRequest(
                Text(root, "intentKind"),
                Text(root, "localityId"),
                Text(root, "propertyType"),
                Text(root, "configuration"),
                Text(root, "timeline"),
                BudgetText(root, "budgetMin"),
                BudgetText(root, "budgetMax"),
                Text(root, "lang"),
                unknown);

            var validation = IntentAndGuidanceValidator.ValidateIntent(request);
            if (!validation.IsValid)
                return IntentEvaluateResult.Failure(validation.Error!);

            var preview = validation.Value!;
            cancellationToken.ThrowIfCancellationRequested();

            // Cohort-safe locality reference comes from the same app-owned port
            // used by the accepted locality endpoint. The read is exact-id and
            // cannot widen into a search or fall back to another fixture.
            var row = await reader.GetAsync(preview.LocalityId, cancellationToken);
            var guidance = MarketGuidance.FromSampleN(row?.SampleN);

            return IntentEvaluateResult.Success(new IntentEvaluateResponse(
                IntentPreviewProvenance.Synthetic(preview.LocalityId),
                IntentAndGuidanceLimits.Currency,
                IntentPreviewUnits.Synthetic(),
                preview.Locale,
                new IntentEvaluation(
                    preview.IntentKind,
                    BudgetStateName(preview.BudgetState),
                    new IntentBudgetRangeWire(preview.Budget.Min, preview.Budget.Max),
                    IntentAndGuidanceLimits.BudgetUnit,
                    IntentAndGuidanceLimits.UnavailableState,
                    null,
                    IntentAndGuidanceLimits.CoverageUnavailable,
                    guidance,
                    IntentAndGuidanceLimits.UnavailableState,
                    IntentAndGuidanceLimits.UnavailableState,
                    IntentAndGuidanceLimits.UnavailableState,
                    IntentAndGuidanceLimits.UnavailableState),
                IntentPreviewBoundary.Synthetic()));
        }
    }

    // Reads at most maxBytes + 1 so an oversized body is rejected before any
    // value is parsed, echoed or logged. Returning null means too large.
    private static async ValueTask<byte[]?> ReadBoundedAsync(Stream body, CancellationToken cancellationToken)
    {
        using var buffer = new MemoryStream();
        var chunk = new byte[4096];
        int read;
        while ((read = await body.ReadAsync(chunk, cancellationToken)) > 0)
        {
            if (buffer.Length + read > IntentAndGuidanceLimits.MaxPayloadBytes)
                return null;
            buffer.Write(chunk, 0, read);
        }
        return buffer.ToArray();
    }

    // Only keys outside the accepted request vocabulary are reported. The
    // accepted validator then classifies contact/document keys as private
    // before treating every other reported key as an unknown field.
    private static void CollectKeys(JsonElement element, List<string> keys)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            foreach (var property in element.EnumerateObject())
            {
                if (!IntentAndGuidanceVocabularies.RequestFields.Contains(
                        property.Name, StringComparer.Ordinal))
                    keys.Add(property.Name);
                CollectKeys(property.Value, keys);
            }
        }
        else if (element.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in element.EnumerateArray())
                CollectKeys(item, keys);
        }
    }

    private static string? Text(JsonElement root, string name) =>
        root.TryGetProperty(name, out var value)
            ? value.ValueKind switch
            {
                JsonValueKind.String => value.GetString(),
                JsonValueKind.Null => null,
                _ => value.GetRawText(),
            }
            : null;

    private static string? BudgetText(JsonElement root, string name)
    {
        if (!root.TryGetProperty(name, out var value)) return null;
        if (value.ValueKind == JsonValueKind.Null) return null;
        if (value.ValueKind == JsonValueKind.String)
        {
            // A stated but unusable string is invalid, not a missing budget.
            var text = value.GetString();
            return string.IsNullOrWhiteSpace(text) ? "?" : text;
        }
        return value.GetRawText();
    }

    // Enum state names are the accepted NET-031 vocabulary, not enum ToString().
    private static string BudgetStateName(IntentBudgetState state) => state switch
    {
        IntentBudgetState.Missing => IntentAndGuidanceLimits.BudgetStateMissing,
        IntentBudgetState.Valid => IntentAndGuidanceLimits.BudgetStateValid,
        IntentBudgetState.Zero => IntentAndGuidanceLimits.BudgetStateZero,
        IntentBudgetState.Invalid => IntentAndGuidanceLimits.BudgetStateInvalid,
        _ => IntentAndGuidanceLimits.BudgetStateInvalid,
    };

    // Only the two parse-level codes are produced here; every validation code
    // carries the bounded message supplied by the accepted NET-032 validator.
    private static readonly IReadOnlyDictionary<string, string> ParseMessages =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [IntentAndGuidanceErrorCodes.InvalidJson] = "Request body is not valid JSON.",
            [IntentAndGuidanceErrorCodes.InvalidPayloadSize] = "Request body exceeds the supported size.",
        };

    private static IntentAndGuidanceError Error(string code) =>
        new(code, ParseMessages[code]);
}

// Explicit wire projection: every money/availability concept is independent and
// money is never derived from another field or coerced from null to zero.
public sealed record IntentPreviewUnits(
    [property: JsonPropertyName("money")] string Money,
    [property: JsonPropertyName("sampleN")] string SampleN)
{
    public static IntentPreviewUnits Synthetic() =>
        new("INTEGER_RUPEES", IntentAndGuidanceLimits.SampleNUnit);
}

public sealed record IntentBudgetRangeWire(
    [property: JsonPropertyName("min")] long? Min,
    [property: JsonPropertyName("max")] long? Max);

public sealed record IntentEvaluation(
    [property: JsonPropertyName("intentKind")] string IntentKind,
    [property: JsonPropertyName("budgetState")] string BudgetState,
    [property: JsonPropertyName("budgetRange")] IntentBudgetRangeWire BudgetRange,
    [property: JsonPropertyName("budgetUnit")] string BudgetUnit,
    [property: JsonPropertyName("matchingState")] string MatchingState,
    [property: JsonPropertyName("availableListingsCount")] int? AvailableListingsCount,
    [property: JsonPropertyName("localityCoverage")] string LocalityCoverage,
    [property: JsonPropertyName("priceGuidance")] MarketGuidance PriceGuidance,
    [property: JsonPropertyName("askingPriceState")] string AskingPriceState,
    [property: JsonPropertyName("registeredConsiderationState")] string RegisteredConsiderationState,
    [property: JsonPropertyName("asrGuidanceState")] string AsrGuidanceState,
    [property: JsonPropertyName("affordabilityState")] string AffordabilityState);

public sealed record IntentEvaluateResponse(
    [property: JsonPropertyName("provenance")] IntentPreviewProvenance Provenance,
    [property: JsonPropertyName("currency")] string Currency,
    [property: JsonPropertyName("units")] IntentPreviewUnits Units,
    [property: JsonPropertyName("localeResolution")] LocaleResolution LocaleResolution,
    [property: JsonPropertyName("evaluation")] IntentEvaluation Evaluation,
    [property: JsonPropertyName("boundary")] IntentPreviewBoundary Boundary);

public sealed record IntentWireError(
    [property: JsonPropertyName("code")] string Code,
    [property: JsonPropertyName("message")] string Message,
    [property: JsonPropertyName("clientSafe")] bool ClientSafe);

public sealed record IntentErrorResponse(
    [property: JsonPropertyName("provenance")] IntentPreviewProvenance Provenance,
    [property: JsonPropertyName("currency")] string Currency,
    [property: JsonPropertyName("units")] IntentPreviewUnits Units,
    [property: JsonPropertyName("error")] IntentWireError Error);

// The host serializes the typed success/error payload at the top level, so no
// polymorphic/object inference is involved and the shapes stay explicit.
public sealed record IntentEvaluateResult(
    IntentEvaluateResponse? Response, IntentErrorResponse? Error, int StatusCode)
{
    public static IntentEvaluateResult Success(IntentEvaluateResponse response) =>
        new(response, null, StatusCodes.Status200OK);

    public static IntentEvaluateResult Failure(IntentAndGuidanceError error) =>
        new(null,
            new IntentErrorResponse(
                IntentPreviewProvenance.Synthetic(),
                IntentAndGuidanceLimits.Currency,
                IntentPreviewUnits.Synthetic(),
                new IntentWireError(error.Code, error.Message, error.ClientSafe)),
            StatusCodes.Status400BadRequest);
}
