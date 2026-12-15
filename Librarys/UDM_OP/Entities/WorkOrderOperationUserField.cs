using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.UDM_RF;

namespace Opcenter.Sdk.Librarys.UDM_OP.Entities;

/// <summary>
/// Describes a Work Order Operation User Field.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public class WorkOrderOperationUserField : Entity<WorkOrderOperationUserField>
{
    /// <summary>
    /// The natural key identifier of the Work Order Operation User Field. Maximum length: 255 Part of the
    /// logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The value of the Work Order Operation User Field. Maximum length: 512
    /// </summary>
    public string? UserFieldValue { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public WorkOrderOperation? WorkOrderOperation { get; set; }

    /// <summary>
    /// The type of the Work Order Operation User Field.
    /// </summary>
    public SupportedTypes? UserFieldType { get; set; }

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
