using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.CHR_MS.Entities;

/// <summary>
/// This entity stores the information of the link between ProcessDefinition and InspectionOperation Entities.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class InspectionOperationProcessDefintionLink : Entity<InspectionOperationProcessDefintionLink>
{
    /// <summary>
    /// The natural identifier of the associated Process Definition. Maximum length: 255
    /// </summary>
    public string? ProcessDefinitionNId { get; set; }

    /// <summary>
    /// The Revision of the associated Process Definition. Maximum length: 255
    /// </summary>
    public string? ProcessDefinitionRevision { get; set; }

    /// <summary>
    /// Composition that represents the linked Process Definition for an Inspection Operation, if any.
    /// </summary>
    public InspectionOperation? InspectionOperation { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by InspectionOperation.
    /// </summary>
    public Guid? InspectionOperation_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related InspectionOperation used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? InspectionOperation_IsDeleted { get; set; }
}
