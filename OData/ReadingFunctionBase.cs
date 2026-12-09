using System.Linq.Expressions;
using System.Reflection;

namespace Opcenter.Sdk;

/// <summary>
/// Calls an Opcenter Reading Function using the configured OData connection.
/// </summary>
/// <typeparam name="TFunction">
/// The type whose class name and App attribute identify the published function.
/// </typeparam>
/// <typeparam name="TRequest">
/// The input parameters accepted by the function.
/// </typeparam>
/// <typeparam name="TResponse">
/// The type of each record returned in the function result.
/// </typeparam>
public abstract class ReadingFunctionBase<TFunction, TRequest, TResponse>
    where TFunction : ReadingFunctionBase<TFunction, TRequest, TResponse>
    where TRequest : class
{
    private static readonly string? App = typeof(TFunction).GetCustomAttribute<OpcenterAppAttribute>()?.Name;

    /// <summary>
    /// Reads the first page of results from the published function.
    /// </summary>
    /// <param name="request">
    /// The function parameters serialized to the OData parameter alias.
    /// </param>
    /// <param name="query">
    /// Optional OData query options applied to the returned records, with any required URL encoding.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancels the HTTP request and response read.
    /// </param>
    public static Task<OpcenterReadResult<TResponse>> QueryAsync(
        TRequest request,
        string? query = null,
        CancellationToken cancellationToken = default)
    {
        return QueryCoreAsync(request, query, cancellationToken);
    }

    /// <summary>
    /// Reads the first page using parameters matched against the published request fields.
    /// </summary>
    /// <param name="parameters">
    /// An anonymous object with property names matching the Opcenter input fields, ignoring case.
    /// </param>
    /// <param name="query">
    /// Optional OData query options applied to the returned records, with any required URL encoding.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancels the HTTP request and response read.
    /// </param>
    public static Task<OpcenterReadResult<TResponse>> QueryAsync(
        object parameters,
        string? query = null,
        CancellationToken cancellationToken = default)
    {
        if (parameters is TRequest request)
        {
            return QueryAsync(request, query, cancellationToken);
        }

        var values = RequestParameterBinder<TRequest>.BindReadingFunction(parameters);
        return QueryCoreAsync(values, query, cancellationToken);
    }

    /// <summary>
    /// Reads the first page using a dictionary of OData query options.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an anonymous object containing the function parameters.
    /// </param>
    /// <param name="options">
    /// OData query option names, with or without a leading dollar sign, and their unencoded values.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancels the HTTP request and response read.
    /// </param>
    public static Task<OpcenterReadResult<TResponse>> QueryAsync(
        object parameters,
        IReadOnlyDictionary<string, string> options,
        CancellationToken cancellationToken = default)
    {
        return QueryAsync(parameters, ODataQueryOptions.Encode(options), cancellationToken);
    }

    /// <summary>
    /// Reads the first page using an expression translated into an OData filter.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an anonymous object containing the function parameters.
    /// </param>
    /// <param name="predicate">
    /// A condition to apply to the records returned by the function.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancels the HTTP request and response read.
    /// </param>
    public static Task<OpcenterReadResult<TResponse>> QueryAsync(
        object parameters,
        Expression<Func<TResponse, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        var filter = ODataFilter.Translate(predicate.Body, predicate.Parameters[0]);
        return QueryAsync(parameters, new Dictionary<string, string> { ["filter"] = filter }, cancellationToken);
    }

    private static Task<OpcenterReadResult<TResponse>> QueryCoreAsync<TParameters>(
        TParameters parameters,
        string? query,
        CancellationToken cancellationToken)
        where TParameters : class
    {
        var app = App ?? throw new InvalidOperationException(
            $"Specify {nameof(OpcenterAppAttribute)} on {typeof(TFunction).Name}.");
        return OpcenterSdk.QueryReadingFunctionAsync<TParameters, TResponse>(app, typeof(TFunction).Name, parameters, query,
            cancellationToken);
    }
}
