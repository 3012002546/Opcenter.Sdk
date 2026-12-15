using Opcenter.Sdk.Librarys.MAT_MS.Entities;

namespace Opcenter.Sdk.Librarys.MaterialLabeling_MS.Facets;

/// <summary>
/// The MaterialLabeling facet published by MaterialLabeling_MS for Material.
/// </summary>
public interface IMaterialLabeling : IMaterialFacet
{
    /// <summary>
    /// The natural key identifier of the Label Template used for Material Label Printing. Maximum length:
    /// 255
    /// </summary>
    string? DefaultLabelTemplate { get; }

    /// <summary>
    /// The natural key identifier of the Label Template used for Sample Label Printing. Maximum length: 255
    /// </summary>
    string? SampleLabelTemplate { get; }
}

/// <summary>
/// The MaterialLabeling_MS extension of Material.
/// </summary>
public sealed class MaterialLabeling : MaterialFacet, IMaterialLabeling
{
    /// <inheritdoc />
    public string? DefaultLabelTemplate { get; set; }

    /// <inheritdoc />
    public string? SampleLabelTemplate { get; set; }
}
