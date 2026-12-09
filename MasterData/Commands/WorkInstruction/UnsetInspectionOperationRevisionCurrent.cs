namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Unsets the Current setting for an Inspection Operation.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class UnsetInspectionOperationRevisionCurrent
    : AppCommandBase<UnsetInspectionOperationRevisionCurrent, UnsetInspectionOperationRevisionCurrent.Request, UnsetInspectionOperationRevisionCurrent.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UnsetInspectionOperationRevisionCurrent(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UnsetInspectionOperationRevisionCurrent.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="inspectionOperationId">
        /// Identifier of the Inspection Operation.
        /// </param>
        public Request(Guid inspectionOperationId)
        {
            InspectionOperationId = inspectionOperationId;
        }

        /// <summary>
        /// Identifier of the Inspection Operation.
        /// </summary>
        public Guid InspectionOperationId { get; }
    }

    /// <summary>
    /// The result returned by UnsetInspectionOperationRevisionCurrent.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// Identifier of the updated Inspection Operation.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
