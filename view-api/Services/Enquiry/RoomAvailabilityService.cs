using Microsoft.EntityFrameworkCore;
using StarlingHome.Api.Data;

namespace StarlingHome.Api.Services.Enquiry;

public sealed class RoomAvailabilityService(AppDbContext db) : IRoomAvailabilityService
{
    public async Task<RoomAvailability?> GetAsync(
        Guid roomTypeId,
        DateOnly checkIn,
        DateOnly checkOut,
        CancellationToken ct = default)
    {
        var room = await db.RoomTypes
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == roomTypeId && r.IsActive, ct);
        if (room is null)
        {
            return null;
        }

        var reserved = await db.Bookings
            .Where(b => b.RoomTypeId == roomTypeId
                && (b.Status == "Pending" || b.Status == "Confirmed" || b.Status == "CheckedIn")
                && b.CheckIn < checkOut
                && b.CheckOut > checkIn)
            .SumAsync(b => (int?)b.Quantity, ct) ?? 0;

        return new RoomAvailability(
            room.Id,
            room.Name,
            room.MonthlyRent,
            room.TotalCapacity,
            reserved,
            Math.Max(0, room.TotalCapacity - reserved));
    }
}
