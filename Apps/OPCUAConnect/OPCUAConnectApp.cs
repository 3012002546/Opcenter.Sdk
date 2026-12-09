using OPCUAConnect_AutomationNode = Opcenter.Sdk.Librarys.ATN_OP.Entities.AutomationNode;
using OPCUAConnect_AutomationNodeInstance = Opcenter.Sdk.Librarys.ATN_MS.Entities.AutomationNodeInstance;
using OPCUAConnect_AutomationNodeType = Opcenter.Sdk.Librarys.ATN_MS.Entities.AutomationNodeType;
using OPCUAConnect_EquipmentConfigurationToAutomationNodeInstance = Opcenter.Sdk.Librarys.OPCUAConnect_MS.Entities.EquipmentConfigurationToAutomationNodeInstance;
using OPCUAConnect_EquipmentToAutomationNode = Opcenter.Sdk.Librarys.OPCUAConnect_OP.Entities.EquipmentToAutomationNode;
using OPCUAConnect_EquipmentTypeToAutomationNodeType = Opcenter.Sdk.Librarys.OPCUAConnect_MS.Entities.EquipmentTypeToAutomationNodeType;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the OPCUAConnect App.
/// </summary>
public static class OPCUAConnectApp
{
    /// <summary>
    /// Queries the OPCUAConnect_AutomationNodeInstance entity set.
    /// </summary>
    public static ODataEntitySet<OPCUAConnect_AutomationNodeInstance> AutomationNodeInstances { get; } = new(OpcenterApps.OPCUAConnect, nameof(OPCUAConnect_AutomationNodeInstance));

    /// <summary>
    /// Queries the OPCUAConnect_AutomationNode entity set.
    /// </summary>
    public static ODataEntitySet<OPCUAConnect_AutomationNode> AutomationNodes { get; } = new(OpcenterApps.OPCUAConnect, nameof(OPCUAConnect_AutomationNode));

    /// <summary>
    /// Queries the OPCUAConnect_AutomationNodeType entity set.
    /// </summary>
    public static ODataEntitySet<OPCUAConnect_AutomationNodeType> AutomationNodeTypes { get; } = new(OpcenterApps.OPCUAConnect, nameof(OPCUAConnect_AutomationNodeType));

    /// <summary>
    /// Queries the OPCUAConnect_EquipmentConfigurationToAutomationNodeInstance entity set.
    /// </summary>
    public static ODataEntitySet<OPCUAConnect_EquipmentConfigurationToAutomationNodeInstance> EquipmentConfigurationToAutomationNodeInstances { get; } = new(OpcenterApps.OPCUAConnect, nameof(OPCUAConnect_EquipmentConfigurationToAutomationNodeInstance));

    /// <summary>
    /// Queries the OPCUAConnect_EquipmentToAutomationNode entity set.
    /// </summary>
    public static ODataEntitySet<OPCUAConnect_EquipmentToAutomationNode> EquipmentToAutomationNodes { get; } = new(OpcenterApps.OPCUAConnect, nameof(OPCUAConnect_EquipmentToAutomationNode));

    /// <summary>
    /// Queries the OPCUAConnect_EquipmentTypeToAutomationNodeType entity set.
    /// </summary>
    public static ODataEntitySet<OPCUAConnect_EquipmentTypeToAutomationNodeType> EquipmentTypeToAutomationNodeTypes { get; } = new(OpcenterApps.OPCUAConnect, nameof(OPCUAConnect_EquipmentTypeToAutomationNodeType));
}
