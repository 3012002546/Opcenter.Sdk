using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.LBM_OP.Entities;

/// <summary>
/// Defines a Label History Print Tag used at print.
/// </summary>
[OpcenterApp(OpcenterApps.Label)]
public class LabelPrintHistoryTag : Entity<LabelPrintHistoryTag>
{
    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public LabelPrintHistory? LabelPrintHistory { get; set; }

    /// <summary>
    /// Name of the runtime Tag used at print. Maximum length: 255
    /// </summary>
    public string? TagName { get; set; }

    /// <summary>
    /// Value of the runtime Tag used at print. Maximum length: 255
    /// </summary>
    public string? TagValue { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by LabelPrintHistory.
    /// </summary>
    public Guid? LabelPrintHistory_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related LabelPrintHistory used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? LabelPrintHistory_IsDeleted { get; set; }
}
