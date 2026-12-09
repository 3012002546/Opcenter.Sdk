using Opcenter.Sdk.Apps.Reference.Commands.Base;
using Opcenter.Sdk.Apps.Reference.Commands.Parameters;

namespace Opcenter.Sdk.Apps.Reference.Commands;

/// <summary>
/// Updates the name and/or description of the specified State Machine.
/// </summary>
public sealed class UpdateStateMachine
    : ReferenceCommandBase<UpdateStateMachine, UpdateStateMachine.Request, UpdateStateMachine.Response>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public UpdateStateMachine(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input for the Reference App command UpdateStateMachine.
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
        /// The primary key identifier of the Status Machine to be updated.
        /// </summary>
        public Guid Id { get; init; }

        /// <summary>
        /// The name assigned to the Status Machine. Maximum length is 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// List of statuses which make up the current State Machine.
        /// </summary>
        public List<StatusParameterType>? StatusList { get; init; }

        /// <summary>
        /// Additional information on the State Machine. Maximum length is 512.
        /// </summary>
        public string? Description { get; init; }
    }

    /// <summary>
    /// Output of the Reference App command UpdateStateMachine.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of primary key identifiers of the Statuses, belonging to the State Machine.
        /// </summary>
        public List<Guid>? StatusIdList { get; init; }
    }
}
