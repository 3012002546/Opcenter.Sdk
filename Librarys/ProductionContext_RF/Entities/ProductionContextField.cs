using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.ProductionContext_RF.Entities;

/// <summary>
/// Represents a Production Context Field and its actual value.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class ProductionContextField : Entity<ProductionContextField>
{
    /// <summary>
    /// The natural key identifier of the Production Context Field.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// Part of the logical key in the Opcenter model.
    /// </remarks>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The actual value of the Production Context Field.
    /// </summary>
    /// <remarks>
    /// Maximum length is Max.
    /// </remarks>
    public string? FieldValue { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by ProductionContext.
    /// </summary>
    public Guid? ProductionContext_Id { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public ProductionContext? ProductionContext { get; set; }

    /// <summary>
    /// The logical deletion value of the related ProductionContext used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? ProductionContext_IsDeleted { get; set; }
}
