using Opcenter.Sdk.Librarys.Read_Chn.Entities;

namespace Opcenter.Sdk.Librarys.Read_Chn.Facets;

/// <summary>
/// The FormulaParameterInfo facet published by Read_Chn for FormulaInfo.
/// </summary>
public interface IFormulaParameterInfo : IFormulaInfoFacet
{
    /// <summary>
    /// The Formula Parameters list content. The information can be retrieved by calling the commands
    /// provided by Read_Chn Functional Block. Maximum length: 2147483647
    /// </summary>
    byte[]? Data { get; }
}

/// <summary>
/// The Read_Chn extension of FormulaInfo.
/// </summary>
public sealed class FormulaParameterInfo : FormulaInfoFacet, IFormulaParameterInfo
{
    /// <inheritdoc />
    public byte[]? Data { get; set; }
}
