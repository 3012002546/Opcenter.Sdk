using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.Read_Chn.Contracts;

namespace Opcenter.Sdk.Librarys.Read_Chn.Entities;

/// <summary>
/// Represents a set of data specifying the Batch Formula. Each time a Formula is created/updated/deleted, the
/// entity is updated, through SIT BIL. This means that the FormulaInfo entity represents a copy, contantly
/// updated, of the Formula stored in the engineering database of SIMATIC BATCH.
/// </summary>
public class FormulaInfo : Entity
{
    private List<FormulaInfoFacet>? _facets;

    /// <summary>
    /// The Formula content. Maximum length: 2147483647
    /// </summary>
    public byte[]? Data { get; set; }

    /// <summary>
    /// The set of properties contained in a Formula record. Part of the logical key in the Opcenter model.
    /// </summary>
    public BatchHeaderInfo? Header { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by MasterRecipeInfo.
    /// </summary>
    public Guid? MasterRecipeInfo_Id { get; set; }

    /// <summary>
    /// The facets loaded for this FormulaInfo. Use OfType to select a particular extension.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public List<FormulaInfoFacet>? Facets
    {
        get => _facets;
        set => _facets = Facet<FormulaInfo>.Attach(this, value);
    }
}
