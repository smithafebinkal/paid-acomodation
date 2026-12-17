namespace StarlingHome.Api.Services.AI;

public sealed record EmailDraft(string Subject, string Body);

public interface IEmailDraftGenerator
{
    Task<EmailDraft> GenerateAsync(
        EnquiryReplyContext context,
        CancellationToken ct = default);
}

public sealed record EnquiryReplyContext(
    Guid EnquiryId,
    string GuestName,
    string GuestEmail,
    string? RoomTypeInterest,
    string? BudgetRange,
    string Requirements,
    string Status,
    string PropertyInformation);
