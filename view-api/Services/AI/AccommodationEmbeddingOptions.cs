namespace StarlingHome.Api.Services.AI;

public sealed class AccommodationEmbeddingOptions
{
    public const string SectionName = "AccommodationEmbedding";
    public int BatchSize { get; set; } = 25;
}
