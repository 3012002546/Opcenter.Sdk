using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.PICore_OP.Entities;

/// <summary>
/// Represents the Material associated to the Work Order Operation when it is going to be executed.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class WorkOrderOperationActualMaterial : Entity<WorkOrderOperationActualMaterial>
{
    /// <summary>
    /// The Work Order Operation to which the Actual Material is associated.
    /// </summary>
    public global::Opcenter.Sdk.Librarys.UDM_OP.Entities.WorkOrderOperation? WorkOrderOperation { get; set; }

    /// <summary>
    /// The natural identifier of the Group the Actual Material belongs to. Maximum length: 255
    /// </summary>
    public string? MaterialGroupNId { get; set; }

    /// <summary>
    /// The natural identifier of the Actual Material. Maximum length: 255
    /// </summary>
    public string? MaterialNId { get; set; }

    /// <summary>
    /// The revision of the Actual Material. If this field is empty, the current revision of the Actual
    /// Material is used.
    /// </summary>
    public string? MaterialRevision { get; set; }

    /// <summary>
    /// The quantity of Actual Material, in terms of value and Unit of Measure.
    /// </summary>
    public global::Opcenter.Sdk.Librarys.UDM_RF.Reading.QuantityType? Quantity { get; set; }

    /// <summary>
    /// The sequence number of the Actual Material, the order in which the material has been
    /// produced/consumed.
    /// </summary>
    public int? Sequence { get; set; }

    /// <summary>
    /// The natural identifier of the BoM. If this field is empty, the Actual Material has not been chosen
    /// from a BoM. Maximum length: 255
    /// </summary>
    public string? BoMNId { get; set; }

    /// <summary>
    /// The revision of the BoM. If the BoMNId field is not empty and this field is empty, the current
    /// revision of the Actual Material is used.b If the BoMNId field is empty, the Actual Material has not
    /// been chosen fro a BoM.
    /// </summary>
    public string? BoMRevision { get; set; }

    /// <summary>
    /// The natural identifier of the BoM Item. If this field is empty, the Actual Material has not been
    /// chosen from a BoM. Maximum length: 255
    /// </summary>
    public string? BoMItemNId { get; set; }

    /// <summary>
    /// Specifies how the material will be used during the execution of a Work Order Operation. For example,
    /// the material could represent either the contribution or the result of the Work Order Operation. The
    /// pre-defined values that can be assigned to this property are: INPUT and OUTPUT. Maximum length: 255
    /// </summary>
    public string? Direction { get; set; }

    /// <summary>
    /// Classifies the material depending on how it is used during the execution of a Work Order Operation,
    /// for example as consumed or produced. No predefined values are provided. Maximum length: 255
    /// </summary>
    public string? Usage { get; set; }

    /// <summary>
    /// The natural identifier of the Equipment where the Work Order Operation is going to be executed.
    /// Maximum length: 255
    /// </summary>
    public string? EquipmentNId { get; set; }

    /// <summary>
    /// The natural identifier of the Equipment Graph the Equipment belongs to. Maximum length: 255
    /// </summary>
    public string? EquipmentGraphNId { get; set; }

    /// <summary>
    /// This field is used to identify related Actual Materials. Similar to the Requirement Tag of a Material
    /// Requirement Maximum length: 255
    /// </summary>
    public string? ActualTag { get; set; }

    /// <summary>
    /// The Opcenter ActualMaterialMTUs field.
    /// </summary>
    public List<ActualMaterialMTU>? ActualMaterialMTUs { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by WorkOrderOperation.
    /// </summary>
    public Guid? WorkOrderOperation_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related WorkOrderOperation used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? WorkOrderOperation_IsDeleted { get; set; }
}
