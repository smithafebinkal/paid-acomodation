using StarlingHome.Api.Models;
using StarlingHome.Api.Services.AI;

namespace StarlingHome.Api.Services;

public sealed class EnquiryReplyAgent(IEmailDraftGenerator draftGenerator)
{
    public Task<EmailDraft> GenerateReplyAsync(
        StarlingHome.Api.Models.Enquiry enquiry,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(enquiry);

        var context = new EnquiryReplyContext(
            enquiry.Id,
            enquiry.GuestName,
            enquiry.Email,
            enquiry.RoomTypeInterest,
            enquiry.BudgetRange,
            enquiry.Requirements,
            enquiry.Status);

        return draftGenerator.GenerateAsync(context, ct);
    }
}
