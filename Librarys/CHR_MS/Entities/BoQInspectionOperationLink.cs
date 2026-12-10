using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.CHR_MS.Entities;

/// <summary>
/// This entity stores the information of the link between BillOfQuality and InspectionOperation Entity.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class BoQInspectionOperationLink : Entity<BoQInspectionOperationLink>
{
    /// <summary>
    /// Natural Identifier of Inspection Operation. Maximum length: 255
    /// </summary>
    public string? InspectionOperationNId { get; set; }

    /// <summary>
    /// Revision of Inspection Operation. Maximum length: 255
    /// </summary>
    public string? InspectionOperationRevision { get; set; }

    /// <summary>
    /// Sequence of different Inspection Operations linked to Bill Of Quality.
    /// </summary>
    public int? Sequence { get; set; }

    /// <summary>
    /// Sets the composition between BillOfQuality and BoQInspectionOperationLink
    /// </summary>
    public BillOfQuality? BillOfQuality { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by BillOfQuality.
    /// </summary>
    public Guid? BillOfQuality_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related BillOfQuality used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? BillOfQuality_IsDeleted { get; set; }
}
