using Opcenter.Sdk.OperationalData.Entitys.Types.PICore.Contracts;

namespace Opcenter.Sdk.OperationalData.ReadingFunctions.PICore;

/// <summary>
/// The reading function that populates the Work Order Material Overview table.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class RF_GetWorkOrderMaterialDetails
    : ReadingFunctionBase<RF_GetWorkOrderMaterialDetails, RF_GetWorkOrderMaterialDetails.Request, RF_GetWorkOrderMaterialDetails.Response>
{
    private RF_GetWorkOrderMaterialDetails()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetWorkOrderMaterialDetails.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workOrderNId">
        /// WorkOrder NId of the operation. Maximum length: 255
        /// </param>
        public Request(string workOrderNId)
        {
            ArgumentNullException.ThrowIfNull(workOrderNId);

            WorkOrderNId = workOrderNId;
        }

        /// <summary>
        /// List of Requirement Tag values to filter the Material Requirement Tags of the Work Order Operation
        /// </summary>
        public List<string>? MaterialTags { get; init; }

        /// <summary>
        /// Separator used to delimitate values inside property Requirement Tag of Work Order Operation
        /// Material Requirements to filters on Maximum length: 1
        /// </summary>
        public string? TagSeparator { get; init; }

        /// <summary>
        /// WorkOrder NId of the operation. Maximum length: 255
        /// </summary>
        public string WorkOrderNId { get; }
    }

    /// <summary>
    /// One record returned by RF_GetWorkOrderMaterialDetails.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// List of Work Order Operation Required Materials with MTUs or Lots.
        /// </summary>
        public List<WorkOrderRequiredMaterialDetails>? WorkOrderMatReqs { get; init; }
    }
}
