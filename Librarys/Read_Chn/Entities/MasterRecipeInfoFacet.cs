using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.Read_Chn.Entities;

/// <summary>
/// The common relationship between a MasterRecipeInfo and its extensions.
/// </summary>
public interface IMasterRecipeInfoFacet : IFacet
{
    /// <summary>
    /// The MasterRecipeInfo owning the facet.
    /// </summary>
    MasterRecipeInfo? MasterRecipeInfo { get; }

    /// <summary>
    /// The identifier of the owning MasterRecipeInfo.
    /// </summary>
    Guid? MasterRecipeInfo_Id { get; }
}

/// <summary>
/// Base type for facets attached to a MasterRecipeInfo.
/// </summary>
public class MasterRecipeInfoFacet : Facet<MasterRecipeInfo>, IMasterRecipeInfoFacet
{
    /// <inheritdoc />
    [JsonIgnore]
    public MasterRecipeInfo? MasterRecipeInfo => Parent;

    /// <inheritdoc />
    public Guid? MasterRecipeInfo_Id => ParentId;
}
