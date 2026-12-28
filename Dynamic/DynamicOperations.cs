using System.Text.Json;

namespace Opcenter.Sdk;

public static partial class OpcenterSdk
{
    /// <summary>
    /// Creates a dynamic query without contacting the service.
    /// </summary>
    public static DynamicEntityQuery<OpcenterRecord> Queryable(string app, string entitySet) =>
        GetClient().Queryable(app, entitySet);

    /// <summary>
    /// Validates and invokes one command. Never retries a business POST.
    /// </summary>
    public static Task<DynamicCommandResult> CallCommandAsync(string app, string name, object args,
        CancellationToken cancellationToken = default) =>
        GetClient().CallCommandAsync(app, name, args, cancellationToken);

    /// <summary>
    /// Reads one page from the specified function import.
    /// </summary>
    public static Task<OpcenterReadResult<OpcenterRecord>> CallReadingFunctionAsync(string app, string name,
        object args, string? query = null, CancellationToken cancellationToken = default) =>
        GetClient().CallReadingFunctionAsync(app, name, args, query, cancellationToken);
}

public sealed partial class OpcenterODataClient
{
    /// <summary>
    /// Creates a query bound to this connection.
    /// </summary>
    public DynamicEntityQuery<OpcenterRecord> Queryable(string app, string entitySet)
    {
        ODataRoute.ValidateSegment(app, nameof(app));
        ODataRoute.ValidateSegment(entitySet, nameof(entitySet));
        return new(this, app, entitySet, row => row);
    }

    /// <summary>
    /// Uses the current App contract to validate input, then posts exactly one command.
    /// </summary>
    public async Task<DynamicCommandResult> CallCommandAsync(string app, string name, object args,
        CancellationToken cancellationToken = default)
    {
        var command = await ResolveAsync(app, name, ContractKind.Command, cancellationToken).ConfigureAwait(false);
        object input = command.Validate(args);
        return await SendCommandAsync(app, name, input, payload => new DynamicCommandResult(payload.Clone()),
            cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Uses the published alias and returns dynamic records with OData paging metadata.
    /// </summary>
    public async Task<OpcenterReadResult<OpcenterRecord>> CallReadingFunctionAsync(string app, string name,
        object args, string? query = null, CancellationToken cancellationToken = default)
    {
        var function = await ResolveAsync(app, name, ContractKind.ReadingFunction, cancellationToken).ConfigureAwait(false);
        var result = await QueryReadingFunctionAsync<object, JsonElement>(
            app, name, function.Validate(args), query, cancellationToken).ConfigureAwait(false);
        return new OpcenterReadResult<OpcenterRecord>
        {
            Context = result.Context, Count = result.Count, Error = result.Error, NextLink = result.NextLink,
            Value = result.Value?.Select(x => new OpcenterRecord(x)).ToList()
        };
    }
}
