using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Pgvector;
using StarlingHome.Api.Data;
using StarlingHome.Api.Models;

namespace StarlingHome.Api.Services.AI;

public sealed class AccommodationEmbeddingService(
    AppDbContext db,
    IEmbeddingService embeddingService,
    IOptions<AccommodationEmbeddingOptions> options,
    ILogger<AccommodationEmbeddingService> logger) : IAccommodationEmbeddingService
{
    private readonly AccommodationEmbeddingOptions _options = options.Value;

    public async Task<AccommodationEmbeddingIndexResult> IndexMissingAsync(
        int? batchSize = null,
        CancellationToken cancellationToken = default)
    {
        var configuredBatchSize = batchSize ?? _options.BatchSize;
        if (configuredBatchSize is < 1 or > 500)
        {
            throw new ArgumentOutOfRangeException(
                nameof(batchSize),
                "Batch size must be between 1 and 500.");
        }

        var amenities = await db.KnowledgeDocuments
            .AsNoTracking()
            .Where(x =>
                x.Category.ToLower() == "facilities" ||
                x.Title.ToLower() == "amenities")
            .Select(x => x.Content)
            .ToListAsync(cancellationToken);

        var processed = 0;
        var succeeded = 0;
        var failed = 0;

        while (true)
        {
            var accommodations = await db.Accommodations
                .Include(x => x.RoomTypes)
                .Where(x => x.Embedding == null || !x.IsPublished)
                .OrderBy(x => x.Id)
                .Take(configuredBatchSize)
                .ToListAsync(cancellationToken);

            if (accommodations.Count == 0)
            {
                break;
            }

            var embeddingsInBatch = 0;
            foreach (var accommodation in accommodations)
            {
                processed++;
                try
                {
                    var text = BuildDescription(accommodation, amenities);
                    var values = await embeddingService.EmbedAsync(
                        text,
                        EmbeddingTaskType.RetrievalDocument,
                        cancellationToken);

                    if (values.Length != 768)
                    {
                        throw new InvalidOperationException(
                            $"Embedding returned {values.Length} values; expected 768.");
                    }

                    accommodation.Embedding = new Vector(values);
                    embeddingsInBatch++;
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    failed++;
                    logger.LogError(
                        "Accommodation embedding failed for accommodation {AccommodationId}: {ErrorType}",
                        accommodation.Id,
                        ex.GetType().Name);
                }
            }

            if (embeddingsInBatch == 0)
            {
                break;
            }

            try
            {
                await db.SaveChangesAsync(cancellationToken);
                succeeded += embeddingsInBatch;
                foreach (var accommodation in accommodations.Where(x => x.Embedding != null))
                {
                    logger.LogInformation(
                        "Accommodation embedding indexed for accommodation {AccommodationId}.",
                        accommodation.Id);
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                failed += embeddingsInBatch;
                logger.LogError(
                    "Failed to save accommodation embedding batch: {ErrorType}",
                    ex.GetType().Name);
                foreach (var accommodation in accommodations)
                {
                    accommodation.Embedding = null;
                }
                break;
            }
        }

        return new AccommodationEmbeddingIndexResult(
            processed,
            succeeded,
            failed,
            configuredBatchSize);
    }

    private static string BuildDescription(
        Accommodation accommodation,
        IReadOnlyCollection<string> amenities)
    {
        var roomTypes = accommodation.RoomTypes.Count == 0
            ? "No room types listed."
            : string.Join(" | ", accommodation.RoomTypes
                .Where(x => x.IsActive)
                .Select(x =>
                    $"{x.Name}: {x.Description}; monthly rent {x.MonthlyRent:0.##}; capacity {x.TotalCapacity}"));

        var amenitiesText = amenities.Count == 0
            ? "No amenities listed."
            : string.Join(" | ", amenities.Where(x => !string.IsNullOrWhiteSpace(x)));

        return string.Join(
            Environment.NewLine,
            $"Name: {accommodation.Name}",
            $"Location: {accommodation.Location}",
            $"Address: {accommodation.Address}",
            $"Description: {accommodation.Description}",
            $"Monthly from: {accommodation.MonthlyFrom:0.##}",
            $"Room types: {roomTypes}",
            $"Amenities: {amenitiesText}",
            $"Published: {accommodation.IsPublished}");
    }
}
