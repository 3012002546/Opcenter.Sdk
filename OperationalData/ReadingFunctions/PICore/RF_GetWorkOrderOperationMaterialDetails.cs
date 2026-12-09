using Opcenter.Sdk.OperationalData.Entitys.Types.PICore.Contracts;

namespace Opcenter.Sdk.OperationalData.ReadingFunctions.PICore;

/// <summary>
/// Gets the Material Requirements and Actual Materials of a given Work Order Operation ( if
/// WorkOrderOperationNId parameter is provided, if not, from all Work Order Operations) of a given Work
/// Order.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class RF_GetWorkOrderOperationMaterialDetails
    : ReadingFunctionBase<RF_GetWorkOrderOperationMaterialDetails, RF_GetWorkOrderOperationMaterialDetails.Request, RF_GetWorkOrderOperationMaterialDetails.Response>
{
    private RF_GetWorkOrderOperationMaterialDetails()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetWorkOrderOperationMaterialDetails.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workOrderNId">
        /// WorkOrder NId of the Work Order Operation. Maximum length: 255
        /// </param>
        public Request(string workOrderNId)
        {
            ArgumentNullException.ThrowIfNull(workOrderNId);

            WorkOrderNId = workOrderNId;
        }

        /// <summary>
        /// The NId of the Work Order Operation. Maximum length: 255
        /// </summary>
        public string? WorkOrderOperationNId { get; init; }

        /// <summary>
        /// List of Requirement Tag values to filter the Material Requirement Tags of the Work Order
        /// Operation.
        /// </summary>
        public List<string>? MaterialTags { get; init; }

        /// <summary>
        /// Separator used to delimitate values inside property Requirement Tag of Work Order Operation
        /// Material Requirements to filters on. Maximum length: 1
        /// </summary>
        public string? TagSeparator { get; init; }

        /// <summary>
        /// WorkOrder NId of the Work Order Operation. Maximum length: 255
        /// </summary>
        public string WorkOrderNId { get; }
    }

    /// <summary>
    /// One record returned by RF_GetWorkOrderOperationMaterialDetails.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// List of the Material Requirements (with MTUs or Lots) with their related Actual Materials if any,
        /// for either the given Work Order Operation or for all the Work Order Operations if none was
        /// specified (of the given Work Order).
        /// </summary>
        public List<WorkOrderOperationRequiredMaterialDetails>? WOMatReqMTU { get; init; }
    }
}
