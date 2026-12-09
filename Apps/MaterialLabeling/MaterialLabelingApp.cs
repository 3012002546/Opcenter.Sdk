using MaterialLabeling_LabelPrinter = Opcenter.Sdk.Librarys.LBM_MS.Entities.LabelPrinter;
using MaterialLabeling_LabelTag = Opcenter.Sdk.Librarys.LBM_MS.Entities.LabelTag;
using MaterialLabeling_LabelTemplate = Opcenter.Sdk.Librarys.LBM_MS.Entities.LabelTemplate;
using MaterialLabeling_LabelType = Opcenter.Sdk.Librarys.LBM_MS.Entities.LabelType;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the MaterialLabeling App.
/// </summary>
public static class MaterialLabelingApp
{
    /// <summary>
    /// Queries the MaterialLabeling_LabelPrinter entity set.
    /// </summary>
    public static ODataEntitySet<MaterialLabeling_LabelPrinter> LabelPrinters { get; } = new(OpcenterApps.MaterialLabeling, nameof(MaterialLabeling_LabelPrinter));

    /// <summary>
    /// Queries the MaterialLabeling_LabelTag entity set.
    /// </summary>
    public static ODataEntitySet<MaterialLabeling_LabelTag> LabelTags { get; } = new(OpcenterApps.MaterialLabeling, nameof(MaterialLabeling_LabelTag));

    /// <summary>
    /// Queries the MaterialLabeling_LabelTemplate entity set.
    /// </summary>
    public static ODataEntitySet<MaterialLabeling_LabelTemplate> LabelTemplates { get; } = new(OpcenterApps.MaterialLabeling, nameof(MaterialLabeling_LabelTemplate));

    /// <summary>
    /// Queries the MaterialLabeling_LabelType entity set.
    /// </summary>
    public static ODataEntitySet<MaterialLabeling_LabelType> LabelTypes { get; } = new(OpcenterApps.MaterialLabeling, nameof(MaterialLabeling_LabelType));
}
