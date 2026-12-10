using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.PICore_MS.Entities;

/// <summary>
/// Represents the link between an Inspection Master Plan and a Work Master.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class WorkMasterToInspectionMasterPlan : Entity<WorkMasterToInspectionMasterPlan>
{
    /// <summary>
    /// The natural identifier of the Inspection Master Plan. Maximum length: 255
    /// </summary>
    public string? InspectionMasterPlanNId { get; set; }

    /// <summary>
    /// The Revision of the Inspection Master Plan. Maximum length: 255
    /// </summary>
    public string? InspectionMasterPlanRev { get; set; }

    /// <summary>
    /// The natural identifier of the Work Master to which the Inspection Master Plan is linked.
    /// </summary>
    public WorkMaster? WorkMaster { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by WorkMaster.
    /// </summary>
    public Guid? WorkMaster_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related WorkMaster used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? WorkMaster_IsDeleted { get; set; }
}
