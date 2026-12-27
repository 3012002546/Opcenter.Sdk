using System.Diagnostics;
using System.Text.Json;

namespace Opcenter.Sdk;

public sealed partial class OpcenterODataClient
{
    /// <summary>
    /// Fetches and parses the App's OData V4 metadata using the normal authenticated GET path.
    /// </summary>
    public async Task<OpcenterMetadata> GetMetadataAsync(string app, CancellationToken cancellationToken = default)
    {
        ODataRoute.ValidateSegment(app, nameof(app));
        using var response = await GetAsync(BuildReadAddress(app, "$metadata", null), cancellationToken)
            .ConfigureAwait(false);
        using var stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        cancellationToken.ThrowIfCancellationRequested();
        return OpcenterMetadataParser.Parse(app, stream);
    }

    /// <summary>
    /// Checks authentication, retrieves fresh metadata and optionally reads one page with $top=1.
    /// Does not return records or follow continuation links.
    /// </summary>
    public async Task<OpcenterConnectionResult> CheckConnectionAsync(string app, string? entity = null,
        CancellationToken cancellationToken = default)
    {
        ODataRoute.ValidateSegment(app, nameof(app));
        if (entity != null) ODataRoute.ValidateSegment(entity, nameof(entity));
        cancellationToken.ThrowIfCancellationRequested();
        var total = Stopwatch.StartNew();
        var step = Stopwatch.StartNew();
        OpcenterCheckStep? auth = null, metadata = null, query = null;

        OpcenterConnectionResult Report(OpcenterFailure? failure) =>
            new(failure == null, app, entity, DateTimeOffset.UtcNow, total.ElapsedMilliseconds,
                auth, metadata, query, failure);

        try
        {
            if (_tokenProvider != null)
            {
                await _tokenProvider.GetTokenAsync(cancellationToken).ConfigureAwait(false);
                auth = new(true, step.ElapsedMilliseconds);
                step.Restart();
            }
            var schema = await GetMetadataAsync(app, cancellationToken).ConfigureAwait(false);
            metadata = new(true, step.ElapsedMilliseconds, EntityCount: schema.EntitySets.Count);
            if (entity == null) return Report(null);
            step.Restart();
            if (schema.GetEntity(entity) == null)
            {
                query = new(false, step.ElapsedMilliseconds);
                return Report(new(OpcenterErrorCategory.NotFound, null, "元数据中未找到该实体集合", "请核对发布名称和 App。"));
            }
            var page = await QueryAsync<JsonElement>(app, entity, "$top=1", cancellationToken).ConfigureAwait(false);
            if (!page.Succeeded || page.Value == null || page.Value.Count > 1 ||
                page.Value.Any(row => row.ValueKind != JsonValueKind.Object))
                throw new InvalidDataException("Invalid OData probe response.");
            query = new(true, step.ElapsedMilliseconds, ReturnedCount: page.Value.Count);
            return Report(null);
        }
        catch (Exception ex) when (ex is HttpRequestException or InvalidDataException or JsonException
                                   or OperationCanceledException or TimeoutException or InvalidOperationException)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var failed = new OpcenterCheckStep(false, step.ElapsedMilliseconds);
            if (auth == null && _tokenProvider != null) auth = failed;
            else if (metadata == null) metadata = failed;
            else query = failed;
            return Report(OpcenterFailure.FromException(ex, readOnly: true));
        }
    }
}
