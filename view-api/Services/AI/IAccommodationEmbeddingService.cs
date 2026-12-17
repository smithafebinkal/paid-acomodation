namespace StarlingHome.Api.Services.AI;

public sealed record AccommodationEmbeddingIndexResult(
    int Processed,
    int Succeeded,
    int Failed,
    int BatchSize);

public interface IAccommodationEmbeddingService
{
    Task<AccommodationEmbeddingIndexResult> IndexMissingAsync(
        int? batchSize = null,
        CancellationToken cancellationToken = default);
}
