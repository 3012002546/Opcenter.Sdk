using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.Read_Chn.Entities;

/// <summary>
/// The common relationship between a FormulaInfo and its extensions.
/// </summary>
public interface IFormulaInfoFacet : IFacet
{
    /// <summary>
    /// The FormulaInfo owning the facet.
    /// </summary>
    FormulaInfo? FormulaInfo { get; }

    /// <summary>
    /// The identifier of the owning FormulaInfo.
    /// </summary>
    Guid? FormulaInfo_Id { get; }
}

/// <summary>
/// Base type for facets attached to a FormulaInfo.
/// </summary>
public class FormulaInfoFacet : Facet<FormulaInfo>, IFormulaInfoFacet
{
    /// <inheritdoc />
    [JsonIgnore]
    public FormulaInfo? FormulaInfo => Parent;

    /// <inheritdoc />
    public Guid? FormulaInfo_Id => ParentId;
}
