using Nest;
using Microsoft.Extensions.Logging;

namespace BuildingBlocks.Search;

/// <summary>
/// Elasticsearch service wrapper
/// </summary>
public interface IElasticsearchService
{
    Task<bool> IndexDocumentAsync<T>(T document, string indexName, CancellationToken cancellationToken = default) where T : class;
    Task<bool> UpdateDocumentAsync<T>(string id, T document, string indexName, CancellationToken cancellationToken = default) where T : class;
    Task<bool> DeleteDocumentAsync(string id, string indexName, CancellationToken cancellationToken = default);
    Task<ISearchResponse<T>> SearchAsync<T>(Func<SearchDescriptor<T>, ISearchRequest> selector, CancellationToken cancellationToken = default) where T : class;
    Task<bool> IndexExistsAsync(string indexName, CancellationToken cancellationToken = default);
    Task<bool> CreateIndexAsync<T>(string indexName, CancellationToken cancellationToken = default) where T : class;
}

public class ElasticsearchService : IElasticsearchService
{
    private readonly IElasticClient _client;
    private readonly ILogger<ElasticsearchService> _logger;

    public ElasticsearchService(IElasticClient client, ILogger<ElasticsearchService> logger)
    {
        _client = client;
        _logger = logger;
    }

    public async Task<bool> IndexDocumentAsync<T>(
        T document,
        string indexName,
        CancellationToken cancellationToken = default) where T : class
    {
        try
        {
            var response = await _client.IndexAsync(document, idx => idx.Index(indexName), cancellationToken);
            
            if (!response.IsValid)
            {
                _logger.LogError("Failed to index document: {Error}", response.DebugInformation);
                return false;
            }

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error indexing document to {IndexName}", indexName);
            return false;
        }
    }

    public async Task<bool> UpdateDocumentAsync<T>(
        string id,
        T document,
        string indexName,
        CancellationToken cancellationToken = default) where T : class
    {
        try
        {
            var response = await _client.UpdateAsync<T>(id, u => u
                .Index(indexName)
                .Doc(document), cancellationToken);

            if (!response.IsValid)
            {
                _logger.LogError("Failed to update document: {Error}", response.DebugInformation);
                return false;
            }

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating document {Id} in {IndexName}", id, indexName);
            return false;
        }
    }

    public async Task<bool> DeleteDocumentAsync(
        string id,
        string indexName,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _client.DeleteAsync<object>(id, d => d.Index(indexName), cancellationToken);
            
            if (!response.IsValid)
            {
                _logger.LogError("Failed to delete document: {Error}", response.DebugInformation);
                return false;
            }

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting document {Id} from {IndexName}", id, indexName);
            return false;
        }
    }

    public async Task<ISearchResponse<T>> SearchAsync<T>(
        Func<SearchDescriptor<T>, ISearchRequest> selector,
        CancellationToken cancellationToken = default) where T : class
    {
        return await _client.SearchAsync(selector, cancellationToken);
    }

    public async Task<bool> IndexExistsAsync(string indexName, CancellationToken cancellationToken = default)
    {
        var response = await _client.Indices.ExistsAsync(indexName, ct: cancellationToken);
        return response.Exists;
    }

    public async Task<bool> CreateIndexAsync<T>(string indexName, CancellationToken cancellationToken = default) where T : class
    {
        try
        {
            var response = await _client.Indices.CreateAsync(indexName, c => c
                .Map<T>(m => m.AutoMap()), cancellationToken);

            if (!response.IsValid)
            {
                _logger.LogError("Failed to create index: {Error}", response.DebugInformation);
                return false;
            }

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating index {IndexName}", indexName);
            return false;
        }
    }
}

/// <summary>
/// Elasticsearch index names
/// </summary>
public static class ElasticsearchIndices
{
    public const string Users = "users";
    public const string Menus = "menus";
    public const string Logs = "logs";
}
