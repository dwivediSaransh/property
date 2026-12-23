using System.Collections.Immutable;
using System.Globalization;
using Property.Api.Domain;

namespace Property.Api.Application;

// Raw request shape for the closed synthetic market sample (implemented by
// MHP-NET-102). Every value is nullable or key-present so malformed input is
// observed and rejected rather than silently coerced; every object carries a
// transport-supplied field-name list so unknown, private, mutation/entitlement
// and source-rights keys are observed before any value analysis. Pure
// validator: no I/O, clock, randomness, identity, HTTP, persistence, provider
// or network call. A rejected request yields no typed sample and no partial
// projection. No rejected value is echoed.
public sealed record MarketSampleScopeInput(
    IReadOnlyList<string>? SuppliedFieldNames,
    bool SuppliedFieldNamesKeyPresent,
    string? PropertyClass,
    bool PropertyClassKeyPresent,
    string? AreaBasis,
    bool AreaBasisKeyPresent,
    MarketSampleGeographyInput? Geography,
    bool GeographyKeyPresent);

public sealed record MarketSampleWindowInput(
    IReadOnlyList<string>? SuppliedFieldNames,
    bool SuppliedFieldNamesKeyPresent,
    string? From,
    bool FromKeyPresent,
    string? To,
    bool ToKeyPresent);

public sealed record MarketSampleConsiderationInput(
    IReadOnlyList<string>? SuppliedFieldNames,
    bool SuppliedFieldNamesKeyPresent,
    double? AmountInr,
    bool AmountInrKeyPresent,
    string? Currency,
    bool CurrencyKeyPresent,
    string? Availability,
    bool AvailabilityKeyPresent);

public sealed record MarketSampleAreaInput(
    IReadOnlyList<string>? SuppliedFieldNames,
    bool SuppliedFieldNamesKeyPresent,
    string? ValueText,
    bool ValueTextKeyPresent,
    double? ValueNumber,
    bool ValueNumberKeyPresent,
    string? Unit,
    bool UnitKeyPresent,
    string? Basis,
    bool BasisKeyPresent);

public sealed record MarketSampleGeographyInput(
    IReadOnlyList<string>? SuppliedFieldNames,
    bool SuppliedFieldNamesKeyPresent,
    string? SroCode,
    bool SroCodeKeyPresent,
    string? District,
    bool DistrictKeyPresent,
    string? Taluka,
    bool TalukaKeyPresent,
    string? Locality,
    bool LocalityKeyPresent);

public sealed record MarketSampleDocumentInput(
    IReadOnlyList<string>? SuppliedFieldNames,
    bool SuppliedFieldNamesKeyPresent,
    string? DocumentId,
    bool DocumentIdKeyPresent,
    string? DocumentKey,
    bool DocumentKeyKeyPresent,
    string? DocumentKind,
    bool DocumentKindKeyPresent,
    string? RegistrationDate,
    bool RegistrationDateKeyPresent,
    MarketSampleConsiderationInput? Consideration,
    bool ConsiderationKeyPresent,
    MarketSampleAreaInput? Area,
    bool AreaKeyPresent,
    string? PropertyClass,
    bool PropertyClassKeyPresent,
    MarketSampleGeographyInput? Geography,
    bool GeographyKeyPresent,
    IReadOnlyList<string>? SourceFixtureIds,
    bool SourceFixtureIdsKeyPresent,
    bool IsBundle,
    bool IsBundleKeyPresent,
    string? AllocationStatus,
    bool AllocationStatusKeyPresent,
    double? FractionalShare,
    bool FractionalShareKeyPresent,
    string? Supersedes,
    bool SupersedesKeyPresent,
    int JointPartyCount,
    bool JointPartyCountKeyPresent);

public sealed record MarketSampleRequestInput(
    IReadOnlyList<string>? SuppliedFieldNames,
    bool SuppliedFieldNamesKeyPresent,
    MarketSampleScopeInput? Scope,
    bool ScopeKeyPresent,
    MarketSampleWindowInput? Window,
    bool WindowKeyPresent,
    ImmutableArray<MarketSampleDocumentInput> Documents,
    bool DocumentsKeyPresent,
    string? AsOf,
    bool AsOfKeyPresent,
    string? Locale,
    bool LocaleKeyPresent);

