using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.ALG_MS.Entities;

/// <summary>
/// Defines a Cleaning Condition for the maintenance configuration.
/// </summary>
[OpcenterApp(OpcenterApps.ApplicationLog)]
public class CleaningCondition : Entity<CleaningCondition>
{
    /// <summary>
    /// The natural key identifier of the Rule. Maximum length: 255 Part of the logical key in the Opcenter
    /// model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Cleaning Condition. Maximum length: 255
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the cleaning condition. Maximum length: 255
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The expression denoting the condition formed from filter clauses. Maximum length: 1024
    /// </summary>
    public string? Expression { get; set; }

    /// <summary>
    /// Flag indicating if the Cleaning Condition has been created by the system. If set to true, the Cleaning
    /// Condition cannot be deleted. Default: false
    /// </summary>
    public bool? IsSystemDefined { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public Rule? Rule { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Rule.
    /// </summary>
    public Guid? Rule_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related Rule used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? Rule_IsDeleted { get; set; }
}
