namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// Associates a Failure to an Inspection Value
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class AssociateFailureToInspectionValue
    : AppCommandBase<AssociateFailureToInspectionValue, AssociateFailureToInspectionValue.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AssociateFailureToInspectionValue(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AssociateFailureToInspectionValue.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The identifier of the inspection value to which the Failure must be associated.
        /// </param>
        /// <param name="failureId">
        /// The primary key identifier of the failure to be associated.
        /// </param>
        public Request(Guid id, Guid failureId)
        {
            Id = id;
            FailureId = failureId;
        }

        /// <summary>
        /// The identifier of the inspection value to which the Failure must be associated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The primary key identifier of the failure to be associated.
        /// </summary>
        public Guid FailureId { get; }
    }
}
