using EquipmentLabeling_LabelPrinter = Opcenter.Sdk.Librarys.LBM_MS.Entities.LabelPrinter;
using EquipmentLabeling_LabelTag = Opcenter.Sdk.Librarys.LBM_MS.Entities.LabelTag;
using EquipmentLabeling_LabelTemplate = Opcenter.Sdk.Librarys.LBM_MS.Entities.LabelTemplate;
using EquipmentLabeling_LabelType = Opcenter.Sdk.Librarys.LBM_MS.Entities.LabelType;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the EquipmentLabeling App.
/// </summary>
public static class EquipmentLabelingApp
{
    /// <summary>
    /// Queries the EquipmentLabeling_LabelPrinter entity set.
    /// </summary>
    public static ODataEntitySet<EquipmentLabeling_LabelPrinter> LabelPrinters { get; } = new(OpcenterApps.EquipmentLabeling, nameof(EquipmentLabeling_LabelPrinter));

    /// <summary>
    /// Queries the EquipmentLabeling_LabelTag entity set.
    /// </summary>
    public static ODataEntitySet<EquipmentLabeling_LabelTag> LabelTags { get; } = new(OpcenterApps.EquipmentLabeling, nameof(EquipmentLabeling_LabelTag));

    /// <summary>
    /// Queries the EquipmentLabeling_LabelTemplate entity set.
    /// </summary>
    public static ODataEntitySet<EquipmentLabeling_LabelTemplate> LabelTemplates { get; } = new(OpcenterApps.EquipmentLabeling, nameof(EquipmentLabeling_LabelTemplate));

    /// <summary>
    /// Queries the EquipmentLabeling_LabelType entity set.
    /// </summary>
    public static ODataEntitySet<EquipmentLabeling_LabelType> LabelTypes { get; } = new(OpcenterApps.EquipmentLabeling, nameof(EquipmentLabeling_LabelType));
}
