namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Unsets the Current setting for a Bill Of Quality.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class UnsetBillOfQualityRevisionCurrent
    : AppCommandBase<UnsetBillOfQualityRevisionCurrent, UnsetBillOfQualityRevisionCurrent.Request, UnsetBillOfQualityRevisionCurrent.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UnsetBillOfQualityRevisionCurrent(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UnsetBillOfQualityRevisionCurrent.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="billOfQualityId">
        /// Identifier of the Bill Of Quality.
        /// </param>
        public Request(Guid billOfQualityId)
        {
            BillOfQualityId = billOfQualityId;
        }

        /// <summary>
        /// Identifier of the Bill Of Quality.
        /// </summary>
        public Guid BillOfQualityId { get; }
    }

    /// <summary>
    /// The result returned by UnsetBillOfQualityRevisionCurrent.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// Identifier of the updated Bill Of Quality.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
