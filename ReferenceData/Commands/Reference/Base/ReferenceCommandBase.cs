namespace Opcenter.Sdk.ReferenceData.Commands.Reference;

/// <summary>
/// Provides the Reference App route for commands named after their published Opcenter actions.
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
[OpcenterApp(OpcenterApps.Reference)]
public abstract class ReferenceCommandBase<TCommand, TRequest, TResponse> : AppCommandBase<TCommand, TRequest, TResponse>
    where TCommand : ReferenceCommandBase<TCommand, TRequest, TResponse>
    where TRequest : class
    where TResponse : CommandResponse
{
    /// <summary>
    /// Binds the endpoint and any input supplied for parameterless calls.
    /// </summary>
    /// <param name="parameters">
    /// An optional typed request or an object with properties matching the request.
    /// </param>
    protected ReferenceCommandBase(object? parameters = null)
        : base(parameters)
    {
    }
}
