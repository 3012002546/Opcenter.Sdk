using Opcenter.Sdk.OperationalData.Entitys.Types.UDM_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Updates one or more properties of a Work Order Operation.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class UpdateWorkOrderOperation
    : AppCommandBase<UpdateWorkOrderOperation, UpdateWorkOrderOperation.Request, UpdateWorkOrderOperation.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateWorkOrderOperation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateWorkOrderOperation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Order Operation to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The name assigned to the Work Order Operation. Use the special character "\u0091" to specify the
        /// identifier for the Numbering Pattern eg. "\u0091MyPatternName". Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Work Order Operation. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The sequence number of the Work Order Operation.
        /// </summary>
        public int? Sequence { get; init; }

        /// <summary>
        /// The natural key identifier of the Operation associated to the Work Order Operation. Maximum
        /// length: 255
        /// </summary>
        public string? OperationNId { get; init; }

        /// <summary>
        /// The revision of the Operation associated to the Work Order Operation. Maximum length: 128.
        /// </summary>
        public string? OperationRevision { get; init; }

        /// <summary>
        /// The natural key identifier of the Equipment associated to the Work Order Operation. Maximum
        /// length: 255
        /// </summary>
        public string? EquipmentNId { get; init; }

        /// <summary>
        /// The natural key identifier of the status of the Work Order Operation. Maximum length: 255
        /// </summary>
        public string? StatusNId { get; init; }

        /// <summary>
        /// The natural key identifier of the State Machine to which the Status of the Work Order Operation
        /// belongs. Maximum length: 255
        /// </summary>
        public string? StateMachineNId { get; init; }

        /// <summary>
        /// The primary key identifier of the Work Order Operation to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The Work Order Operation Material Requirements to be added.
        /// </summary>
        public List<ReferenceWorkOrderOperationMaterialRequirementParameterType>? WorkOrderOperationMaterialRequirements { get; init; }
    }

    /// <summary>
    /// The result returned by UpdateWorkOrderOperation.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of primary key identifiers of the Work Order Operation Material Requirements added.
        /// </summary>
        public List<Guid>? WorkOrderOperationMaterialRequirementIds { get; init; }
    }
}
