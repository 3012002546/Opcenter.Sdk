using Opcenter.Sdk.Apps.Reference.Commands.Base;

namespace Opcenter.Sdk.Apps.Reference.Commands;

/// <summary>
/// Creates a new State Machine.
/// </summary>
public sealed class CreateStateMachine
    : ReferenceCommandBase<CreateStateMachine, CreateStateMachine.Request, CreateStateMachine.Response>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public CreateStateMachine(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input for the Reference App command CreateStateMachine.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the Request payload with its required fields.
        /// </summary>
        /// <param name="nId">
        /// The Opcenter NId value.
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);
            NId = nId;
        }

        /// <summary>
        /// The natural key identifier of the new Status Machine. If it already exists, the operation will
        /// fail. Maximum length is 255.
        /// </summary>
        public string NId { get; init; }

        /// <summary>
        /// The name assigned to the new State Machine. Maximum length is 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the State Machine. Maximum length is 512.
        /// </summary>
        public string? Description { get; init; }
    }

    /// <summary>
    /// Output of the Reference App command CreateStateMachine.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new State Machine.
        /// </summary>
        public Guid? StateMachineId { get; init; }
    }
}
