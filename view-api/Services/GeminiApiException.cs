namespace StarlingHome.Api.Services;

public sealed class GeminiApiException : Exception
{
    public GeminiApiException(string message, int? statusCode = null, Exception? innerException = null)
        : base(message, innerException)
    {
        StatusCode = statusCode;
    }

    public int? StatusCode { get; }
}
