using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.UDM_RF;

namespace Opcenter.Sdk.Librarys.UDM_MS.Entities;

/// <summary>
/// Defines a Bill of Materials User Field.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public class BillOfMaterialsUserField : Entity<BillOfMaterialsUserField>
{
    /// <summary>
    /// The natural key identifier of the Bill of Materials User Field. Maximum length: 255 Part of the
    /// logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The value of the Bill of Materials User Field. Maximum length: 512
    /// </summary>
    public string? UserFieldValue { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public BillOfMaterials? BillOfMaterials { get; set; }

    /// <summary>
    /// The type of the Bill of Materials User Field.
    /// </summary>
    public SupportedTypes? UserFieldType { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by BillOfMaterials.
    /// </summary>
    public Guid? BillOfMaterials_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related BillOfMaterials used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? BillOfMaterials_IsDeleted { get; set; }
}
