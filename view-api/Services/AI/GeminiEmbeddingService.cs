using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using StarlingHome.Api.Configuration;
using StarlingHome.Api.Services;

namespace StarlingHome.Api.Services.AI;

public sealed class GeminiEmbeddingService(
    HttpClient httpClient,
    IOptions<GeminiOptions> options) : IEmbeddingService
{
    private const string EmbeddingModel = "gemini-embedding-001";
    private const int OutputDimensionality = 768;
    private readonly GeminiOptions _options = options.Value;

    public async Task<float[]> EmbedAsync(
        string text,
        EmbeddingTaskType taskType,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentException("Embedding text must not be empty.", nameof(text));
        }

        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            throw new GeminiApiException("Gemini API key is not configured.");
        }

        var timeoutSeconds = _options.TimeoutSeconds > 0 ? _options.TimeoutSeconds : 60;

        var taskTypeName = taskType switch
        {
            EmbeddingTaskType.RetrievalDocument => "RETRIEVAL_DOCUMENT",
            EmbeddingTaskType.RetrievalQuery => "RETRIEVAL_QUERY",
            _ => throw new ArgumentOutOfRangeException(nameof(taskType), taskType, "Unsupported embedding task type.")
        };

        var url =
            $"https://generativelanguage.googleapis.com/v1beta/models/{Uri.EscapeDataString(EmbeddingModel)}:embedContent" +
            $"?key={Uri.EscapeDataString(_options.ApiKey)}";
        var body = new
        {
            model = $"models/{EmbeddingModel}",
            content = new
            {
                parts = new[] { new { text } }
            },
            taskType = taskTypeName,
            outputDimensionality = OutputDimensionality
        };

        try
        {
            using var response = await httpClient.PostAsJsonAsync(url, body, cancellationToken);
            var responseText = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                var errorDetail = ParseError(responseText);
                throw new GeminiApiException(
                    $"Gemini embedding returned {(int)response.StatusCode} ({response.ReasonPhrase})." +
                    (string.IsNullOrWhiteSpace(errorDetail) ? string.Empty : $" {errorDetail}"),
                    (int)response.StatusCode);
            }

            return ParseEmbedding(responseText);
        }
        catch (OperationCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new GeminiApiException(
                $"Gemini embedding request timed out after {timeoutSeconds} seconds.",
                innerException: ex);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (HttpRequestException ex)
        {
            throw new GeminiApiException("Unable to reach the Gemini embedding service.", innerException: ex);
        }
    }

    private static string? ParseError(string responseText)
    {
        try
        {
            using var document = JsonDocument.Parse(responseText);
            if (document.RootElement.TryGetProperty("error", out var error) &&
                error.TryGetProperty("message", out var message))
            {
                return message.GetString();
            }
        }
        catch (JsonException)
        {
        }

        return null;
    }

    private static float[] ParseEmbedding(string responseText)
    {
        try
        {
            using var document = JsonDocument.Parse(responseText);
            if (!document.RootElement.TryGetProperty("embedding", out var embeddingElement) ||
                !embeddingElement.TryGetProperty("values", out var valuesElement) ||
                valuesElement.ValueKind != JsonValueKind.Array)
            {
                throw new GeminiApiException("Gemini embedding response did not contain embedding values.");
            }

            var values = valuesElement
                .EnumerateArray()
                .Select(value => value.GetSingle())
                .ToArray();

            if (values.Length != OutputDimensionality)
            {
                throw new GeminiApiException(
                    $"Gemini embedding response contained {values.Length.ToString(CultureInfo.InvariantCulture)} values; expected {OutputDimensionality}.");
            }

            return values;
        }
        catch (GeminiApiException)
        {
            throw;
        }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException or FormatException)
        {
            throw new GeminiApiException("Gemini embedding response was invalid.", innerException: ex);
        }
    }
}
