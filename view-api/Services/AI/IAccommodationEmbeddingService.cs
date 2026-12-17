namespace StarlingHome.Api.Services.AI;

public sealed record AccommodationEmbeddingIndexResult(
    int Processed,
    int Succeeded,
    int Failed,
    int BatchSize,
    int RoomTypesProcessed,
    int RoomTypesSucceeded,
    int RoomTypesFailed);

public interface IAccommodationEmbeddingService
{
    Task<AccommodationEmbeddingIndexResult> IndexMissingAsync(
        int? batchSize = null,
        CancellationToken cancellationToken = default);
}
