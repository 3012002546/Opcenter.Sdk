namespace Opcenter.Sdk.OperationalData.ReadingFunctions.PICore;

/// <summary>
/// Retrieves the data of the Material that is used as Material Requirement for a Work Order Operation.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class RF_GetWorkOrderOperationMaterialRequirementAndMaterialInfos
    : ReadingFunctionBase<RF_GetWorkOrderOperationMaterialRequirementAndMaterialInfos, RF_GetWorkOrderOperationMaterialRequirementAndMaterialInfos.Request, RF_GetWorkOrderOperationMaterialRequirementAndMaterialInfos.Response>
{
    private RF_GetWorkOrderOperationMaterialRequirementAndMaterialInfos()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetWorkOrderOperationMaterialRequirementAndMaterialInfos.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The unique key identifier of the Work Order Operation Material Requirement.
        /// </summary>
        public Guid? WorkOrderOperationMaterialRequirementId { get; init; }
    }

    /// <summary>
    /// One record returned by RF_GetWorkOrderOperationMaterialRequirementAndMaterialInfos.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The unique key identifier of the Work Order Operation Material Requirement.
        /// </summary>
        public Guid? Id { get; init; }

        /// <summary>
        /// The natural identifier of the Equipment. Maximum length: 255
        /// </summary>
        public string? EquipmentNId { get; init; }

        /// <summary>
        /// TRUE if the Material Requirement is frozen; FALSE otherwise.
        /// </summary>
        public bool? IsFrozen { get; init; }

        /// <summary>
        /// The natural key identifier of the Material related to the Work Order Operation Material
        /// Requirement. Maximum length: 255
        /// </summary>
        public string? MaterialNId { get; init; }

        /// <summary>
        /// The revision of the Work Order Operation Material Requirement. Maximum length: 128.
        /// </summary>
        public string? MaterialRevision { get; init; }

        /// <summary>
        /// The natural identifier of the BoM. This field is empty if the Material has not been chosen from a
        /// BoM. Maximum length: 255
        /// </summary>
        public string? BoMNId { get; init; }

        /// <summary>
        /// The time of the last update of the Material Requirement.
        /// </summary>
        public DateTimeOffset? LastUpdatedOn { get; init; }

        /// <summary>
        /// The time of creation of the Material Requirement.
        /// </summary>
        public DateTimeOffset? CreatedOn { get; init; }

        /// <summary>
        /// The revision of the BoM. This field is empty if BoMNId field is empty. If the BoMNID field is not
        /// empty and this field is empty, the current revision of the BoM is used. Maximum length: 128.
        /// </summary>
        public string? BomRevision { get; init; }

        /// <summary>
        /// The name of the Material. Maximum length: 255
        /// </summary>
        public string? MaterialName { get; init; }

        /// <summary>
        /// The sequence number of the Work Order Operation Material Requirement.
        /// </summary>
        public int? Sequence { get; init; }

        /// <summary>
        /// Specifies how the Material will be used during the execution of a Work Order Operation. For
        /// example, the material could represent either the contribution or the result of the Work Order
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
        /// The quantity of the Work Order Operation Material Requirement.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType? Quantity { get; init; }

        /// <summary>
        /// The natural identifier of the Equipment Graph. Maximum length: 255
        /// </summary>
        public string? EquipmentGraphNId { get; init; }

        /// <summary>
        /// This field is used to indicate Materials related to each other. Maximum length: 255
        /// </summary>
        public string? RequirementTag { get; init; }

        /// <summary>
        /// The Tolerance percentage that can be applied on the Material.
        /// </summary>
        public decimal? Tolerance { get; init; }

        /// <summary>
        /// The natural identifier of the BoM Item. Maximum length: 255
        /// </summary>
        public string? BoMItemNId { get; init; }

        /// <summary>
        /// The natural key identifier of the Work Order Operation.
        /// </summary>
        public Guid? WorkOrderOperationId { get; init; }

        /// <summary>
        /// The Data Segregation tags of Work Order Operation Material Requirement.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.PICore.Contracts.SegregationTagType>? SegregationTags { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? InspectionDefinitionId { get; init; }

        /// <summary>
        /// - Maximum length: 128.
        /// </summary>
        public string? InspectionDefinitionRevision { get; init; }
    }
}
