using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.UDM_RF;

namespace Opcenter.Sdk.Librarys.UDM_MS.Entities;

/// <summary>
/// Defines a parameter of the Process.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public class OperationUserField : Entity<OperationUserField>
{
    /// <summary>
    /// The natural key identifier of the Process Parameter. Maximum length: 255 Part of the logical key in
    /// the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The value of the Parameter. Maximum length: 512
    /// </summary>
    public string? UserFieldValue { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public Operation? Operation { get; set; }

    /// <summary>
    /// The type of the Parameter.
    /// </summary>
    public SupportedTypes? UserFieldType { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Operation.
    /// </summary>
    public Guid? Operation_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related Operation used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? Operation_IsDeleted { get; set; }
}
