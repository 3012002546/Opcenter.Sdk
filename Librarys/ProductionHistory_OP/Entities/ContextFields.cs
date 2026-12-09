using Opcenter.Sdk.Librarys.Foundation;

namespace Opcenter.Sdk.Librarys.ProductionHistory_OP.Entities;

/// <summary>
/// Stores the details of context fields contained in a Production History Record.
/// </summary>
[OpcenterApp(OpcenterApps.ProductionHistory)]
public class ContextFields : Entity<ContextFields>
{
    /// <summary>
    /// The natural identifier of the context field. Maximum length: 255
    /// </summary>
    public string? ContextFieldNId { get; set; }

    /// <summary>
    /// The value of the context field. Maximum length: 512
    /// </summary>
    public string? ContextFieldValue { get; set; }

    /// <summary>
    /// Defines the (key, value) of context stored in ContextFields entity.
    /// </summary>
    public ProductionHistoryRecord? PHRRecord { get; set; }

    /// <summary>
    /// The name of the context field. Maximum length: 255
    /// </summary>
    public string? ContextFieldName { get; set; }

    /// <summary>
    /// The data type of the context field.
    /// </summary>
    public PrimitiveTypes? ContextFieldType { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by PHRRecord.
    /// </summary>
    public Guid? PHRRecord_Id { get; set; }
}
