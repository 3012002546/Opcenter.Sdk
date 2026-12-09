using Opcenter.Sdk.OperationalData.Entitys.Types.PICore_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Adds a Work Order Operation with all its Requirements to a Work Order. About the Work Order, the command
/// checks:
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class AddWorkOrderOperationToWorkOrderWithRequirements
    : AppCommandBase<AddWorkOrderOperationToWorkOrderWithRequirements, AddWorkOrderOperationToWorkOrderWithRequirements.Request, AddWorkOrderOperationToWorkOrderWithRequirements.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddWorkOrderOperationToWorkOrderWithRequirements(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddWorkOrderOperationToWorkOrderWithRequirements.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Order to be updated.
        /// </param>
        /// <param name="workOrderOperationEquipmentRequirements">
        /// The list of Equipment Requirements to be added.
        /// </param>
        /// <param name="workOrderOperationMaterialRequirements">
        /// The list of Material Requirements to be added.
        /// </param>
        /// <param name="processParametersFromCatalog">
        /// The list of the Parameter Requirements to be added. The parameters are selected from the catalog.
        /// </param>
        /// <param name="processParametersFromProcessDefinition">
        /// The list of the Parameter Requirements to be added. The parameters are selected from a Process
        /// Definition.
        /// </param>
        /// <param name="workOrderOperation">
        /// The Work Order Operation to be added.
        /// </param>
        public Request(
            Guid id,
            List<Opcenter.Sdk.OperationalData.Entitys.Types.PICore_OP.Contracts.ReferenceWorkOrderOperationEquipmentRequirementParameterType> workOrderOperationEquipmentRequirements,
            List<Opcenter.Sdk.OperationalData.Entitys.Types.PICore_OP.Contracts.ReferenceWorkOrderOperationMaterialRequirementExtendedParameterType> workOrderOperationMaterialRequirements,
            List<Opcenter.Sdk.MasterData.Entitys.Types.PICore_MS.Contracts.ParameterSpecificationFromCatalog> processParametersFromCatalog,
            List<Opcenter.Sdk.MasterData.Entitys.Types.PICore_MS.Contracts.ParameterSpecificationFromProcessDefinition> processParametersFromProcessDefinition,
            Opcenter.Sdk.OperationalData.Entitys.Types.PICore_OP.Contracts.WorkOrderOperationExtended workOrderOperation)
        {
            ArgumentNullException.ThrowIfNull(workOrderOperationEquipmentRequirements);
            ArgumentNullException.ThrowIfNull(workOrderOperationMaterialRequirements);
            ArgumentNullException.ThrowIfNull(processParametersFromCatalog);
            ArgumentNullException.ThrowIfNull(processParametersFromProcessDefinition);
            ArgumentNullException.ThrowIfNull(workOrderOperation);

            Id = id;
            WorkOrderOperationEquipmentRequirements = workOrderOperationEquipmentRequirements;
            WorkOrderOperationMaterialRequirements = workOrderOperationMaterialRequirements;
            ProcessParametersFromCatalog = processParametersFromCatalog;
            ProcessParametersFromProcessDefinition = processParametersFromProcessDefinition;
            WorkOrderOperation = workOrderOperation;
        }

        /// <summary>
        /// The primary key identifier of the Work Order to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The list of Equipment Requirements to be added.
        /// </summary>
        public List<ReferenceWorkOrderOperationEquipmentRequirementParameterType> WorkOrderOperationEquipmentRequirements { get; }

        /// <summary>
        /// The list of Material Requirements to be added.
        /// </summary>
        public List<ReferenceWorkOrderOperationMaterialRequirementExtendedParameterType> WorkOrderOperationMaterialRequirements { get; }

        /// <summary>
        /// The list of the Parameter Requirements to be added. The parameters are selected from the catalog.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.PICore_MS.Contracts.ParameterSpecificationFromCatalog> ProcessParametersFromCatalog { get; }

        /// <summary>
        /// The list of the Parameter Requirements to be added. The parameters are selected from a Process
        /// Definition.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.PICore_MS.Contracts.ParameterSpecificationFromProcessDefinition> ProcessParametersFromProcessDefinition { get; }

        /// <summary>
        /// The Work Order Operation to be added.
        /// </summary>
        public WorkOrderOperationExtended WorkOrderOperation { get; }
    }

    /// <summary>
    /// The result returned by AddWorkOrderOperationToWorkOrderWithRequirements.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of primary key identifier of the Work Order Operation Equipment Requirement that have
        /// been associated to the Work Order Operation.
        /// </summary>
        public List<Guid>? WorkOrderOperationEquipmentRequirementIds { get; init; }

        /// <summary>
        /// The list of primary key identifier of the Material Requirements that have been associated to the
        /// Work Order Operation.
        /// </summary>
        public List<Guid>? WorkOrderOperationMaterialRequirementIds { get; init; }

        /// <summary>
        /// The list of identifiers of the Work Order Operation Parameter Requirements that have been added.
        /// </summary>
        public List<Guid>? ParameterRequirementFromCatalogIds { get; init; }

        /// <summary>
        /// The list of Parameter Requirements that must be added to the Work Order Operation.
        /// </summary>
        public List<Guid>? ParameterRequirementFromProcessDefinitionIds { get; init; }

        /// <summary>
        /// The primary key identifier of the Work Order Operation that has been added to the Work Order.
        /// </summary>
        public Guid? WorkOrderOperationId { get; init; }
    }
}
