namespace StarlingHome.Api.Services.AI;

public sealed record AccommodationSearchFilters(
    string? Location,
    string? RoomType,
    decimal? MinimumBudget,
    decimal? MaximumBudget,
    DateOnly? CheckIn,
    DateOnly? CheckOut,
    int? ResultCount = null);

public sealed record AccommodationSearchRoomDto(
    Guid Id,
    string Name,
    string Description,
    decimal MonthlyRent,
    int TotalCapacity,
    bool IsActive);

public sealed record AccommodationSearchResultDto(
    Guid Id,
    string Name,
    string Slug,
    string Description,
    string Address,
    string Location,
    decimal MonthlyFrom,
    double CosineDistance,
    double Similarity,
    IReadOnlyCollection<AccommodationSearchRoomDto> RoomTypes);

public interface IAccommodationSearchService
{
    Task<IReadOnlyCollection<AccommodationSearchResultDto>> SearchAsync(
        string query,
        AccommodationSearchFilters filters,
        CancellationToken cancellationToken = default);
}
