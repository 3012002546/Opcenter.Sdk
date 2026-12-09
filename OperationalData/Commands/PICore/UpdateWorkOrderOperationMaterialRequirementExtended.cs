namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Updates one or more properties of a Work Order Operation Material Requirement.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class UpdateWorkOrderOperationMaterialRequirementExtended
    : AppCommandBase<UpdateWorkOrderOperationMaterialRequirementExtended, UpdateWorkOrderOperationMaterialRequirementExtended.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateWorkOrderOperationMaterialRequirementExtended(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateWorkOrderOperationMaterialRequirementExtended.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Order Operation Material Requirement to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Work Order Operation Material Requirement to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The natural key identifier of the Material Group. If a Material is associated to the Work Order
        /// Operation, this parameter identifies the Material Group the Material belongs to; otherwise it is
        /// the Material Group associated to the Work Order Operation. Maximum length: 255
        /// </summary>
        public string? MaterialGroupNId { get; init; }

        /// <summary>
        /// The natural key identifier of the Material related to the Work Order Operation Material
        /// Requirement. Maximum length: 255
        /// </summary>
        public string? MaterialNId { get; init; }

        /// <summary>
        /// The revision of the Material related to the Work Order Operation Material Requirement. If this
        /// field is empty, the current revision of the Material is used. Maximum length: 128.
        /// </summary>
        public string? MaterialRevision { get; init; }

        /// <summary>
        /// The quantity of the Work Order Operation Material Requirement, in terms of value and UoM.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType? Quantity { get; init; }

        /// <summary>
        /// The sequence number of the Work Order Operation Material Requirement.
        /// </summary>
        public int? Sequence { get; init; }

        /// <summary>
        /// The natural identifier of the BoM. Empty if the Material has not been chosen from a BoM. Maximum
        /// length: 255
        /// </summary>
        public string? BoMNId { get; init; }

        /// <summary>
        /// The revision of the BoM. Empty if the Material has not been chosen from a BoM. Maximum length:
        /// 128.
        /// </summary>
        public string? BoMRevision { get; init; }

        /// <summary>
        /// The natural identifier of the BoM Item. Maximum length: 255
        /// </summary>
        public string? BoMItemNId { get; init; }

        /// <summary>
        /// Specifies how the Material will be used during the execution of a Work Order Operation. For
        /// example, the Material could represent either the contribution or the result of the Work Order
        /// Operation. The pre-defined values that can be assigned to this property are: INPUT and OUTPUT.
        /// Maximum length: 255
        /// </summary>
        public string? Direction { get; init; }

        /// <summary>
        /// Classifies the Material depending on how it is used during the execution of a Work Order
        /// Operation, for example as consumed or produced. No predefined values are provided. Maximum length:
        /// 255
        /// </summary>
        public string? Usage { get; init; }

        /// <summary>
        /// The natural identifier of the Equipment. Maximum length: 255
        /// </summary>
        public string? EquipmentNId { get; init; }

        /// <summary>
        /// The natural identifier of the Equipment Graph. Maximum length: 255
        /// </summary>
        public string? EquipmentGraphNId { get; init; }

        /// <summary>
        /// This field is used to indicate Materials related to each other. Maximum length: Max
        /// </summary>
        public string? RequirementTag { get; init; }

        /// <summary>
        /// The Tolerance percentage that can be applied on the Material.
        /// </summary>
        public decimal? Tolerance { get; init; }
    }
}
