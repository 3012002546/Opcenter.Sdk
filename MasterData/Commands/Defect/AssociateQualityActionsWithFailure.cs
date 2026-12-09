namespace Opcenter.Sdk.MasterData.Commands.Defect;

/// <summary>
/// Associates one or more Quality action to a Failure.
/// </summary>
[OpcenterApp(OpcenterApps.Defect)]
public sealed class AssociateQualityActionsWithFailure
    : AppCommandBase<AssociateQualityActionsWithFailure, AssociateQualityActionsWithFailure.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AssociateQualityActionsWithFailure(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AssociateQualityActionsWithFailure.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="failureId">
        /// The primary key identifier of the Failure
        /// </param>
        /// <param name="qualityActionIds">
        /// List of primary key identifiers of the Quality Action to associate to the Failure
        /// </param>
        public Request(Guid failureId, List<Guid> qualityActionIds)
        {
            ArgumentNullException.ThrowIfNull(qualityActionIds);

            FailureId = failureId;
            QualityActionIds = qualityActionIds;
        }

        /// <summary>
        /// The primary key identifier of the Failure
        /// </summary>
        public Guid FailureId { get; }

        /// <summary>
        /// List of primary key identifiers of the Quality Action to associate to the Failure
        /// </summary>
        public List<Guid> QualityActionIds { get; }
    }
}
