using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace StarlingHome.Api.Services.AI;

public sealed class EnquiryUnderstandingAgent(HttpClient http, IConfiguration configuration)
    : IEnquiryUnderstandingAgent
{
    public async Task<UnderstandingResult> UnderstandAsync(string message, CancellationToken ct = default)
    {
        var key = configuration["Gemini:ApiKey"];
        var model = configuration["Gemini:Model"] ?? "gemini-2.5-flash";
        if (string.IsNullOrWhiteSpace(key))
        {
            return Fallback(message);
        }

        var prompt = "Extract accommodation enquiry fields. Return ONLY JSON with location (string|null), roomType (string|null), durationMonths (integer|null), budget (number|null), amenities (string array). Do not invent values. User message: " + message;
        var body = new
        {
            contents = new[] { new { parts = new[] { new { text = prompt } } } },
            generationConfig = new { temperature = 0.1, responseMimeType = "application/json" }
        };
        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={Uri.EscapeDataString(key)}";

        using var response = await http.PostAsJsonAsync(url, body, ct);
        if (!response.IsSuccessStatusCode)
        {
            return Fallback(message);
        }

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
        var text = document.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString();
        if (string.IsNullOrWhiteSpace(text))
        {
            return Fallback(message);
        }

        try
        {
            using var parsed = JsonDocument.Parse(text);
            var root = parsed.RootElement;
            string? ReadString(string name) =>
                root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
                    ? value.GetString()
                    : null;
            int? duration = root.TryGetProperty("durationMonths", out var durationElement)
                && durationElement.ValueKind == JsonValueKind.Number
                && durationElement.TryGetInt32(out var months)
                    ? months
                    : null;
            decimal? budget = root.TryGetProperty("budget", out var budgetElement)
                && budgetElement.ValueKind == JsonValueKind.Number
                && budgetElement.TryGetDecimal(out var amount)
                    ? amount
                    : null;
            var amenities = root.TryGetProperty("amenities", out var amenitiesElement)
                && amenitiesElement.ValueKind == JsonValueKind.Array
                    ? amenitiesElement.EnumerateArray()
                        .Where(x => x.ValueKind == JsonValueKind.String)
                        .Select(x => x.GetString()!)
                        .ToList()
                    : [];

            return new UnderstandingResult(
                ReadString("location"),
                ReadString("roomType"),
                duration,
                budget,
                amenities,
                message,
                true);
        }
        catch (JsonException)
        {
            return Fallback(message);
        }
    }

    private static UnderstandingResult Fallback(string message)
    {
        var normalized = message.ToLowerInvariant();
        string? room = normalized.Contains("twin") || normalized.Contains("sharing")
            ? "Twin Sharing"
            : normalized.Contains("deluxe")
                ? "Deluxe Single"
                : normalized.Contains("single")
                    ? "Single Study"
                    : null;
        var budgetMatch = Regex.Match(message, @"(?:under|below|budget(?:\s+of)?|₹)\s*([0-9,]+)", RegexOptions.IgnoreCase);
        decimal? budget = budgetMatch.Success
            && decimal.TryParse(budgetMatch.Groups[1].Value.Replace(",", ""), out var value)
                ? value
                : null;
        var durationMatch = Regex.Match(normalized, @"(\d+)\s*months?");
        int? duration = durationMatch.Success
            && int.TryParse(durationMatch.Groups[1].Value, out var months)
                ? months
                : null;
        var location = normalized.Contains("kochi") || normalized.Contains("kakkanad")
            ? "Kochi / Kakkanad"
            : null;

        return new UnderstandingResult(location, room, duration, budget, [], message, false);
    }
}
