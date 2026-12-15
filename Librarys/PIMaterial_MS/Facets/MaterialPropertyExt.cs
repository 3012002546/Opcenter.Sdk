using Opcenter.Sdk.Librarys.MAT_MS.Entities;

namespace Opcenter.Sdk.Librarys.PIMaterial_MS.Facets;

/// <summary>
/// The MaterialPropertyExt facet published by PIMaterial_MS for MaterialProperty.
/// </summary>
public interface IMaterialPropertyExt : IMaterialPropertyFacet
{
    /// <summary>
    /// The category of the Material Property. Maximum length: 512
    /// </summary>
    string? PropertyCategory { get; }

    /// <summary>
    /// The ERP object related to the Material Property. For internal use only. Maximum length: 255
    /// </summary>
    string? ERPObject { get; }
}

/// <summary>
/// The PIMaterial_MS extension of MaterialProperty.
/// </summary>
public sealed class MaterialPropertyExt : MaterialPropertyFacet, IMaterialPropertyExt
{
    /// <inheritdoc />
    public string? PropertyCategory { get; set; }

    /// <inheritdoc />
    public string? ERPObject { get; set; }
}
