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
