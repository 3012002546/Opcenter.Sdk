namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// Removes the association between the InspectionValue and the Failure
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class DisassociateFailureFromInspectionValue
    : AppCommandBase<DisassociateFailureFromInspectionValue, DisassociateFailureFromInspectionValue.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DisassociateFailureFromInspectionValue(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DisassociateFailureFromInspectionValue.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The identifier of the inspection value from which the Failure must be disassociated..
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The identifier of the inspection value from which the Failure must be disassociated..
        /// </summary>
        public Guid Id { get; }
    }
}
