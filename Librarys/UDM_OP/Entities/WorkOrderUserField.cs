using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.UDM_RF;

namespace Opcenter.Sdk.Librarys.UDM_OP.Entities;

/// <summary>
/// Describes a Work Order User Field.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public class WorkOrderUserField : Entity<WorkOrderUserField>
{
    /// <summary>
    /// The natural key identifier of the Work Order User Field. Maximum length: 255 Part of the logical key
    /// in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The value of the Work Order User Field. Maximum length: 512
    /// </summary>
    public string? UserFieldValue { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public WorkOrder? WorkOrder { get; set; }

    /// <summary>
    /// The type of the Work Order User Field.
    /// </summary>
    public SupportedTypes? UserFieldType { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by WorkOrder.
    /// </summary>
    public Guid? WorkOrder_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the parent Work Order used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? WorkOrder_IsDeleted { get; set; }
}
