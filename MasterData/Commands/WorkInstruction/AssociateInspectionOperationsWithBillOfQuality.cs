namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// It associates multiple Inspection Operations with one BillOfQuality.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class AssociateInspectionOperationsWithBillOfQuality
    : AppCommandBase<AssociateInspectionOperationsWithBillOfQuality, AssociateInspectionOperationsWithBillOfQuality.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AssociateInspectionOperationsWithBillOfQuality(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AssociateInspectionOperationsWithBillOfQuality.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// List of Inspection Operations Id.
        /// </summary>
        public Guid? InspectionOperationId { get; init; }

        /// <summary>
        /// Id of BillOfQuality Entity.
        /// </summary>
        public Guid? BillOfQualityId { get; init; }

        /// <summary>
        /// Sequence Number of Inspection Operation.
        /// </summary>
        public int? SequenceNumber { get; init; }
    }
}
