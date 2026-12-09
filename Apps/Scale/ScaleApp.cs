using Scale_EquipmentConfigurationToAutomationNodeInstance = Opcenter.Sdk.Librarys.OPCUAConnect_MS.Entities.EquipmentConfigurationToAutomationNodeInstance;
using Scale_EquipmentToAutomationNode = Opcenter.Sdk.Librarys.OPCUAConnect_OP.Entities.EquipmentToAutomationNode;
using Scale_EquipmentTypeToAutomationNodeType = Opcenter.Sdk.Librarys.OPCUAConnect_MS.Entities.EquipmentTypeToAutomationNodeType;
using Scale_MS = Opcenter.Sdk.Librarys.Scale_MS.Entities;
using Scale_OP = Opcenter.Sdk.Librarys.Scale_OP.Entities;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the Scale App.
/// </summary>
public static class ScaleApp
{
    /// <summary>
    /// Queries the Scale_EquipmentConfigurationToAutomationNodeInstance entity set.
    /// </summary>
    public static ODataEntitySet<Scale_EquipmentConfigurationToAutomationNodeInstance> EquipmentConfigurationToAutomationNodeInstances { get; } = new(OpcenterApps.Scale, nameof(Scale_EquipmentConfigurationToAutomationNodeInstance));

    /// <summary>
    /// Queries the Scale_EquipmentToAutomationNode entity set.
    /// </summary>
    public static ODataEntitySet<Scale_EquipmentToAutomationNode> EquipmentToAutomationNodes { get; } = new(OpcenterApps.Scale, nameof(Scale_EquipmentToAutomationNode));

    /// <summary>
    /// Queries the Scale_EquipmentTypeToAutomationNodeType entity set.
    /// </summary>
    public static ODataEntitySet<Scale_EquipmentTypeToAutomationNodeType> EquipmentTypeToAutomationNodeTypes { get; } = new(OpcenterApps.Scale, nameof(Scale_EquipmentTypeToAutomationNodeType));

    /// <summary>
    /// Queries the Scale_ScaleRangeConfiguration entity set.
    /// </summary>
    public static ODataEntitySet<Scale_MS.Scale_ScaleRangeConfiguration> Scale_ScaleRangeConfigurations { get; } = new(OpcenterApps.Scale, nameof(Scale_MS.Scale_ScaleRangeConfiguration));

    /// <summary>
    /// Queries the Scale_ScaleRange entity set.
    /// </summary>
    public static ODataEntitySet<Scale_OP.Scale_ScaleRange> Scale_ScaleRanges { get; } = new(OpcenterApps.Scale, nameof(Scale_OP.Scale_ScaleRange));
}
