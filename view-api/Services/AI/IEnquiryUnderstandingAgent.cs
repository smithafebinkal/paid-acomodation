namespace StarlingHome.Api.Services.AI;

public sealed record UnderstandingResult(
    string? Location,
    string? RoomType,
    int? DurationMonths,
    decimal? Budget,
    List<string> Amenities,
    string OriginalMessage,
    bool AiConfigured);

public interface IEnquiryUnderstandingAgent
{
    Task<UnderstandingResult> UnderstandAsync(string message, CancellationToken ct = default);
}
