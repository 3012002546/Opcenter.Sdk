using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.PICore_OP.Entities;

/// <summary>
/// Represents a set of Material Lots and/or MTUs. You can choose both the Material Lot and the MTU but in the
/// latter case the MTU must belong to the Material Lot.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class MaterialRequirementMTU : Entity<MaterialRequirementMTU>
{
    /// <summary>
    /// The Material Requirement of the Work Order Operation.
    /// </summary>
    public global::Opcenter.Sdk.Librarys.UDM_OP.Entities.WorkOrderOperationMaterialRequirement? WorkOrderOperationMaterialRequirement { get; set; }

    /// <summary>
    /// The natural identifier of the MTU associated to the Work Order Operation Material Requirement. Maximum
    /// length: 255
    /// </summary>
    public string? MTUNId { get; set; }

    /// <summary>
    /// The quantity of Material, of either the MTU or the Material Lot, associated to the Work Order Material
    /// Requirement in terms of value and UoM.
    /// </summary>
    public global::Opcenter.Sdk.Librarys.UDM_RF.Reading.QuantityType? Quantity { get; set; }

    /// <summary>
    /// The natural key identifier of the Material Lot associated to the Work Order Operation Material
    /// Requirement. Maximum length: 255
    /// </summary>
    public string? MaterialLotNId { get; set; }

    /// <summary>
    /// The natural key identifier of the piece of Equipment associated to the Work Order Operation Material
    /// Requirement. Maximum length: 255
    /// </summary>
    public string? EquipmentNId { get; set; }

    /// <summary>
    /// Natural Identifier of the Material Tracking Unit Aggregate to which the MTU is associated. Maximum
    /// length: 255
    /// </summary>
    public string? MTUAggregateNId { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by WorkOrderOperationMaterialRequirement.
    /// </summary>
    public Guid? WorkOrderOperationMaterialRequirement_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related WorkOrderOperationMaterialRequirement used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? WorkOrderOperationMaterialRequirement_IsDeleted { get; set; }
}
