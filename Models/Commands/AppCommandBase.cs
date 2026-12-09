using System.Reflection;

namespace Opcenter.Sdk;

/// <summary>
/// Provides static and instance calls for commands with an App declared by OpcenterAppAttribute.
/// </summary>
/// <typeparam name="TCommand">
/// The concrete command type whose class name matches the published action.
/// </typeparam>
/// <typeparam name="TRequest">
/// The command input type.
/// </typeparam>
/// <typeparam name="TResponse">
/// The command result type.
/// </typeparam>
public abstract class AppCommandBase<TCommand, TRequest, TResponse> : CommandBase<TRequest, TResponse>
    where TCommand : AppCommandBase<TCommand, TRequest, TResponse>
    where TRequest : class
    where TResponse : CommandResponse
{
    /// <summary>
    /// The typed OData endpoint for the concrete command.
    /// </summary>
    public static CommandEndpoint<TRequest, TResponse> Endpoint { get; } = CreateEndpoint();

    /// <summary>
    /// Binds the endpoint and any input supplied for parameterless calls.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    protected AppCommandBase(object? parameters = null)
        : base(Endpoint, parameters)
    {
    }

    /// <inheritdoc />
    public new TResponse CallCommand(object? parameters = null, CancellationToken cancellationToken = default)
    {
        return base.CallCommand(parameters, cancellationToken);
    }

    /// <summary>
    /// Calls the published command with the supplied input.
    /// </summary>
    /// <typeparam name="TParameters">
    /// The typed request, anonymous object, or Opcenter entity type.
    /// </typeparam>
    /// <param name="parameters">
    /// The command input for this call.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancels the HTTP operation and response read.
    /// </param>
    public static TResponse CallCommand<TParameters>(
        TParameters parameters,
        CancellationToken cancellationToken = default)
        where TParameters : class
    {
        return InvokeSynchronously(Endpoint, BindRequest(parameters), cancellationToken);
    }

    /// <inheritdoc />
    public new Task<TResponse> SendCommand(object? parameters = null, CancellationToken cancellationToken = default)
    {
        return base.SendCommand(parameters, cancellationToken);
    }

    /// <summary>
    /// Sends the published command asynchronously with the supplied input.
    /// </summary>
    /// <typeparam name="TParameters">
    /// The typed request, anonymous object, or Opcenter entity type.
    /// </typeparam>
    /// <param name="parameters">
    /// The command input for this call.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancels the HTTP operation and response read.
    /// </param>
    public static Task<TResponse> SendCommand<TParameters>(
        TParameters parameters,
        CancellationToken cancellationToken = default)
        where TParameters : class
    {
        return OpcenterSdk.InvokeAsync(Endpoint, BindRequest(parameters), cancellationToken);
    }

    private static CommandEndpoint<TRequest, TResponse> CreateEndpoint()
    {
        var command = typeof(TCommand);
        var app = command.GetCustomAttribute<OpcenterAppAttribute>(inherit: true)
            ?? throw new InvalidOperationException($"Specify {nameof(OpcenterAppAttribute)} on {command.Name} or its App base class.");

        return new CommandEndpoint<TRequest, TResponse>(app.Name, command.Name);
    }
}
