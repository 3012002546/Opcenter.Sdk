namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Adds a set of Requirements to a Work Order Operation from the Specifications of the given Work Master
/// Operation. For each command arguments IncludeOperationEquipmentSpecifications,
/// IncludeOperationMaterialSpecifications, and IncludeOperationParameterSpecifications, if equal to true, the
/// command respectively retrieves the Equipment Specifications, the Material Specifications, and/or the
/// Parameter Specifications of the given Work Master Operation. The commands checks the given Work Order
/// Operation, testing:
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class AddRequirementsByWorkMasterOperationToWorkOrderOperation
    : AppCommandBase<AddRequirementsByWorkMasterOperationToWorkOrderOperation, AddRequirementsByWorkMasterOperationToWorkOrderOperation.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddRequirementsByWorkMasterOperationToWorkOrderOperation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddRequirementsByWorkMasterOperationToWorkOrderOperation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Order Operation to be updated.
        /// </param>
        /// <param name="workMasterOperationId">
        /// The primary key of the Work Master Operation providing the specifications set to be used to create
        /// requirements.
        /// </param>
        /// <param name="includeOperationParameterSpecifications">
        /// Specifies whether the Operation Parameter Specification provided by he given Work Master Operation
        /// are to be used to create the correspondig requirements.
        /// </param>
        /// <param name="includeOperationMaterialSpecifications">
        /// Specifies whether the Operation Material Specification provided by he given Work Master Operation
        /// are to be used to create the correspondig requirements.
        /// </param>
        /// <param name="includeOperationEquipmentSpecifications">
        /// Specifies whether the Operation Equipment Specification provided by he given Work Master Operation
        /// are to be used to create the correspondig requirements.
        /// </param>
        public Request(
            Guid id,
            Guid workMasterOperationId,
            bool includeOperationParameterSpecifications,
            bool includeOperationMaterialSpecifications,
            bool includeOperationEquipmentSpecifications)
        {
            Id = id;
            WorkMasterOperationId = workMasterOperationId;
            IncludeOperationParameterSpecifications = includeOperationParameterSpecifications;
            IncludeOperationMaterialSpecifications = includeOperationMaterialSpecifications;
            IncludeOperationEquipmentSpecifications = includeOperationEquipmentSpecifications;
        }

        /// <summary>
        /// The primary key identifier of the Work Order Operation to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The primary key of the Work Master Operation providing the specifications set to be used to create
        /// requirements.
        /// </summary>
        public Guid WorkMasterOperationId { get; }

        /// <summary>
        /// Specifies whether the Operation Parameter Specification provided by he given Work Master Operation
        /// are to be used to create the correspondig requirements.
        /// </summary>
        public bool IncludeOperationParameterSpecifications { get; }

        /// <summary>
        /// Specifies whether the Operation Material Specification provided by he given Work Master Operation
        /// are to be used to create the correspondig requirements.
        /// </summary>
        public bool IncludeOperationMaterialSpecifications { get; }

        /// <summary>
        /// Specifies whether the Operation Equipment Specification provided by he given Work Master Operation
        /// are to be used to create the correspondig requirements.
        /// </summary>
        public bool IncludeOperationEquipmentSpecifications { get; }
    }
}
