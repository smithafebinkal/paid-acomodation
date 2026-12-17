using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using StarlingHome.Api.Configuration;

namespace StarlingHome.Api.Services.AI;

public sealed class GeminiEmailDraftGenerator(
    HttpClient http,
    IOptions<GeminiOptions> options) : IEmailDraftGenerator
{
    private readonly GeminiOptions _options = options.Value;

    public async Task<EmailDraft> GenerateAsync(
        EnquiryReplyContext context,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            throw new GeminiApiException("Gemini API key is not configured.");
        }

        var prompt = $$"""
            Write a polite, concise accommodation enquiry reply for {{context.GuestName}}.
            Return only JSON with "subject" and "body" string properties.
            Do not invent availability, prices, or dates.
            Answer the guest's questions using only the property information below.
            Distinguish room-specific features from shared facilities. If the information
            does not answer a question, say that the team can confirm it; do not guess.

            Guest email: {{context.GuestEmail}}
            Room interest: {{context.RoomTypeInterest ?? "Not specified"}}
            Budget: {{context.BudgetRange ?? "Not specified"}}
            Requirements: {{context.Requirements}}
            Current enquiry status: {{context.Status}}

            Property information:
            {{(string.IsNullOrWhiteSpace(context.PropertyInformation) ? "No property information is available." : context.PropertyInformation)}}
            """;
        var body = new
        {
            contents = new[] { new { parts = new[] { new { text = prompt } } } },
            generationConfig = new { temperature = 0.2, responseMimeType = "application/json" }
        };
        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{Uri.EscapeDataString(_options.Model)}:generateContent?key={Uri.EscapeDataString(_options.ApiKey)}";

        using var response = await http.PostAsJsonAsync(url, body, ct);
        var responseText = await response.Content.ReadAsStringAsync(ct);
        if (!response.IsSuccessStatusCode)
        {
            throw new GeminiApiException(
                $"Gemini returned {(int)response.StatusCode} ({response.ReasonPhrase}).",
                (int)response.StatusCode);
        }

        try
        {
            using var document = JsonDocument.Parse(responseText);
            var text = document.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();
            if (string.IsNullOrWhiteSpace(text))
            {
                throw new GeminiApiException("Gemini returned an empty draft.");
            }

            using var draftDocument = JsonDocument.Parse(text);
            var root = draftDocument.RootElement;
            var subject = root.TryGetProperty("subject", out var subjectElement)
                && subjectElement.ValueKind == JsonValueKind.String
                    ? subjectElement.GetString()
                    : null;
            var replyBody = root.TryGetProperty("body", out var bodyElement)
                && bodyElement.ValueKind == JsonValueKind.String
                    ? bodyElement.GetString()
                    : null;
            if (string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(replyBody))
            {
                throw new GeminiApiException("Gemini returned an invalid draft format.");
            }

            return new EmailDraft(subject, replyBody);
        }
        catch (GeminiApiException)
        {
            throw;
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or IndexOutOfRangeException)
        {
            throw new GeminiApiException("Gemini returned an unexpected response.", innerException: ex);
        }
    }
}
