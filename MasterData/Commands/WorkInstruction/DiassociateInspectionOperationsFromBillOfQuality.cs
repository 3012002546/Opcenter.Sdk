namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Diassociates or delete the link between Inspection Operations and BillOfQuality.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class DiassociateInspectionOperationsFromBillOfQuality
    : AppCommandBase<DiassociateInspectionOperationsFromBillOfQuality, DiassociateInspectionOperationsFromBillOfQuality.Request, DiassociateInspectionOperationsFromBillOfQuality.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DiassociateInspectionOperationsFromBillOfQuality(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DiassociateInspectionOperationsFromBillOfQuality.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// List of Id of the linked Inspection Operations.
        /// </summary>
        public List<Guid>? Ids { get; init; }
    }

    /// <summary>
    /// The result returned by DiassociateInspectionOperationsFromBillOfQuality.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of Not deleted Identifiers of Inspection Operation Link Entity with BoQ.
        /// </summary>
        public List<Guid>? NotDeletedIds { get; init; }
    }
}
