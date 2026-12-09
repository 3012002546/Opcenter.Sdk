namespace Opcenter.Sdk.OperationalData.ReadingFunctions.PICore;

/// <summary>
/// Retrieves the properties of the Material that is used as Actual Material of a Work Order Operation.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class RF_GetWorkOrderOperationActualMaterialAndMaterialInfos
    : ReadingFunctionBase<RF_GetWorkOrderOperationActualMaterialAndMaterialInfos, RF_GetWorkOrderOperationActualMaterialAndMaterialInfos.Request, RF_GetWorkOrderOperationActualMaterialAndMaterialInfos.Response>
{
    private RF_GetWorkOrderOperationActualMaterialAndMaterialInfos()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetWorkOrderOperationActualMaterialAndMaterialInfos.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The unique key identifier of the Work Order Operation.
        /// </summary>
        public Guid? WorkOrderOperationActualMaterialId { get; init; }
    }

    /// <summary>
    /// One record returned by RF_GetWorkOrderOperationActualMaterialAndMaterialInfos.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The unique key identifier of the Work Order Operation Actual Material.
        /// </summary>
        public Guid? Id { get; init; }

        /// <summary>
        /// The natural identifier of the Equipment where the Work Order Operation is going to be executed.
        /// Maximum length: 255
        /// </summary>
        public string? EquipmentNId { get; init; }

        /// <summary>
        /// TRUE if the Work Order Operation Actual Material is frozen; FALSE otherwise.
        /// </summary>
        public bool? IsFrozen { get; init; }

        /// <summary>
        /// The natural identifier of the Actual Material. Maximum length: 255
        /// </summary>
        public string? MaterialNId { get; init; }

        /// <summary>
        /// The revision of the Actual Material. If this field is empty, the current revision of the Actual
        /// Material is used. Maximum length: 128.
        /// </summary>
        public string? MaterialRevision { get; init; }

        /// <summary>
        /// The natural identifier of the BoM. If this field is empty, the Actual Material has not been chosen
        /// from a BoM. Maximum length: 255
        /// </summary>
        public string? BoMNId { get; init; }

        /// <summary>
        /// The time of the last update of the Work Order Operation Actual Material.
        /// </summary>
        public DateTimeOffset? LastUpdatedOn { get; init; }

        /// <summary>
        /// The time of creation of the Work Order Operation Actual Material.
        /// </summary>
        public DateTimeOffset? CreatedOn { get; init; }

        /// <summary>
        /// The revision of the BoM. If the BoMNId field is not empty and this field is empty, the current
        /// revision of the Actual Material is used.b If the BoMNId field is empty, the Actual Material has
        /// not been chosen fro a BoM. Maximum length: 128.
        /// </summary>
        public string? BomRevision { get; init; }

        /// <summary>
        /// The name of the Material. Maximum length: 255
        /// </summary>
        public string? MaterialName { get; init; }

        /// <summary>
        /// The sequence number of the Actual Material, the order in which the material has been
        /// produced/consumed.
        /// </summary>
        public int? Sequence { get; init; }

        /// <summary>
        /// Specifies how the material will be used during the execution of a Work Order Operation. For
        /// example, the material could represent either the contribution or the result of the Work Order
        /// Operation. The pre-defined values that can be assigned to this property are: INPUT and OUTPUT.
        /// Maximum length: 255
        /// </summary>
        public string? Direction { get; init; }

        /// <summary>
        /// Classifies the material depending on how it is used during the execution of a Work Order
        /// Operation, for example as consumed or produced. No predefined values are provided. Maximum length:
        /// 255
        /// </summary>
        public string? Usage { get; init; }

        /// <summary>
        /// The quantity of Actual Material, in terms of value and Unit of Measure.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType? Quantity { get; init; }

        /// <summary>
        /// The natural identifier of the Equipment Graph the Equipment belongs to. Maximum length: 255
        /// </summary>
        public string? EquipmentGraphNId { get; init; }

        /// <summary>
        /// The natural identifier of the BoM Item. If this field is empty, the Actual Material has not been
        /// chosen from a BoM. Maximum length: 255
        /// </summary>
        public string? BoMItemNId { get; init; }

        /// <summary>
        /// The unique key identifier of the Work Order Operation.
        /// </summary>
        public Guid? WorkOrderOperationId { get; init; }

        /// <summary>
        /// This field is used to identify related Actual Materials. Similar to the Requirement Tag of a
        /// Material Requirement Maximum length: 255
        /// </summary>
        public string? ActualTag { get; init; }

        /// <summary>
        /// The natural identifier of the Equipment where the Work Order Operation will be executed. Maximum
        /// length: 255
        /// </summary>
        public string? ActualEquipmentNId { get; init; }

        /// <summary>
        /// The Data Segregation tags of Work Order Operation Actual Material.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.PICore.Contracts.SegregationTagType>? SegregationTags { get; init; }
    }
}
