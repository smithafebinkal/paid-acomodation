namespace StarlingHome.Api.Services.Enquiry;

public sealed record RoomAvailability(
    Guid RoomTypeId,
    string Name,
    decimal MonthlyRent,
    int TotalCapacity,
    int Reserved,
    int Available);

public interface IRoomAvailabilityService
{
    Task<RoomAvailability?> GetAsync(
        Guid roomTypeId,
        DateOnly checkIn,
        DateOnly checkOut,
        CancellationToken ct = default);
}
