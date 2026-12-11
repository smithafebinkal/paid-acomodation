using StarlingHome.Api.Data;
using StarlingHome.Api.Services.AI;

namespace StarlingHome.Api.Services.Enquiry;

public sealed class EnquiryProcessor(
    AppDbContext db,
    IEnquiryUnderstandingAgent understandingAgent) : IEnquiryProcessor
{
    public async Task ProcessAsync(Models.Enquiry enquiry, CancellationToken ct = default)
    {
        var understood = await understandingAgent.UnderstandAsync(enquiry.Requirements, ct);
        var changed = false;

        if (string.IsNullOrWhiteSpace(enquiry.RoomTypeInterest) && !string.IsNullOrWhiteSpace(understood.RoomType))
        {
            enquiry.RoomTypeInterest = understood.RoomType;
            changed = true;
        }

        if (string.IsNullOrWhiteSpace(enquiry.BudgetRange) && understood.Budget.HasValue)
        {
            enquiry.BudgetRange = $"₹{understood.Budget.Value:N0}";
            changed = true;
        }

        if (changed)
        {
            await db.SaveChangesAsync(ct);
        }
    }
}
