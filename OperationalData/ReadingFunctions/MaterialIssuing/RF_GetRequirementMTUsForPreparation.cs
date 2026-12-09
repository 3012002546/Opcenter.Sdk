using Opcenter.Sdk.OperationalData.Entitys.Types.MaterialIssuing.Contracts;

namespace Opcenter.Sdk.OperationalData.ReadingFunctions.MaterialIssuing;

/// <summary>
/// Retrieves the Material Requirement related to a Work Order Operation. If WorkOrderOperationNId is not
/// defined it retrieves te Requirement MTUs related to the Work Order instead.
/// </summary>
[OpcenterApp(OpcenterApps.MaterialIssuing)]
public sealed class RF_GetRequirementMTUsForPreparation
    : ReadingFunctionBase<RF_GetRequirementMTUsForPreparation, RF_GetRequirementMTUsForPreparation.Request, RF_GetRequirementMTUsForPreparation.Response>
{
    private RF_GetRequirementMTUsForPreparation()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetRequirementMTUsForPreparation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workOrderNId">
        /// The natural identifier of the work Order. Maximum length: 255
        /// </param>
        public Request(string workOrderNId)
        {
            ArgumentNullException.ThrowIfNull(workOrderNId);

            WorkOrderNId = workOrderNId;
        }

        /// <summary>
        /// The natural identifier of the Work Order Operation. Maximum length: 255
        /// </summary>
        public string? WorkOrderOperationNId { get; init; }

        /// <summary>
        /// The list of Requirement Tags to identify the Material Requirements&gt;
        /// </summary>
        public List<string>? MaterialTags { get; init; }

        /// <summary>
        /// The separator used to identify theTag Values in the MaterialTags Property. Maximum length: 255
        /// </summary>
        public string? TagSeparator { get; init; }

        /// <summary>
        /// The natural identifier of the work Order. Maximum length: 255
        /// </summary>
        public string WorkOrderNId { get; }
    }

    /// <summary>
    /// One record returned by RF_GetRequirementMTUsForPreparation.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// -
        /// </summary>
        public List<MTUforPreparation>? MTUsforPreparation { get; init; }
    }
}
