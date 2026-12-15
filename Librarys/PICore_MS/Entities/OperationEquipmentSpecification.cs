using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.PICore_MS.Entities;

/// <summary>
/// Represents the set of Equipment required by a specific Operation of a Work Master. The Equipment
/// Specification can be defined as a single Equipment or as a group of Equipment.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class OperationEquipmentSpecification : Entity<OperationEquipmentSpecification>
{
    /// <summary>
    /// The natural identifier of the Equipment Group. Maximum length: 255
    /// </summary>
    public string? EquipmentGroupNId { get; set; }

    /// <summary>
    /// The natural identifier of the Equipment. Maximum length: 255
    /// </summary>
    public string? EquipmentNId { get; set; }

    /// <summary>
    /// Specifies the priority of the Equipment/Equipment Group used when assigning it to the Work Master
    /// Operation.
    /// </summary>
    public int? Sequence { get; set; }

    /// <summary>
    /// The association between the Work Master Operation and the Operation Equipment Specifications.
    /// </summary>
    public WorkMasterOperation? WorkMasterOperation { get; set; }

    /// <summary>
    /// This field is used to indicate Equipments related to each other. Maximum length: Max
    /// </summary>
    public string? SpecificationTag { get; set; }

    /// <summary>
    /// The natural key identifier of the Operation Equipment Specification. Maximum length: 255 Part of the
    /// logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// TRUE if the Equipment Specification is the most relevant in the list; FALSE otherwise. This property
    /// applies to Equipment Group only. Only one Equipment Specification can be set as Main. Default: false
    /// </summary>
    public bool? IsMain { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by WorkMasterOperation.
    /// </summary>
    public Guid? WorkMasterOperation_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related WorkMasterOperation used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? WorkMasterOperation_IsDeleted { get; set; }
}
