using Opcenter.Sdk.Apps.Reference.Commands.Base;

namespace Opcenter.Sdk.Apps.Reference.Commands;

/// <summary>
/// Unhides the specified State Machine, all the Statuses and the State Transitions related to
/// that State Machine by setting the attribute IsHidden to False.
/// </summary>
public sealed class UnhideStateMachine
    : ReferenceCommandBase<UnhideStateMachine, UnhideStateMachine.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public UnhideStateMachine(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input for the Reference App command UnhideStateMachine.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the Request payload with its required fields.
        /// </summary>
        /// <param name="id">
        /// The Opcenter Id value.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Statue Machine to unhide.
        /// </summary>
        public Guid Id { get; init; }
    }
}
