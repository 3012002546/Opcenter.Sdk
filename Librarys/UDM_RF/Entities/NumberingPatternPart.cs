using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.UDM_RF.Entities;

/// <summary>
/// Defines a part of the Numbering Pattern.
/// </summary>
[OpcenterApp(OpcenterApps.Reference)]
public class NumberingPatternPart : Entity<NumberingPatternPart>
{
    /// <summary>
    /// The sequence number representing the position of the Numbering Pattern Part in the
    /// Numbering Pattern.
    /// </summary>
    /// <remarks>
    /// Part of the logical key in the Opcenter model.
    /// </remarks>
    public int? Sequence { get; set; }

    /// <summary>
    /// The constant string defined as an optional part of the Numbering Pattern.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// </remarks>
    public string? Constant { get; set; }

    /// <summary>
    /// The string representing the date format defined as an optional part of the Numbering
    /// Pattern.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// </remarks>
    public string? Timestamp { get; set; }

    /// <summary>
    /// The natural key identifier of the parameter of entity defined as an optional part of the
    /// Numbering Pattern.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// </remarks>
    public string? ParameterNId { get; set; }

    /// <summary>
    /// A valid regular expression for the corresponding numbering pattern part.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// </remarks>
    public string? RegularExpression { get; set; }

    /// <summary>
    /// A CustomPart Entity's natural key identifier, defined as an optional part for the
    /// Numbering Pattern.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// </remarks>
    public string? CustomPart { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by NumberingPattern.
    /// </summary>
    public Guid? NumberingPattern_Id { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Counter.
    /// </summary>
    public Guid? Counter_Id { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public NumberingPattern? NumberingPattern { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public Counter? Counter { get; set; }

    /// <summary>
    /// The logical deletion value of the related NumberingPattern used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? NumberingPattern_IsDeleted { get; set; }

    /// <summary>
    /// The logical deletion value of the related Counter used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? Counter_IsDeleted { get; set; }
}
