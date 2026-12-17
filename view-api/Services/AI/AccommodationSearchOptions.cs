namespace StarlingHome.Api.Services.AI;

public sealed class AccommodationSearchOptions
{
    public const string SectionName = "AccommodationSearch";
    public int DefaultResultCount { get; set; } = 5;
    public int MaximumResultCount { get; set; } = 50;
}
