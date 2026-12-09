using Opcenter.Sdk.Apps.Reference.Commands.Base;

namespace Opcenter.Sdk.Apps.Reference.Commands;

/// <summary>
/// Associates a Status Behavior Definition to a Status.
/// </summary>
public sealed class AssociateStatusBehaviorDefinitionsWithStatus
    : ReferenceCommandBase<AssociateStatusBehaviorDefinitionsWithStatus, AssociateStatusBehaviorDefinitionsWithStatus.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public AssociateStatusBehaviorDefinitionsWithStatus(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input for the Reference App command AssociateStatusBehaviorDefinitionsWithStatus.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the Request payload with its required
        /// fields.
        /// </summary>
        /// <param name="statusId">
        /// The Opcenter StatusId value.
        /// </param>
        /// <param name="statusBehaviorIds">
        /// The Opcenter StatusBehaviorIds value.
        /// </param>
        public Request(Guid statusId, List<Guid> statusBehaviorIds)
        {
            StatusId = statusId;
            ArgumentNullException.ThrowIfNull(statusBehaviorIds);
            StatusBehaviorIds = statusBehaviorIds;
        }

        /// <summary>
        /// The primary key identifier of the Status to be associated to a Status Behavior Definition.
        /// </summary>
        public Guid StatusId { get; init; }

        /// <summary>
        /// List of the primary key identifiers of the Status Behavior Definitions.
        /// </summary>
        public List<Guid> StatusBehaviorIds { get; init; }
    }
}
