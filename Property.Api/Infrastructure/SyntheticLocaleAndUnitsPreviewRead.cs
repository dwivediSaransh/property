using Property.Api.Application;
using Property.Api.Domain;

namespace Property.Api.Infrastructure;

// Clearly synthetic, immutable fixture catalogue for the accepted NET056
// locale/unit preview. Only 'en' and 'mr' exist; no live registry, translation
// service, source rights, owner contact, money data or provider call is
// represented. The static fixture table is never handed to a caller.
public sealed class SyntheticLocaleAndUnitsPreviewRead : ILocaleAndUnitsPreviewRead
{
    private static readonly LocalePreviewFixture[] Fixtures =
    [
        Fixture(LocaleAndUnitsLimits.LocaleEn, "locale-catalog-en"),
        Fixture(LocaleAndUnitsLimits.LocaleMr, "locale-catalog-mr-draft"),
    ];

    public ValueTask<LocalePreviewFixture?> GetAsync(
        string locale, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(locale);
        cancellationToken.ThrowIfCancellationRequested();

        // Exact ordinal lookup. An unmatched locale yields null; it never widens
        // into a search and never defaults to an arbitrary English fixture.
        var fixture = Array.Find(Fixtures,
            item => string.Equals(item.Locale, locale, StringComparison.Ordinal));
        if (fixture is null)
            return ValueTask.FromResult<LocalePreviewFixture?>(null);

        // Bounded immutable snapshot: a caller cannot mutate a shared dictionary
        // through the returned projection.
        return ValueTask.FromResult<LocalePreviewFixture?>(fixture with
        {
            Messages = new Dictionary<string, string>(fixture.Messages, StringComparer.Ordinal),
            UnitLabels = new Dictionary<string, string>(fixture.UnitLabels, StringComparer.Ordinal),
            PendingHumanGates = fixture.PendingHumanGates.ToArray(),
        });
    }

    private static LocalePreviewFixture Fixture(string locale, string sourceFixtureId) => new(
        locale,
        sourceFixtureId,
        new Dictionary<string, string>(LocaleCatalogDictionaries.ForLocale(locale), StringComparer.Ordinal),
        UnitLabels(locale),
        LocaleCatalogDictionaries.ReviewStatus(locale),
        LocaleCatalogDictionaries.PendingHumanGates(locale).ToArray(),
        LocaleAndUnitsPreviewProvenance.Synthetic());

    // Unit labels are read from the accepted NET057 domain helper rather than
    // duplicated here; the Marathi strings remain draft-pending review.
    private static IReadOnlyDictionary<string, string> UnitLabels(string locale)
    {
        var labels = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var name in LocaleAndUnitsLimits.SupportedUnits)
        {
            if (MaharashtraLandUnits.TryParse(name, out var unit))
                labels[name] = MaharashtraLandUnits.Label(unit, locale);
        }
        return labels;
    }
}
