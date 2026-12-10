using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.CHR_MS.Entities;

/// <summary>
/// Contains information on Failures associated with Quality Characteristics.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class FailureReference : Entity<FailureReference>
{
    /// <summary>
    /// -
    /// </summary>
    public CharacteristicSpecification? CharacteristicSpecification { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public global::Opcenter.Sdk.Librarys.DEF_MS.Entities.Failure? Failure { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by CharacteristicSpecification.
    /// </summary>
    public Guid? CharacteristicSpecification_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related CharacteristicSpecification used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? CharacteristicSpecification_IsDeleted { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Failure.
    /// </summary>
    public Guid? Failure_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related Failure used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? Failure_IsDeleted { get; set; }
}
