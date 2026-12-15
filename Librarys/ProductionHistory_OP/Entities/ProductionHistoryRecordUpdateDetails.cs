using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.Foundation;

namespace Opcenter.Sdk.Librarys.ProductionHistory_OP.Entities;

/// <summary>
/// Stores the details related to an update, in terms of the field that is updated, its old value and new
/// value.
/// </summary>
[OpcenterApp(OpcenterApps.ProductionHistory)]
public class ProductionHistoryRecordUpdateDetails : Entity<ProductionHistoryRecordUpdateDetails>
{
    /// <summary>
    /// The natural identifier of the field that is updated. Maximum length: 255
    /// </summary>
    public string? FieldNId { get; set; }

    /// <summary>
    /// The value of the field after it is updated, that is its current or updated value. Maximum length: Max
    /// </summary>
    public string? OldValue { get; set; }

    /// <summary>
    /// The value of the field before it was updated, that is its previous value. Maximum length: Max
    /// </summary>
    public string? NewValue { get; set; }

    /// <summary>
    /// The name of the entity that is updated. Maximum length: 255
    /// </summary>
    public string? EntityName { get; set; }

    /// <summary>
    /// The details of the field stored in the ProductionHistoryRecordUpdateDetails Entity.
    /// </summary>
    public ProductionHistoryRecord? PHRRecord { get; set; }

    /// <summary>
    /// The data type of the field.
    /// </summary>
    public PrimitiveTypes? FieldType { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by PHRRecord.
    /// </summary>
    public Guid? PHRRecord_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related ProductionHistoryRecord used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? PHRRecord_IsDeleted { get; set; }
}
