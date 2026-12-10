using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.UDM_OP.Entities;

/// <summary>
/// Additional information added to a Task created through a Work Order.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public class WorkOrderContext : Entity<WorkOrderContext>
{
    /// <summary>
    /// The natural key identifier of the Work Order related to the Task. Maximum length: 255
    /// </summary>
    public string? WorkOrderNId { get; set; }

    /// <summary>
    /// The natural key identifier of the Work Order Operation related to the Task. Maximum length: 255
    /// </summary>
    public string? WorkOrderOperationNId { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public global::Opcenter.Sdk.Librarys.TSK_OP.Entities.Task? Task { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Task.
    /// </summary>
    public Guid? Task_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related Task used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? Task_IsDeleted { get; set; }
}