// Pure validator for the MHP-NET-102 typed market-sample request. It enforces
// the closed MHP-NET-101 schema: identifiers, synthetic fixture namespaces,
// closed property classes/bases/units and dimensionally compatible pairs,
// positive finite integer disclosed consideration with null unavailable or
// suppressed consideration, real calendar dates no later than asOf, bounded
// complete-month windows, non-negative bounded areas (zero only for LAND_*),
// closed bundle allocation status, explicit fractional shares and explicit
// supersession identifiers. It rejects unknown/private/mutation/entitlement/
// source-rights keys at every object level with one bounded client-safe error.
public static class MarketSampleValidator
{
    private static MarketSampleError InvalidQuery(string field) =>
        new(MarketSampleErrorCodes.InvalidQuery, field,
            MarketSampleErrorCodes.ClientMessages[MarketSampleErrorCodes.InvalidQuery]);

    private static MarketSampleError Invalid(string code, string field) =>
        new(code, field, MarketSampleErrorCodes.ClientMessages[code]);

    private static MarketSampleError? CheckObject(object? value, bool keyPresent, string field) =>
        value is null && keyPresent || value is not null && !keyPresent
            ? Invalid(MarketSampleErrorCodes.InvalidQuery, field)
            : null;

    private static MarketSampleError? ClassifySuppliedNames(
        IReadOnlyList<string>? names,
        string[] allowed,
        string field)
    {
        if (names is null)
            return Invalid(MarketSampleErrorCodes.InvalidQuery, field);

        if (names.Count > MarketSampleLimits.MaxSuppliedFieldNames)
            return Invalid(MarketSampleErrorCodes.InvalidQuery, field);

        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var name in names)
        {
            if (name is null || name.Length == 0 || name.Length > MarketSampleLimits.MaxTextLength)
                return Invalid(MarketSampleErrorCodes.InvalidQuery, field);

            if (!seen.Add(name))
                return Invalid(MarketSampleErrorCodes.InvalidQuery, field);

            if (MarketSampleLimits.SourceRightsFields.Contains(name, StringComparer.Ordinal))
                return Invalid(MarketSampleErrorCodes.SourceRightsDenied, field);

            if (MarketSampleLimits.PrivateFields.Contains(name, StringComparer.Ordinal))
                return Invalid(MarketSampleErrorCodes.PrivateFieldsPresent, field);

            if (MarketSampleLimits.MutationFields.Contains(name, StringComparer.Ordinal))
                return Invalid(MarketSampleErrorCodes.MutationFieldsPresent, field);

            if (!allowed.Contains(name, StringComparer.Ordinal))
                return Invalid(MarketSampleErrorCodes.UnknownFieldsPresent, field);
        }

