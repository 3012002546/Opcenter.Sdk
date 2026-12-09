using EQU_MS = Opcenter.Sdk.Librarys.EQU_MS.Entities;
using EQU_OP = Opcenter.Sdk.Librarys.EQU_OP.Entities;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the Equipment App.
/// </summary>
public static class EquipmentApp
{
    /// <summary>
    /// Queries the EquipmentConfigurationProperty entity set.
    /// </summary>
    public static ODataEntitySet<EQU_MS.EquipmentConfigurationProperty> EquipmentConfigurationProperties { get; } = new(OpcenterApps.Equipment, nameof(EQU_MS.EquipmentConfigurationProperty));

    /// <summary>
    /// Queries the EquipmentConfigurationPropertyAttribute entity set.
    /// </summary>
    public static ODataEntitySet<EQU_MS.EquipmentConfigurationPropertyAttribute> EquipmentConfigurationPropertyAttributes { get; } = new(OpcenterApps.Equipment, nameof(EQU_MS.EquipmentConfigurationPropertyAttribute));

    /// <summary>
    /// Queries the EquipmentConfiguration entity set.
    /// </summary>
    public static ODataEntitySet<EQU_MS.EquipmentConfiguration> EquipmentConfigurations { get; } = new(OpcenterApps.Equipment, nameof(EQU_MS.EquipmentConfiguration));

    /// <summary>
    /// Queries the EquipmentConfigurationStateMachine entity set.
    /// </summary>
    public static ODataEntitySet<EQU_MS.EquipmentConfigurationStateMachine> EquipmentConfigurationStateMachines { get; } = new(OpcenterApps.Equipment, nameof(EQU_MS.EquipmentConfigurationStateMachine));

    /// <summary>
    /// Queries the EquipmentGraphConfiguration entity set.
    /// </summary>
    public static ODataEntitySet<EQU_MS.EquipmentGraphConfiguration> EquipmentGraphConfigurations { get; } = new(OpcenterApps.Equipment, nameof(EQU_MS.EquipmentGraphConfiguration));

    /// <summary>
    /// Queries the EquipmentGraphLinkConfiguration entity set.
    /// </summary>
    public static ODataEntitySet<EQU_MS.EquipmentGraphLinkConfiguration> EquipmentGraphLinkConfigurations { get; } = new(OpcenterApps.Equipment, nameof(EQU_MS.EquipmentGraphLinkConfiguration));

    /// <summary>
    /// Queries the EquipmentGraphLink entity set.
    /// </summary>
    public static ODataEntitySet<EQU_OP.EquipmentGraphLink> EquipmentGraphLinks { get; } = new(OpcenterApps.Equipment, nameof(EQU_OP.EquipmentGraphLink));

    /// <summary>
    /// Queries the EquipmentGraphNodeConfiguration entity set.
    /// </summary>
    public static ODataEntitySet<EQU_MS.EquipmentGraphNodeConfiguration> EquipmentGraphNodeConfigurations { get; } = new(OpcenterApps.Equipment, nameof(EQU_MS.EquipmentGraphNodeConfiguration));

    /// <summary>
    /// Queries the EquipmentGraphNode entity set.
    /// </summary>
    public static ODataEntitySet<EQU_OP.EquipmentGraphNode> EquipmentGraphNodes { get; } = new(OpcenterApps.Equipment, nameof(EQU_OP.EquipmentGraphNode));

    /// <summary>
    /// Queries the EquipmentGraphType entity set.
    /// </summary>
    public static ODataEntitySet<EQU_MS.EquipmentGraphType> EquipmentGraphTypes { get; } = new(OpcenterApps.Equipment, nameof(EQU_MS.EquipmentGraphType));

    /// <summary>
    /// Queries the EquipmentGroupConfiguration entity set.
    /// </summary>
    public static ODataEntitySet<EQU_MS.EquipmentGroupConfiguration> EquipmentGroupConfigurations { get; } = new(OpcenterApps.Equipment, nameof(EQU_MS.EquipmentGroupConfiguration));

    /// <summary>
    /// Queries the EquipmentGroup entity set.
    /// </summary>
    public static ODataEntitySet<EQU_OP.EquipmentGroup> EquipmentGroups { get; } = new(OpcenterApps.Equipment, nameof(EQU_OP.EquipmentGroup));

    /// <summary>
    /// Queries the EquipmentLevel entity set.
    /// </summary>
    public static ODataEntitySet<EQU_MS.EquipmentLevel> EquipmentLevels { get; } = new(OpcenterApps.Equipment, nameof(EQU_MS.EquipmentLevel));

    /// <summary>
    /// Queries the EquipmentProperty entity set.
    /// </summary>
    public static ODataEntitySet<EQU_OP.EquipmentProperty> EquipmentProperties { get; } = new(OpcenterApps.Equipment, nameof(EQU_OP.EquipmentProperty));

    /// <summary>
    /// Queries the EquipmentPropertyAttribute entity set.
    /// </summary>
    public static ODataEntitySet<EQU_OP.EquipmentPropertyAttribute> EquipmentPropertyAttributes { get; } = new(OpcenterApps.Equipment, nameof(EQU_OP.EquipmentPropertyAttribute));

    /// <summary>
    /// Queries the Equipment entity set.
    /// </summary>
    public static ODataEntitySet<EQU_OP.Equipment> Equipments { get; } = new(OpcenterApps.Equipment, nameof(EQU_OP.Equipment));

    /// <summary>
    /// Queries the EquipmentStateMachine entity set.
    /// </summary>
    public static ODataEntitySet<EQU_OP.EquipmentStateMachine> EquipmentStateMachines { get; } = new(OpcenterApps.Equipment, nameof(EQU_OP.EquipmentStateMachine));

    /// <summary>
    /// Queries the EquipmentTypeProperty entity set.
    /// </summary>
    public static ODataEntitySet<EQU_MS.EquipmentTypeProperty> EquipmentTypeProperties { get; } = new(OpcenterApps.Equipment, nameof(EQU_MS.EquipmentTypeProperty));

    /// <summary>
    /// Queries the EquipmentTypePropertyAttribute entity set.
    /// </summary>
    public static ODataEntitySet<EQU_MS.EquipmentTypePropertyAttribute> EquipmentTypePropertyAttributes { get; } = new(OpcenterApps.Equipment, nameof(EQU_MS.EquipmentTypePropertyAttribute));

    /// <summary>
    /// Queries the EquipmentType entity set.
    /// </summary>
    public static ODataEntitySet<EQU_MS.EquipmentType> EquipmentTypes { get; } = new(OpcenterApps.Equipment, nameof(EQU_MS.EquipmentType));

    /// <summary>
    /// Queries the EquipmentTypeStateMachine entity set.
    /// </summary>
    public static ODataEntitySet<EQU_MS.EquipmentTypeStateMachine> EquipmentTypeStateMachines { get; } = new(OpcenterApps.Equipment, nameof(EQU_MS.EquipmentTypeStateMachine));
}
