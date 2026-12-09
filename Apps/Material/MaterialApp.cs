using EQU_OP = Opcenter.Sdk.Librarys.EQU_OP.Entities;
using MAT_MS = Opcenter.Sdk.Librarys.MAT_MS.Entities;
using MAT_OP = Opcenter.Sdk.Librarys.MAT_OP.Entities;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the Material App.
/// </summary>
public static class MaterialApp
{
    /// <summary>
    /// Queries the Equipment entity set.
    /// </summary>
    public static ODataEntitySet<EQU_OP.Equipment> Equipments { get; } = new(OpcenterApps.Material, nameof(EQU_OP.Equipment));

    /// <summary>
    /// Queries the MaterialGroup entity set.
    /// </summary>
    public static ODataEntitySet<MAT_MS.MaterialGroup> MaterialGroups { get; } = new(OpcenterApps.Material, nameof(MAT_MS.MaterialGroup));

    /// <summary>
    /// Queries the MaterialLotProperty entity set.
    /// </summary>
    public static ODataEntitySet<MAT_OP.MaterialLotProperty> MaterialLotProperties { get; } = new(OpcenterApps.Material, nameof(MAT_OP.MaterialLotProperty));

    /// <summary>
    /// Queries the MaterialLot entity set.
    /// </summary>
    public static ODataEntitySet<MAT_OP.MaterialLot> MaterialLots { get; } = new(OpcenterApps.Material, nameof(MAT_OP.MaterialLot));

    /// <summary>
    /// Queries the MaterialLotTemplateProperty entity set.
    /// </summary>
    public static ODataEntitySet<MAT_OP.MaterialLotTemplateProperty> MaterialLotTemplateProperties { get; } = new(OpcenterApps.Material, nameof(MAT_OP.MaterialLotTemplateProperty));

    /// <summary>
    /// Queries the MaterialLotTemplate entity set.
    /// </summary>
    public static ODataEntitySet<MAT_OP.MaterialLotTemplate> MaterialLotTemplates { get; } = new(OpcenterApps.Material, nameof(MAT_OP.MaterialLotTemplate));

    /// <summary>
    /// Queries the MaterialProperty entity set.
    /// </summary>
    public static ODataEntitySet<MAT_MS.MaterialProperty> MaterialProperties { get; } = new(OpcenterApps.Material, nameof(MAT_MS.MaterialProperty));

    /// <summary>
    /// Queries the Material entity set.
    /// </summary>
    public static ODataEntitySet<MAT_MS.Material> Materials { get; } = new(OpcenterApps.Material, nameof(MAT_MS.Material));

    /// <summary>
    /// Queries the MaterialTemplateProperty entity set.
    /// </summary>
    public static ODataEntitySet<MAT_MS.MaterialTemplateProperty> MaterialTemplateProperties { get; } = new(OpcenterApps.Material, nameof(MAT_MS.MaterialTemplateProperty));

    /// <summary>
    /// Queries the MaterialTemplate entity set.
    /// </summary>
    public static ODataEntitySet<MAT_MS.MaterialTemplate> MaterialTemplates { get; } = new(OpcenterApps.Material, nameof(MAT_MS.MaterialTemplate));

    /// <summary>
    /// Queries the MaterialTrackingUnitAggregateProperty entity set.
    /// </summary>
    public static ODataEntitySet<MAT_OP.MaterialTrackingUnitAggregateProperty> MaterialTrackingUnitAggregateProperties { get; } = new(OpcenterApps.Material, nameof(MAT_OP.MaterialTrackingUnitAggregateProperty));

    /// <summary>
    /// Queries the MaterialTrackingUnitAggregate entity set.
    /// </summary>
    public static ODataEntitySet<MAT_OP.MaterialTrackingUnitAggregate> MaterialTrackingUnitAggregates { get; } = new(OpcenterApps.Material, nameof(MAT_OP.MaterialTrackingUnitAggregate));

    /// <summary>
    /// Queries the MaterialTrackingUnitAggregateTemplateProperty entity set.
    /// </summary>
    public static ODataEntitySet<MAT_OP.MaterialTrackingUnitAggregateTemplateProperty> MaterialTrackingUnitAggregateTemplateProperties { get; } = new(OpcenterApps.Material, nameof(MAT_OP.MaterialTrackingUnitAggregateTemplateProperty));

    /// <summary>
    /// Queries the MaterialTrackingUnitAggregateTemplate entity set.
    /// </summary>
    public static ODataEntitySet<MAT_OP.MaterialTrackingUnitAggregateTemplate> MaterialTrackingUnitAggregateTemplates { get; } = new(OpcenterApps.Material, nameof(MAT_OP.MaterialTrackingUnitAggregateTemplate));

    /// <summary>
    /// Queries the MaterialTrackingUnitProperty entity set.
    /// </summary>
    public static ODataEntitySet<MAT_OP.MaterialTrackingUnitProperty> MaterialTrackingUnitProperties { get; } = new(OpcenterApps.Material, nameof(MAT_OP.MaterialTrackingUnitProperty));

    /// <summary>
    /// Queries the MaterialTrackingUnit entity set.
    /// </summary>
    public static ODataEntitySet<MAT_OP.MaterialTrackingUnit> MaterialTrackingUnits { get; } = new(OpcenterApps.Material, nameof(MAT_OP.MaterialTrackingUnit));

    /// <summary>
    /// Queries the MaterialTrackingUnitTemplateProperty entity set.
    /// </summary>
    public static ODataEntitySet<MAT_OP.MaterialTrackingUnitTemplateProperty> MaterialTrackingUnitTemplateProperties { get; } = new(OpcenterApps.Material, nameof(MAT_OP.MaterialTrackingUnitTemplateProperty));

    /// <summary>
    /// Queries the MaterialTrackingUnitTemplate entity set.
    /// </summary>
    public static ODataEntitySet<MAT_OP.MaterialTrackingUnitTemplate> MaterialTrackingUnitTemplates { get; } = new(OpcenterApps.Material, nameof(MAT_OP.MaterialTrackingUnitTemplate));
}
