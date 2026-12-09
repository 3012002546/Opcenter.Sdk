using Opcenter.Sdk.Apps.Reference.Commands.Base;

namespace Opcenter.Sdk.Apps.Reference.Commands;

/// <summary>
/// Creates a new Status Transition, which defines an allowed status change within a specific
/// lifecycle.
/// </summary>
public sealed class CreateStatusTransition
    : ReferenceCommandBase<CreateStatusTransition, CreateStatusTransition.Request, CreateStatusTransition.Response>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public CreateStatusTransition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input for the Reference App command CreateStatusTransition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the Request payload with its required fields.
        /// </summary>
        /// <param name="sourceStatusId">
        /// The Opcenter SourceStatusId value.
        /// </param>
        /// <param name="targetStatusId">
        /// The Opcenter TargetStatusId value.
        /// </param>
        /// <param name="statusTransitionDefinitionVerb">
        /// The Opcenter StatusTransitionDefinitionVerb value.
        /// </param>
        public Request(
            Guid sourceStatusId,
            Guid targetStatusId,
            string statusTransitionDefinitionVerb)
        {
            SourceStatusId = sourceStatusId;
            TargetStatusId = targetStatusId;
            ArgumentNullException.ThrowIfNull(statusTransitionDefinitionVerb);
            StatusTransitionDefinitionVerb = statusTransitionDefinitionVerb;
        }

        /// <summary>
        /// The primary key identifier of the source Status within a specific State Machine.
        /// </summary>
        public Guid SourceStatusId { get; init; }

        /// <summary>
        /// The primary key identifier of the target Status within a specific State Machine.
        /// </summary>
        public Guid TargetStatusId { get; init; }

        /// <summary>
        /// Flag indicating if the Status Transition will raise an event.
        /// </summary>
        public bool? DoRaiseEvent { get; init; }

        /// <summary>
        /// Defines the action defined in the Status Transition Definition. Maximum length is 255.
        /// </summary>
        public string StatusTransitionDefinitionVerb { get; init; }
    }

    /// <summary>
    /// Output of the Reference App command CreateStatusTransition.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Status Transition.
        /// </summary>
        public Guid? StatusTransitionId { get; init; }
    }
}
