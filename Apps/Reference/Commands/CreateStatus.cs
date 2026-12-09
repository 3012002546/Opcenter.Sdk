using Opcenter.Sdk.Apps.Reference.Commands.Base;

namespace Opcenter.Sdk.Apps.Reference.Commands;

/// <summary>
/// Creates a new Status.
/// </summary>
public sealed class CreateStatus
    : ReferenceCommandBase<CreateStatus, CreateStatus.Request, CreateStatus.Response>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public CreateStatus(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input for the Reference App command CreateStatus.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the Request payload with its required fields.
        /// </summary>
        /// <param name="statusDefinitionId">
        /// The Opcenter StatusDefinitionId value.
        /// </param>
        /// <param name="stateMachineId">
        /// The Opcenter StateMachineId value.
        /// </param>
        public Request(Guid statusDefinitionId, Guid stateMachineId)
        {
            StatusDefinitionId = statusDefinitionId;
            StateMachineId = stateMachineId;
        }

        /// <summary>
        /// The primary key identifier of the Status Definition used to define the new Status.
        /// </summary>
        public Guid StatusDefinitionId { get; init; }

        /// <summary>
        /// The primary key identifier of the State Machine to which the new Status belongs.
        /// </summary>
        public Guid StateMachineId { get; init; }

        /// <summary>
        /// The name assigned to the new Status. Maximum length is 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the new Status. Maximum length is 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// Flag indicating if the Status is the starting one for the current State Machine.
        /// </summary>
        public bool? IsInitial { get; init; }
    }

    /// <summary>
    /// Output of the Reference App command CreateStatus.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Status.
        /// </summary>
        public Guid? StatusId { get; init; }
    }
}
