using Opcenter.Sdk.OperationalData.Entitys.Types.PIInterop_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.PIInteroperability;

/// <summary>
/// Updates all the Work Order operations (and its Material/Equipment requirements) of the Work Order passed
/// as argument as WorkOrderNId. If the Work Order Operation (WoOp) or the Work Order doesn't exist the error
/// 11312 is raised. This commands call the command UpdateWorkOrderOperationExtended to update the main
/// properties of the WoOp: if any error occurs the error 10981 is raised. Material Requirements: The system
/// is using the sequence to identify if a WoOp Material requirement exists and update it: if the update
/// fails, the error 11012 is raised. If none found, a new Material Requirement is added: if the adding fails,
/// the error 11011 is raised. Equipment Requirements: The system is using the sequence to identify if a WoOp
/// Equipment requirement exists and update it: if the update fails, the error 11012 is raised. If none found,
/// a new Equipment Requirement is added: if the adding fails, the error 11011 is raised. Note to System
/// Integrator: the algorithm expects that the Sequence value is treated as a unique indentifier. To avoid
/// confusion when searching for a requirement, anticipate that your solution makes sure that Sequence values
/// of the Material requirements are all different, and make a likewise confirmation for the Equipment
/// requirements. In case of doublons of Sequence values for either Material or Equipment requirements, only
/// one requirement is updated.
/// </summary>
[OpcenterApp(OpcenterApps.PIInteroperability)]
public sealed class IOUpdateWorkOrderOperations
    : AppCommandBase<IOUpdateWorkOrderOperations, IOUpdateWorkOrderOperations.Request, IOUpdateWorkOrderOperations.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public IOUpdateWorkOrderOperations(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for IOUpdateWorkOrderOperations.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workOrderNId">
        /// - Maximum length: 255
        /// </param>
        /// <param name="workOrderOperations">
        /// The list of Work Order operations to update.
        /// </param>
        public Request(
            string workOrderNId,
            List<Opcenter.Sdk.OperationalData.Entitys.Types.PIInterop_OP.Contracts.WorkOrderOperationParameterType> workOrderOperations)
        {
            ArgumentNullException.ThrowIfNull(workOrderNId);
            ArgumentNullException.ThrowIfNull(workOrderOperations);

            WorkOrderNId = workOrderNId;
            WorkOrderOperations = workOrderOperations;
        }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string WorkOrderNId { get; }

        /// <summary>
        /// The list of Work Order operations to update.
        /// </summary>
        public List<WorkOrderOperationParameterType> WorkOrderOperations { get; }

        /// <summary>
        /// Work Order structure in B2MML format. Maximum length: Max
        /// </summary>
        public string? Bag { get; init; }
    }

    /// <summary>
    /// The result returned by IOUpdateWorkOrderOperations.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of the identifiers of the Work Order operations that have been updated.
        /// </summary>
        public List<Guid>? WorkOrderOperationIds { get; init; }
    }
}
