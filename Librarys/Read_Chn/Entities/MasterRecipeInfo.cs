using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.Read_Chn.Reading;

namespace Opcenter.Sdk.Librarys.Read_Chn.Entities;

/// <summary>
/// Abstraction for Batch Master Recipe information
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public class MasterRecipeInfo : Entity<MasterRecipeInfo>
{
    private List<MasterRecipeInfoFacet>? _facets;

    /// <summary>
    /// The Master Recipe content. The data can be retrieved by calling the commands provided by Read_Chn
    /// Functional Block. Maximum length: 2147483647
    /// </summary>
    public byte[]? Data { get; set; }

    /// <summary>
    /// The set of properties contained in a Master Recipe record. Part of the logical key in the Opcenter
    /// model.
    /// </summary>
    public BatchHeaderInfo_Siemens_SimaticIT_UAPI_MasterData_Read_Chn_MSModel_Types? Header { get; set; }

    /// <summary>
    /// The facets loaded for this MasterRecipeInfo. Use OfType to select a particular extension.
    /// </summary>
    [JsonIgnore]
    [PublishedIn(OpcenterApps.SBTask)]
    public List<MasterRecipeInfoFacet>? Facets
    {
        get => _facets;
        set => _facets = Facet<MasterRecipeInfo>.Attach(this, value);
    }
}
