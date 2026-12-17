using System.Text;
using Microsoft.EntityFrameworkCore;
using StarlingHome.Api.Data;
using StarlingHome.Api.Models;
using StarlingHome.Api.Services.AI;

namespace StarlingHome.Api.Services;

public sealed class EnquiryReplyAgent(
    AppDbContext db,
    IEmailDraftGenerator draftGenerator)
{
    public async Task<EmailDraft> GenerateReplyAsync(
        StarlingHome.Api.Models.Enquiry enquiry,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(enquiry);

        var accommodations = await db.Accommodations
            .AsNoTracking()
            .Where(x => x.IsPublished)
            .Select(x => new
            {
                x.Name,
                x.Description,
                x.Location,
                RoomTypes = x.RoomTypes
                    .Where(room => room.IsActive)
                    .Select(room => new { room.Name, room.Description })
                    .ToList()
            })
            .ToListAsync(ct);
        var knowledgeDocuments = await db.KnowledgeDocuments
            .AsNoTracking()
            .OrderBy(x => x.Category)
            .ThenBy(x => x.Title)
            .Select(x => new { x.Title, x.Category, x.Content })
            .ToListAsync(ct);
        var propertyInformation = new StringBuilder();

        foreach (var accommodation in accommodations)
        {
            propertyInformation.AppendLine($"Property: {accommodation.Name}");
            propertyInformation.AppendLine($"Location: {accommodation.Location}");
            propertyInformation.AppendLine($"Description: {accommodation.Description}");
            foreach (var roomType in accommodation.RoomTypes)
            {
                propertyInformation.AppendLine(
                    $"Room type ({roomType.Name}): {roomType.Description}");
            }
        }

        foreach (var document in knowledgeDocuments)
        {
            propertyInformation.AppendLine(
                $"{document.Category} - {document.Title}: {document.Content}");
        }

        var context = new EnquiryReplyContext(
            enquiry.Id,
            enquiry.GuestName,
            enquiry.Email,
            enquiry.RoomTypeInterest,
            enquiry.BudgetRange,
            enquiry.Requirements,
            enquiry.Status,
            propertyInformation.ToString());

        return await draftGenerator.GenerateAsync(context, ct);
    }
}
