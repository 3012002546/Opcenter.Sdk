namespace Opcenter.Sdk;

/// <summary>
/// Provides synchronous and asynchronous calls for a published Opcenter command.
/// </summary>
/// <typeparam name="TRequest">
/// The command input type.
/// </typeparam>
/// <typeparam name="TResponse">
/// The command result type.
/// </typeparam>
public abstract class CommandBase<TRequest, TResponse> where TRequest : class where TResponse : CommandResponse
{
    private readonly CommandEndpoint<TRequest, TResponse> _endpoint;
    private readonly TRequest? _request;

    /// <summary>
    /// Binds the published endpoint and any input supplied for parameterless calls.
    /// </summary>
    /// <param name="endpoint">
    /// The typed endpoint for the published command.
    /// </param>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    protected CommandBase(CommandEndpoint<TRequest, TResponse> endpoint, object? parameters = null)
    {
        ArgumentNullException.ThrowIfNull(endpoint);

        _endpoint = endpoint;
        _request = parameters is null ? null : BindRequest(parameters);
    }

    /// <summary>
    /// Sends the command and blocks until it completes.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// Null uses the input bound to this instance.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancels the HTTP operation and response read.
    /// </param>
    /// <returns>
    /// The typed Opcenter command result.
    /// </returns>
    public TResponse CallCommand(object? parameters = null, CancellationToken cancellationToken = default)
    {
        return InvokeSynchronously(_endpoint, ResolveRequest(parameters), cancellationToken);
    }

    /// <summary>
    /// Sends the command asynchronously.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// Null uses the input bound to this instance.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancels the HTTP operation and response read.
    /// </param>
    public Task<TResponse> SendCommand(object? parameters = null, CancellationToken cancellationToken = default)
    {
        // Keep existing SendCommand(token) calls using the bound request.
        if (parameters is CancellationToken token && cancellationToken == default)
        {
            parameters = null;
            cancellationToken = token;
        }

        return OpcenterSdk.InvokeAsync(_endpoint, ResolveRequest(parameters), cancellationToken);
    }

    /// <summary>
    /// Sends the request through the configured client and waits for its result.
    /// </summary>
    /// <param name="endpoint">
    /// The typed endpoint for the published command.
    /// </param>
    /// <param name="request">
    /// The command input to send.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancels the HTTP request and response read.
    /// </param>
    protected static TResponse InvokeSynchronously(
        CommandEndpoint<TRequest, TResponse> endpoint,
        TRequest request,
        CancellationToken cancellationToken)
    {
        // Start the HTTP handler chain outside the caller's synchronization context.
        return Task.Run(() => OpcenterSdk.InvokeAsync(endpoint, request, cancellationToken), cancellationToken)
            .GetAwaiter()
            .GetResult();
    }

    private TRequest ResolveRequest(object? parameters)
    {
        if (parameters is not null)
        {
            return BindRequest(parameters);
        }

        return _request ?? throw new InvalidOperationException(
            "Supply request parameters when creating the command or when calling it.");
    }

    /// <summary>
    /// Matches the supplied input against the command request type.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    protected static TRequest BindRequest(object parameters)
    {
        return RequestParameterBinder<TRequest>.BindCommand(parameters);
    }
}
