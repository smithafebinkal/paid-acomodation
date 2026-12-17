namespace StarlingHome.Api.Services.AI;

public enum EmbeddingTaskType
{
    RetrievalDocument,
    RetrievalQuery
}

public interface IEmbeddingService
{
    Task<float[]> EmbedAsync(
        string text,
        EmbeddingTaskType taskType,
        CancellationToken cancellationToken = default);
}
