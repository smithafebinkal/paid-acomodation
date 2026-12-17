using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Pgvector;
using Pgvector.EntityFrameworkCore;
using StarlingHome.Api.Data;

namespace StarlingHome.Api.Services.AI;

public sealed class AccommodationSearchService(
    AppDbContext db,
    IEmbeddingService embeddingService,
    IOptions<AccommodationSearchOptions> options,
    ILogger<AccommodationSearchService> logger) : IAccommodationSearchService
{
    private readonly AccommodationSearchOptions _options = options.Value;

    public async Task<IReadOnlyCollection<AccommodationSearchResultDto>> SearchAsync(
        string query,
        AccommodationSearchFilters filters,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            throw new ArgumentException("Search query must not be empty.", nameof(query));
        }

        if (filters.CheckIn.HasValue != filters.CheckOut.HasValue ||
            (filters.CheckIn.HasValue &&
             filters.CheckOut.HasValue &&
             filters.CheckOut.Value <= filters.CheckIn.Value))
        {
            throw new ArgumentException("Check-in and check-out must both be provided and check-out must follow check-in.");
        }

        if (filters.MinimumBudget.HasValue && filters.MaximumBudget.HasValue &&
            filters.MaximumBudget.Value < filters.MinimumBudget.Value)
        {
            throw new ArgumentException("Maximum budget must not be less than minimum budget.");
        }

        var defaultCount = _options.DefaultResultCount > 0 ? _options.DefaultResultCount : 5;
        var maximumCount = _options.MaximumResultCount > 0 ? _options.MaximumResultCount : 50;
        var count = filters.ResultCount ?? defaultCount;
        if (count < 1 || count > maximumCount)
        {
            throw new ArgumentOutOfRangeException(
                nameof(filters),
                $"Result count must be between 1 and {maximumCount}.");
        }

        float[] values;
        try
        {
            values = await embeddingService.EmbedAsync(
                query,
                EmbeddingTaskType.RetrievalQuery,
                cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError("Accommodation query embedding failed: {ErrorType}", ex.GetType().Name);
            throw;
        }

        if (values.Length != 768)
        {
            throw new InvalidOperationException(
                $"Embedding returned {values.Length} values; expected 768.");
        }

        var queryEmbedding = new Vector(values);
        var accommodations = db.Accommodations
            .AsNoTracking()
            .Where(x => x.IsPublished && x.Embedding != null);

        if (!string.IsNullOrWhiteSpace(filters.Location))
        {
            var location = filters.Location.Trim();
            accommodations = accommodations.Where(x => x.Location == location);
        }

        if (!string.IsNullOrWhiteSpace(filters.RoomType))
        {
            var roomType = filters.RoomType.Trim();
            accommodations = accommodations.Where(x =>
                x.RoomTypes.Any(r => r.IsActive && r.Name == roomType));
        }

        if (filters.MinimumBudget.HasValue || filters.MaximumBudget.HasValue)
        {
            accommodations = accommodations.Where(x => x.RoomTypes.Any(r =>
                r.IsActive &&
                (!filters.MinimumBudget.HasValue || r.MonthlyRent >= filters.MinimumBudget.Value) &&
                (!filters.MaximumBudget.HasValue || r.MonthlyRent <= filters.MaximumBudget.Value)));
        }

        if (filters.CheckIn.HasValue)
        {
            var checkIn = filters.CheckIn.Value;
            var checkOut = filters.CheckOut!.Value;
            accommodations = accommodations.Where(x => x.RoomTypes.Any(r =>
                r.IsActive &&
                r.TotalCapacity > (db.Bookings
                    .Where(b =>
                        b.RoomTypeId == r.Id &&
                        (b.Status == "Pending" || b.Status == "Confirmed" || b.Status == "CheckedIn") &&
                        b.CheckIn < checkOut &&
                        b.CheckOut > checkIn)
                    .Sum(b => (int?)b.Quantity) ?? 0)));
        }

        var ranked = accommodations
            .Select(x => new
            {
                Accommodation = x,
                Distance = x.Embedding!.CosineDistance(queryEmbedding)
            })
            .OrderBy(x => x.Distance)
            .Take(count);

        var projected = await ranked
            .Select(x => new
            {
                x.Accommodation.Id,
                x.Accommodation.Name,
                x.Accommodation.Slug,
                x.Accommodation.Description,
                x.Accommodation.Address,
                x.Accommodation.Location,
                x.Accommodation.MonthlyFrom,
                x.Distance,
                RoomTypes = x.Accommodation.RoomTypes
                    .Where(r => r.IsActive)
                    .Select(r => new AccommodationSearchRoomDto(
                        r.Id,
                        r.Name,
                        r.Description,
                        r.MonthlyRent,
                        r.TotalCapacity,
                        r.IsActive))
                    .ToList()
            })
            .ToListAsync(cancellationToken);

        return projected
            .Select(x => new AccommodationSearchResultDto(
                x.Id,
                x.Name,
                x.Slug,
                x.Description,
                x.Address,
                x.Location,
                x.MonthlyFrom,
                x.Distance,
                1d - x.Distance,
                x.RoomTypes))
            .ToList();
    }
}
