using Opcenter.Sdk.OperationalData.Entitys.Types.APSInterface_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.PRAPSIntegration;

/// <summary>
/// Updates the Planned Equipment of the Work Order Operation Equipment Requirement set as Main, for each
/// given Work Order Operation passed. If provided in the given Work Order Operation, sets the Work Order
/// Operation Planned Start Time and/or Planned End Time, unless the Actual Start Time and/or Actual End Time
/// properties of the Work Order Operation in the data model are already specified.
/// </summary>
[OpcenterApp(OpcenterApps.PRAPSIntegration)]
public sealed class PRAPSIntegration_UpdateWorkOrderOperationScheduling
    : AppCommandBase<PRAPSIntegration_UpdateWorkOrderOperationScheduling, PRAPSIntegration_UpdateWorkOrderOperationScheduling.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PRAPSIntegration_UpdateWorkOrderOperationScheduling(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PRAPSIntegration_UpdateWorkOrderOperationScheduling.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="aPSOrderOperations">
        /// The list of the scheduled Work Order Operations.
        /// </param>
        public Request(
            Opcenter.Sdk.OperationalData.Entitys.Types.APSInterface_OP.Contracts.APSOrderOperationsParameterType aPSOrderOperations)
        {
            ArgumentNullException.ThrowIfNull(aPSOrderOperations);

            APSOrderOperations = aPSOrderOperations;
        }

        /// <summary>
        /// The list of the scheduled Work Order Operations.
        /// </summary>
        public APSOrderOperationsParameterType APSOrderOperations { get; }
    }
}
