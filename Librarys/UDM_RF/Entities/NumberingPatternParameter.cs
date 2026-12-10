using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.UDM_RF.Entities;

/// <summary>
/// Defines a replaceable parameter as a possible part of the Numbering Pattern.
/// </summary>
[OpcenterApp(OpcenterApps.Reference)]
public class NumberingPatternParameter : Entity<NumberingPatternParameter>
{
    /// <summary>
    /// The natural key identifier of the Numbering Pattern Parameter.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// Part of the logical key in the Opcenter model.
    /// </remarks>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// Identifier of the entity referenced by NumberingPatternEntity.
    /// </summary>
    public Guid? NumberingPatternEntity_Id { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public NumberingPatternEntity? NumberingPatternEntity { get; set; }

    /// <summary>
    /// The logical deletion value of the related NumberingPatternEntity used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? NumberingPatternEntity_IsDeleted { get; set; }
}
