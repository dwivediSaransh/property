namespace Property.Api.Domain;

// Property-owned wire values, shared by web and mobile. No provider/runtime types.
public sealed record FoundationStatus(
    string AppSlug, string ListingState, string ResearchState,
    string MarketState, bool PaidEnabled, string Reason);

public sealed record ResearchAvailability(string State, string Reason, object? Value);
