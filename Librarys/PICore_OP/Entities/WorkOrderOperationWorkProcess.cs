using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.PICore_OP.Entities;

/// <summary>
/// Represents a set of Process Definitions linked to the Work Order Operation.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class WorkOrderOperationWorkProcess : Entity<WorkOrderOperationWorkProcess>
{
    /// <summary>
    /// The Work Order Operation to which the Work Process belongs.
    /// </summary>
    public global::Opcenter.Sdk.Librarys.UDM_OP.Entities.WorkOrderOperation? WorkOrderOperation { get; set; }

    /// <summary>
    /// The natural identifier of the Process Definition. Maximum length: 255
    /// </summary>
    public string? ProcessDefinitionNId { get; set; }

    /// <summary>
    /// The revision of the Process Definition. This field cannot be empty.
    /// </summary>
    public string? ProcessDefinitionRevision { get; set; }

    /// <summary>
    /// The natural key identifier of the Work Process. Maximum length: 255
    /// </summary>
    public string? WorkProcessNId { get; set; }

    /// <summary>
    /// Indicates whether this work process associated to work order operation will be started as a manual.
    /// Default: false
    /// </summary>
    public bool? IsForManualExecution { get; set; }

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
