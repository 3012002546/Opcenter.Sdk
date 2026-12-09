namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Updates one or more properties of a Work Order Operation Actual Material.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class UpdateWorkOrderOperationActualMaterial
    : AppCommandBase<UpdateWorkOrderOperationActualMaterial, UpdateWorkOrderOperationActualMaterial.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateWorkOrderOperationActualMaterial(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateWorkOrderOperationActualMaterial.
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
        /// The natural key identifier of the Material Group. If an Actual Material is associated to the Work
        /// Order Operation, this parameter identifies the Material Group the Actual Material belongs to;
        /// otherwise it is the Material Group associated to the Work Order Operation. Maximum length: 255
        /// </summary>
        public string? MaterialGroupNId { get; init; }

        /// <summary>
        /// The natural key identifier of the Actual Material associated to the Work Order Operation. If the
        /// MaterialGroupNId field is not empty, the Actual Material must belong to the specified Group.
        /// Maximum length: 255
        /// </summary>
        public string? MaterialNId { get; init; }

        /// <summary>
        /// The revision of the Actual Material associated to the Work Order Operation. If this field is empty
        /// the current revision of the Actual Material is used. Maximum length: 128.
        /// </summary>
        public string? MaterialRevision { get; init; }

        /// <summary>
        /// The quantity of the Work Order Operation Actual Material, in terms of value and UoM.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType? Quantity { get; init; }

        /// <summary>
        /// The sequence number of the Work Order Operation Actual Material.
        /// </summary>
        public int? Sequence { get; init; }

        /// <summary>
        /// The natural identifier of the BoM. This field is empty if the Material has not been chosen from a
        /// BoM. Maximum length: 255
        /// </summary>
        public string? BoMNId { get; init; }

        /// <summary>
        /// The revision of the BoM. If the BoMNId is not empty and this field is empty the current revision
        /// of the BoM ise used. Maximum length: 128.
        /// </summary>
        public string? BoMRevision { get; init; }

        /// <summary>
        /// The natural identifier of the BoM Item. This field is empty if the BoMNId field is empty. Maximum
        /// length: 255
        /// </summary>
        public string? BoMItemNId { get; init; }

        /// <summary>
        /// Specifies how the Actual Material will be used during the execution of a Work Order Operation. For
        /// example, the Actual Material could represent either the contribution or the result of the Work
        /// Order Operation. The pre-defined values that can be assigned to this property are: INPUT and
        /// OUTPUT. Maximum length: 255
        /// </summary>
        public string? Direction { get; init; }

        /// <summary>
        /// Classifies the Actual Material depending on how it is used during the execution of a Work Order
        /// Operation, for example as consumed or produced. No predefined values are provided. Maximum length:
        /// 255
        /// </summary>
        public string? Usage { get; init; }

        /// <summary>
        /// The natural identifier of the Equipment where the Work Order Operation is executed. Maximum
        /// length: 255
        /// </summary>
        public string? EquipmentNId { get; init; }

        /// <summary>
        /// The natural identifier of the Equipment Graph. The Graph must be a Flow. Maximum length: 255
        /// </summary>
        public string? EquipmentGraphNId { get; init; }

        /// <summary>
        /// This Property is used to identify Actual Materials related to a same Material Consumption. Maximum
        /// length: 255
        /// </summary>
        public string? ActualTag { get; init; }
    }
}
