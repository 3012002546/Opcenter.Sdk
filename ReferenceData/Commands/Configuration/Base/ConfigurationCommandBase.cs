namespace Opcenter.Sdk.ReferenceData.Commands.Configuration;

/// <summary>
/// Provides the Configuration App route for commands named after their published Opcenter actions.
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
[OpcenterApp(OpcenterApps.Configuration)]
public abstract class ConfigurationCommandBase<TCommand, TRequest, TResponse> : AppCommandBase<TCommand, TRequest, TResponse>
    where TCommand : ConfigurationCommandBase<TCommand, TRequest, TResponse>
    where TRequest : class
    where TResponse : CommandResponse
{
    /// <summary>
    /// Binds the endpoint and any input supplied for parameterless calls.
    /// </summary>
    /// <param name="parameters">
    /// An optional typed request or an object with properties matching the request.
    /// </param>
    protected ConfigurationCommandBase(object? parameters = null)
        : base(parameters)
    {
    }
}
