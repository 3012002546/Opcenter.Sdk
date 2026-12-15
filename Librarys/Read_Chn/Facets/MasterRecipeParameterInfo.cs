using Opcenter.Sdk.Librarys.Read_Chn.Entities;

namespace Opcenter.Sdk.Librarys.Read_Chn.Facets;

/// <summary>
/// The MasterRecipeParameterInfo facet published by Read_Chn for MasterRecipeInfo.
/// </summary>
public interface IMasterRecipeParameterInfo : IMasterRecipeInfoFacet
{
    /// <summary>
    /// The master Recipe Parameters list content. The data can be retrieved by calling the commands
    /// provided by Read_Chn Functional Block. Maximum length: 2147483647
    /// </summary>
    byte[]? Data { get; }
}

/// <summary>
/// The Read_Chn extension of MasterRecipeInfo.
/// </summary>
public sealed class MasterRecipeParameterInfo : MasterRecipeInfoFacet, IMasterRecipeParameterInfo
{
    /// <inheritdoc />
    public byte[]? Data { get; set; }
}
