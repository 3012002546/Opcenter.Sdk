using PIEquipment_ContextAliasAssociationWithEntity = Opcenter.Sdk.Librarys.ProductionHistory_MS.Entities.ContextAliasAssociationWithEntity;
using PIEquipment_EquipmentOperationTracking = Opcenter.Sdk.Librarys.PITnT_OP.Entities.EquipmentOperationTracking;
using PIEquipment_EquipmentOperationTrackingProperty = Opcenter.Sdk.Librarys.PITnT_OP.Entities.EquipmentOperationTrackingProperty;
using PIEquipment_EquipmentOperationTrackingPropertyAttribute = Opcenter.Sdk.Librarys.PITnT_OP.Entities.EquipmentOperationTrackingPropertyAttribute;
using PIEquipment_MS = Opcenter.Sdk.Librarys.PIEquipment_MS.Entities;
using PIEquipment_Material = Opcenter.Sdk.Librarys.MAT_MS.Entities.Material;
using PIEquipment_MaterialGroup = Opcenter.Sdk.Librarys.MAT_MS.Entities.MaterialGroup;
using PIEquipment_TaskContextDefinition = Opcenter.Sdk.Librarys.TSK_MS.Entities.TaskContextDefinition;
using PIEquipment_TaskDefinition = Opcenter.Sdk.Librarys.TSK_MS.Entities.TaskDefinition;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the PIEquipment App.
/// </summary>
public static class PIEquipmentApp
{
    /// <summary>
    /// Queries the PIEquipment_ContextAliasAssociationWithEntity entity set.
    /// </summary>
    public static ODataEntitySet<PIEquipment_ContextAliasAssociationWithEntity> ContextAliasAssociationWithEntities { get; } = new(OpcenterApps.PIEquipment, nameof(PIEquipment_ContextAliasAssociationWithEntity));

    /// <summary>
    /// Queries the PIEquipment_EquipmentOperationTrackingProperty entity set.
    /// </summary>
    public static ODataEntitySet<PIEquipment_EquipmentOperationTrackingProperty> EquipmentOperationTrackingProperties { get; } = new(OpcenterApps.PIEquipment, nameof(PIEquipment_EquipmentOperationTrackingProperty));

    /// <summary>
    /// Queries the PIEquipment_EquipmentOperationTrackingPropertyAttribute entity set.
    /// </summary>
    public static ODataEntitySet<PIEquipment_EquipmentOperationTrackingPropertyAttribute> EquipmentOperationTrackingPropertyAttributes { get; } = new(OpcenterApps.PIEquipment, nameof(PIEquipment_EquipmentOperationTrackingPropertyAttribute));

    /// <summary>
    /// Queries the PIEquipment_EquipmentOperationTracking entity set.
    /// </summary>
    public static ODataEntitySet<PIEquipment_EquipmentOperationTracking> EquipmentOperationTrackings { get; } = new(OpcenterApps.PIEquipment, nameof(PIEquipment_EquipmentOperationTracking));

    /// <summary>
    /// Queries the PIEquipment_MaterialGroup entity set.
    /// </summary>
    public static ODataEntitySet<PIEquipment_MaterialGroup> MaterialGroups { get; } = new(OpcenterApps.PIEquipment, nameof(PIEquipment_MaterialGroup));

    /// <summary>
    /// Queries the PIEquipment_Material entity set.
    /// </summary>
    public static ODataEntitySet<PIEquipment_Material> Materials { get; } = new(OpcenterApps.PIEquipment, nameof(PIEquipment_Material));

    /// <summary>
    /// Queries the PIEquipment_MaterialBehaviorType entity set.
    /// </summary>
    public static ODataEntitySet<PIEquipment_MS.PIEquipment_MaterialBehaviorType> PIEquipment_MaterialBehaviorTypes { get; } = new(OpcenterApps.PIEquipment, nameof(PIEquipment_MS.PIEquipment_MaterialBehaviorType));

    /// <summary>
    /// Queries the PIEquipment_TaskContextDefinition entity set.
    /// </summary>
    public static ODataEntitySet<PIEquipment_TaskContextDefinition> TaskContextDefinitions { get; } = new(OpcenterApps.PIEquipment, nameof(PIEquipment_TaskContextDefinition));

    /// <summary>
    /// Queries the PIEquipment_TaskDefinition entity set.
    /// </summary>
    public static ODataEntitySet<PIEquipment_TaskDefinition> TaskDefinitions { get; } = new(OpcenterApps.PIEquipment, nameof(PIEquipment_TaskDefinition));
}