        return null;
    }

    private static bool CheckSuppliedSignal(
        IReadOnlyList<string>? names,
        bool keyPresent,
        string field)
    {
        if (names is null && keyPresent)
            return false;

        if (names is not null && !keyPresent)
            return false;

        return names is not null;
    }

    public static MarketSampleValidationResult Validate(MarketSampleRequestInput? request)
    {
        if (request is null)
            return MarketSampleValidationResult.Denied(InvalidQuery(MarketSampleLimits.FieldRequest));

        if (!CheckSuppliedSignal(request.SuppliedFieldNames, request.SuppliedFieldNamesKeyPresent,
                MarketSampleLimits.FieldSuppliedFieldNames))
            return MarketSampleValidationResult.Denied(InvalidQuery(MarketSampleLimits.FieldSuppliedFieldNames));

        var suppliedError = ClassifySuppliedNames(
            request.SuppliedFieldNames!,
            MarketSampleLimits.RequestFields,
            MarketSampleLimits.FieldSuppliedFieldNames);
        if (suppliedError is not null)
            return MarketSampleValidationResult.Denied(suppliedError);

        var scopeError = CheckObject(request.Scope, request.ScopeKeyPresent, MarketSampleLimits.FieldScope);
        if (scopeError is not null)
            return MarketSampleValidationResult.Denied(scopeError);

        var windowError = CheckObject(request.Window, request.WindowKeyPresent, MarketSampleLimits.FieldWindow);
        if (windowError is not null)
            return MarketSampleValidationResult.Denied(windowError);

        if (!request.AsOfKeyPresent || request.AsOf is null)
            return MarketSampleValidationResult.Denied(InvalidQuery(MarketSampleLimits.FieldAsOf));

        if (!MarketSampleLimits.TryParseTimestamp(request.AsOf, out var asOfTimestamp))
            return MarketSampleValidationResult.Denied(Invalid(MarketSampleErrorCodes.InvalidDate, MarketSampleLimits.FieldAsOf));

        var asOf = DateOnly.FromDateTime(asOfTimestamp.UtcDateTime);

        if (!request.DocumentsKeyPresent || request.Documents.IsDefault)
            return MarketSampleValidationResult.Denied(InvalidQuery(MarketSampleLimits.FieldDocuments));

        if (request.Documents.Length > MarketSampleLimits.MaxDocuments)
            return MarketSampleValidationResult.Denied(InvalidQuery(MarketSampleLimits.FieldDocuments));

        string locale = MarketSampleLimits.DefaultLocale;
        if (request.LocaleKeyPresent)
        {
            if (request.Locale is null
                || !MarketSampleLimits.SupportedLocales.Contains(request.Locale, StringComparer.Ordinal))
            {
                return MarketSampleValidationResult.Denied(InvalidQuery(MarketSampleLimits.FieldLocale));
            }

            locale = request.Locale;
        }

        var scope = ParseScope(request.Scope!);
        if (scope.Error is not null)
            return MarketSampleValidationResult.Denied(scope.Error);

        var window = ParseWindow(request.Window!, asOf);
        if (window.Error is not null)
            return MarketSampleValidationResult.Denied(window.Error);

        var typedDocuments = new MarketSampleDocument[request.Documents.Length];
        for (var index = 0; index < request.Documents.Length; index++)
        {
            var document = request.Documents[index];
            if (document is null)
                return MarketSampleValidationResult.Denied(
                    Invalid(MarketSampleErrorCodes.InvalidQuery, MarketSampleLimits.FieldDocumentItem(index)));

            var parsed = ParseDocument(document, index, asOf);
            if (parsed.Error is not null)
                return MarketSampleValidationResult.Denied(parsed.Error);

            typedDocuments[index] = parsed.Value!;
        }

        return MarketSampleValidationResult.Accepted(new MarketSampleRequest(
            scope.Value!,
            window.Value!,
            ImmutableArray.CreateRange(typedDocuments),
            asOf,
            locale));
    }

    private static (MarketSampleScope? Value, MarketSampleError? Error) ParseScope(
        MarketSampleScopeInput? input)
    {
        if (input is null)
            return (null, InvalidQuery(MarketSampleLimits.FieldScope));

        if (!CheckSuppliedSignal(input.SuppliedFieldNames, input.SuppliedFieldNamesKeyPresent,
                MarketSampleLimits.FieldSuppliedFieldNames))
            return (null, InvalidQuery(MarketSampleLimits.FieldSuppliedFieldNames));

        var suppliedError = ClassifySuppliedNames(
            input.SuppliedFieldNames!,
            MarketSampleLimits.ScopeFields,
            MarketSampleLimits.FieldSuppliedFieldNames);
        if (suppliedError is not null)
            return (null, suppliedError);

        if (!input.PropertyClassKeyPresent || input.PropertyClass is null)
            return (null, InvalidQuery(MarketSampleLimits.FieldPropertyClass));

        if (!MarketSampleLimits.PropertyClasses.Contains(input.PropertyClass, StringComparer.Ordinal))
            return (null, Invalid(MarketSampleErrorCodes.InvalidPropertyClass, MarketSampleLimits.FieldPropertyClass));

        if (!input.AreaBasisKeyPresent || input.AreaBasis is null)
            return (null, InvalidQuery(MarketSampleLimits.FieldAreaBasis));

        if (!MarketSampleLimits.AreaBases.Contains(input.AreaBasis, StringComparer.Ordinal))
            return (null, Invalid(MarketSampleErrorCodes.InvalidAreaBasis, MarketSampleLimits.FieldAreaBasis));

        if (input.Geography is null)
            return (null, InvalidQuery(MarketSampleLimits.FieldGeography));

        var geography = ParseGeography(input.Geography, MarketSampleLimits.FieldGeography);
        if (geography.Error is not null)
            return (null, geography.Error);

        return (new MarketSampleScope(
            input.PropertyClass,
            input.AreaBasis,
            geography.Value!), null);
    }

    private static (MarketSampleWindow? Value, MarketSampleError? Error) ParseWindow(
        MarketSampleWindowInput? input,
        DateOnly asOf)
    {
        if (input is null)
            return (null, InvalidQuery(MarketSampleLimits.FieldWindow));

        if (!CheckSuppliedSignal(input.SuppliedFieldNames, input.SuppliedFieldNamesKeyPresent,
                MarketSampleLimits.FieldSuppliedFieldNames))
            return (null, InvalidQuery(MarketSampleLimits.FieldSuppliedFieldNames));

        var suppliedError = ClassifySuppliedNames(
            input.SuppliedFieldNames!,
            MarketSampleLimits.WindowFields,
            MarketSampleLimits.FieldSuppliedFieldNames);
        if (suppliedError is not null)
            return (null, suppliedError);

        if (!input.FromKeyPresent || input.From is null)
            return (null, InvalidQuery(MarketSampleLimits.FieldWindowFrom));

        if (!input.ToKeyPresent || input.To is null)
            return (null, InvalidQuery(MarketSampleLimits.FieldWindowTo));

        if (!MarketSampleLimits.TryParseCalendarDate(input.From, out var from)
            || !MarketSampleLimits.TryParseCalendarDate(input.To, out var to))
        {
            return (null, Invalid(MarketSampleErrorCodes.InvalidDate, MarketSampleLimits.FieldWindow));
        }

        if (from > to || to > asOf)
            return (null, Invalid(MarketSampleErrorCodes.InvalidDate, MarketSampleLimits.FieldWindow));

        return (new MarketSampleWindow(from, to), null);
    }

    private static (MarketSampleGeography? Value, MarketSampleError? Error) ParseGeography(
        MarketSampleGeographyInput? input,
        string field)
    {
        if (input is null)
            return (null, InvalidQuery(field));

        if (!CheckSuppliedSignal(input.SuppliedFieldNames, input.SuppliedFieldNamesKeyPresent,
                MarketSampleLimits.FieldSuppliedFieldNames))
            return (null, InvalidQuery(MarketSampleLimits.FieldSuppliedFieldNames));

        var suppliedError = ClassifySuppliedNames(
            input.SuppliedFieldNames!,
            MarketSampleLimits.GeographyFields,
            MarketSampleLimits.FieldSuppliedFieldNames);
        if (suppliedError is not null)
            return (null, suppliedError);

        if (!input.SroCodeKeyPresent || input.SroCode is null)
            return (null, InvalidQuery(field + "." + MarketSampleLimits.FieldSroCode));

        if (!MarketSampleLimits.IsIdentifier(input.SroCode))
            return (null, Invalid(MarketSampleErrorCodes.InvalidQuery, field + "." + MarketSampleLimits.FieldSroCode));

        if (!MarketSampleLimits.SroCodes.Contains(input.SroCode, StringComparer.Ordinal))
            return (null, Invalid(MarketSampleErrorCodes.UnknownFixtureId, field + "." + MarketSampleLimits.FieldSroCode));

        if (!input.DistrictKeyPresent || input.District is null
            || input.District.Length == 0 || input.District.Length > MarketSampleLimits.MaxTextLength)
        {
            return (null, InvalidQuery(field + "." + MarketSampleLimits.FieldDistrict));
        }

        if (!input.TalukaKeyPresent || input.Taluka is null
            || input.Taluka.Length == 0 || input.Taluka.Length > MarketSampleLimits.MaxTextLength)
        {
            return (null, InvalidQuery(field + "." + MarketSampleLimits.FieldTaluka));
        }

        string? locality = null;
        if (input.LocalityKeyPresent)
        {
            if (input.Locality is null
                || input.Locality.Length == 0
                || input.Locality.Length > MarketSampleLimits.MaxTextLength)
            {
                return (null, InvalidQuery(field + "." + MarketSampleLimits.FieldLocality));
            }

            locality = input.Locality;
        }

        return (new MarketSampleGeography(
            input.SroCode,
            input.District,
            input.Taluka,
            locality), null);
    }

    private static (MarketSampleConsideration? Value, MarketSampleError? Error) ParseConsideration(
        MarketSampleConsiderationInput? input,
        string field)
    {
        if (input is null)
            return (null, InvalidQuery(field));

        if (!CheckSuppliedSignal(input.SuppliedFieldNames, input.SuppliedFieldNamesKeyPresent,
                MarketSampleLimits.FieldSuppliedFieldNames))
            return (null, InvalidQuery(MarketSampleLimits.FieldSuppliedFieldNames));

        var suppliedError = ClassifySuppliedNames(
            input.SuppliedFieldNames!,
            MarketSampleLimits.ConsiderationFields,
            MarketSampleLimits.FieldSuppliedFieldNames);
        if (suppliedError is not null)
            return (null, suppliedError);

        if (!input.AvailabilityKeyPresent || input.Availability is null)
            return (null, InvalidQuery(field + "." + MarketSampleLimits.FieldAvailability));

        if (!MarketSampleLimits.ConsiderationAvailabilities.Contains(input.Availability, StringComparer.Ordinal))
            return (null, Invalid(MarketSampleErrorCodes.InvalidConsideration,
                field + "." + MarketSampleLimits.FieldAvailability));

        if (!input.CurrencyKeyPresent || input.Currency is null)
            return (null, InvalidQuery(field + "." + MarketSampleLimits.FieldCurrency));

        if (!string.Equals(input.Currency, MarketSampleLimits.ConsiderationCurrency, StringComparison.Ordinal))
            return (null, Invalid(MarketSampleErrorCodes.InvalidConsideration,
                field + "." + MarketSampleLimits.FieldCurrency));

        if (input.Availability == MarketSampleLimits.ConsiderationDisclosed)
        {
            if (!input.AmountInrKeyPresent || input.AmountInr is null)
                return (null, Invalid(MarketSampleErrorCodes.InvalidConsideration,
                    field + "." + MarketSampleLimits.FieldAmountInr));

            if (!MarketSampleLimits.IsPositiveIntegralAmount(input.AmountInr))
                return (null, Invalid(MarketSampleErrorCodes.InvalidConsideration,
                    field + "." + MarketSampleLimits.FieldAmountInr));

            return (MarketSampleConsideration.Disclosed((long)input.AmountInr.Value), null);
        }

        if (input.AmountInrKeyPresent)
            return (null, Invalid(MarketSampleErrorCodes.InvalidConsideration,
                field + "." + MarketSampleLimits.FieldAmountInr));

        return input.Availability == MarketSampleLimits.ConsiderationUnavailable
            ? (MarketSampleConsideration.Unavailable(), null)
            : (MarketSampleConsideration.Suppressed(), null);
    }

    private static (MarketSampleArea? Value, MarketSampleError? Error) ParseArea(
        MarketSampleAreaInput? input,
        string field)
    {
        if (input is null)
            return (null, InvalidQuery(field));

        if (!CheckSuppliedSignal(input.SuppliedFieldNames, input.SuppliedFieldNamesKeyPresent,
                MarketSampleLimits.FieldSuppliedFieldNames))
            return (null, InvalidQuery(MarketSampleLimits.FieldSuppliedFieldNames));

        var suppliedError = ClassifySuppliedNames(
            input.SuppliedFieldNames!,
            MarketSampleLimits.AreaFields,
            MarketSampleLimits.FieldSuppliedFieldNames);
        if (suppliedError is not null)
            return (null, suppliedError);

        var textPresent = input.ValueTextKeyPresent;
        var numberPresent = input.ValueNumberKeyPresent;
        if (textPresent == numberPresent)
            return (null, InvalidQuery(field + "." + MarketSampleLimits.FieldValue));

        if (textPresent && input.ValueText is null)
            return (null, InvalidQuery(field + "." + MarketSampleLimits.FieldValue));

        if (numberPresent && input.ValueNumber is null)
            return (null, InvalidQuery(field + "." + MarketSampleLimits.FieldValue));

        if (!input.UnitKeyPresent || input.Unit is null)
            return (null, InvalidQuery(field + "." + MarketSampleLimits.FieldUnit));

        if (!MarketSampleLimits.AreaUnits.Contains(input.Unit, StringComparer.Ordinal))
            return (null, Invalid(MarketSampleErrorCodes.InvalidAreaUnit,
                field + "." + MarketSampleLimits.FieldUnit));

        if (!input.BasisKeyPresent || input.Basis is null)
            return (null, InvalidQuery(field + "." + MarketSampleLimits.FieldBasis));

        if (!MarketSampleLimits.AreaBases.Contains(input.Basis, StringComparer.Ordinal))
            return (null, Invalid(MarketSampleErrorCodes.InvalidAreaBasis,
                field + "." + MarketSampleLimits.FieldBasis));

        if (!MarketSampleLimits.IsCompatibleArea(input.Basis, input.Unit))
            return (null, Invalid(MarketSampleErrorCodes.InvalidAreaBasis,
                field + "." + MarketSampleLimits.FieldBasis));

        decimal value;
        if (textPresent)
        {
            if (!decimal.TryParse(
                    input.ValueText,
                    NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture,
                    out value))
            {
                return (null, InvalidQuery(field + "." + MarketSampleLimits.FieldValue));
            }
        }
        else
        {
            var number = input.ValueNumber!.Value;
            if (!MarketSampleLimits.IsFinite(number))
                return (null, InvalidQuery(field + "." + MarketSampleLimits.FieldValue));

            try
            {
                value = (decimal)number;
            }
            catch (OverflowException)
            {
                return (null, InvalidQuery(field + "." + MarketSampleLimits.FieldValue));
            }
        }

        if (value < 0m || value > MarketSampleLimits.MaxAreaValue)
            return (null, InvalidQuery(field + "." + MarketSampleLimits.FieldValue));

        if (value == 0m && !MarketSampleLimits.IsZeroAllowedBasis(input.Basis))
            return (null, Invalid(MarketSampleErrorCodes.InvalidAreaBasis,
                field + "." + MarketSampleLimits.FieldBasis));

        return (new MarketSampleArea(value, input.Unit, input.Basis), null);
    }

    private static (MarketSampleDocument? Value, MarketSampleError? Error) ParseDocument(
        MarketSampleDocumentInput input,
        int index,
        DateOnly asOf)
    {
        var item = MarketSampleLimits.FieldDocumentItem(index);

        if (!CheckSuppliedSignal(input.SuppliedFieldNames, input.SuppliedFieldNamesKeyPresent,
                MarketSampleLimits.FieldDocumentSuppliedFieldNames(index)))
            return (null, InvalidQuery(MarketSampleLimits.FieldDocumentSuppliedFieldNames(index)));

        var suppliedError = ClassifySuppliedNames(
            input.SuppliedFieldNames!,
            MarketSampleLimits.DocumentFields,
            MarketSampleLimits.FieldDocumentSuppliedFieldNames(index));
        if (suppliedError is not null)
            return (null, suppliedError);

        if (!input.DocumentIdKeyPresent || input.DocumentId is null)
            return (null, InvalidQuery(MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldDocumentId, index)));

        if (!MarketSampleLimits.IsIdentifier(input.DocumentId))
            return (null, Invalid(MarketSampleErrorCodes.InvalidIdentifier,
                MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldDocumentId, index)));

        if (!input.DocumentKeyKeyPresent || input.DocumentKey is null)
            return (null, InvalidQuery(MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldDocumentKey, index)));

        if (!MarketSampleLimits.IsIdentifier(input.DocumentKey))
            return (null, Invalid(MarketSampleErrorCodes.InvalidIdentifier,
                MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldDocumentKey, index)));

        if (!input.DocumentKindKeyPresent || input.DocumentKind is null)
            return (null, InvalidQuery(MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldDocumentKind, index)));

        if (!MarketSampleLimits.DocumentKinds.Contains(input.DocumentKind, StringComparer.Ordinal))
            return (null, InvalidQuery(MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldDocumentKind, index)));

        if (!input.RegistrationDateKeyPresent || input.RegistrationDate is null)
            return (null, InvalidQuery(MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldRegistrationDate, index)));

        if (!MarketSampleLimits.TryParseCalendarDate(input.RegistrationDate, out var registrationDate))
            return (null, Invalid(MarketSampleErrorCodes.InvalidDate,
                MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldRegistrationDate, index)));

        if (registrationDate > asOf)
            return (null, Invalid(MarketSampleErrorCodes.InvalidDate,
                MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldRegistrationDate, index)));

        if (!input.ConsiderationKeyPresent)
            return (null, InvalidQuery(MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldConsideration, index)));

        var consideration = ParseConsideration(
            input.Consideration,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldConsideration, index));
        if (consideration.Error is not null)
            return (null, consideration.Error);

        if (!input.AreaKeyPresent)
            return (null, InvalidQuery(MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldArea, index)));

        var area = ParseArea(
            input.Area,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldArea, index));
        if (area.Error is not null)
            return (null, area.Error);

        if (!input.PropertyClassKeyPresent || input.PropertyClass is null)
            return (null, InvalidQuery(MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldPropertyClass, index)));

        if (!MarketSampleLimits.PropertyClasses.Contains(input.PropertyClass, StringComparer.Ordinal))
            return (null, Invalid(MarketSampleErrorCodes.InvalidPropertyClass,
                MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldPropertyClass, index)));

        if (!input.GeographyKeyPresent)
            return (null, InvalidQuery(MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldGeography, index)));

        var geography = ParseGeography(
            input.Geography,
            MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldGeography, index));
        if (geography.Error is not null)
            return (null, geography.Error);

        if (!input.SourceFixtureIdsKeyPresent || input.SourceFixtureIds is null)
        {
            return (null, InvalidQuery(MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldSourceFixtureIds, index)));
        }

        var fixtures = input.SourceFixtureIds;
        if (fixtures.Count == 0 || fixtures.Count > MarketSampleLimits.MaxFixtureIdsPerDocument)
            return (null, Invalid(MarketSampleErrorCodes.InvalidFixtureId,
                MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldSourceFixtureIds, index)));

        var seenFixtures = new HashSet<string>(StringComparer.Ordinal);
        var hasMarketFixture = false;
        foreach (var fixture in fixtures)
        {
            if (fixture is null || !MarketSampleLimits.IsFixtureId(fixture))
                return (null, Invalid(MarketSampleErrorCodes.InvalidFixtureId,
                    MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldSourceFixtureIds, index)));

            if (!seenFixtures.Add(fixture))
                return (null, Invalid(MarketSampleErrorCodes.InvalidFixtureId,
                    MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldSourceFixtureIds, index)));

            if (MarketSampleLimits.IsSyntheticMarketFixture(fixture))
                hasMarketFixture = true;
        }

        if (!hasMarketFixture)
            return (null, Invalid(MarketSampleErrorCodes.InvalidFixtureId,
                MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldSourceFixtureIds, index)));

        var isBundle = input.IsBundle;
        var allocationStatus = "ALLOCATABLE";
        if (input.AllocationStatusKeyPresent)
        {
            if (input.AllocationStatus is null
                || !MarketSampleLimits.AllocationStatuses.Contains(input.AllocationStatus, StringComparer.Ordinal))
            {
                return (null, Invalid(MarketSampleErrorCodes.InvalidCoverage,
                    MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldAllocationStatus, index)));
            }

            allocationStatus = input.AllocationStatus;
        }

        decimal? fractionalShare = null;
        if (input.FractionalShareKeyPresent)
        {
            if (input.FractionalShare is null
                || !MarketSampleLimits.IsFinite(input.FractionalShare.Value)
                || input.FractionalShare.Value <= 0
                || input.FractionalShare.Value > 1)
            {
                return (null, InvalidQuery(MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldFractionalShare, index)));
            }

            fractionalShare = (decimal)input.FractionalShare.Value;
        }

        string? supersedes = null;
        if (input.SupersedesKeyPresent)
        {
            if (input.Supersedes is null)
                return (null, InvalidQuery(MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldSupersedes, index)));

            if (!MarketSampleLimits.IsIdentifier(input.Supersedes))
                return (null, Invalid(MarketSampleErrorCodes.InvalidIdentifier,
                    MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldSupersedes, index)));

            supersedes = input.Supersedes;
        }

        var jointPartyCount = input.JointPartyCount;
        if (input.JointPartyCountKeyPresent
            && (jointPartyCount < 0 || jointPartyCount > MarketSampleLimits.MaxJointPartyCount))
        {
            return (null, InvalidQuery(MarketSampleLimits.FieldDocument(MarketSampleLimits.FieldJointPartyCount, index)));
        }

        return (new MarketSampleDocument(
            input.DocumentId,
            input.DocumentKey,
            input.DocumentKind,
            registrationDate,
            consideration.Value!,
            area.Value!,
            input.PropertyClass,
            geography.Value!,
            ImmutableArray.CreateRange(fixtures),
            new MarketSampleBundle(isBundle, allocationStatus),
            fractionalShare,
            supersedes,
            jointPartyCount), null);
    }
}