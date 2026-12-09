using CHR_OPCUA_MS = Opcenter.Sdk.Librarys.CHR_OPCUA_MS.Entities;
using WIForOPCUA_AutomationChannel = Opcenter.Sdk.Librarys.ATN_MS.Entities.AutomationChannel;
using WIForOPCUA_AutomationNodeInstance = Opcenter.Sdk.Librarys.ATN_MS.Entities.AutomationNodeInstance;
using WIForOPCUA_AutomationNodeInstanceParameter = Opcenter.Sdk.Librarys.ATN_MS.Entities.AutomationNodeInstanceParameter;
using WIForOPCUA_AutomationNodeType = Opcenter.Sdk.Librarys.ATN_MS.Entities.AutomationNodeType;
using WIForOPCUA_AutomationNodeTypeParameter = Opcenter.Sdk.Librarys.ATN_MS.Entities.AutomationNodeTypeParameter;
using WIForOPCUA_EquipmentConfigurationToAutomationNodeInstance = Opcenter.Sdk.Librarys.OPCUAConnect_MS.Entities.EquipmentConfigurationToAutomationNodeInstance;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the WIForOPCUA App.
/// </summary>
public static class WIForOPCUAApp
{
    /// <summary>
    /// Queries the WIForOPCUA_AutomationChannel entity set.
    /// </summary>
    public static ODataEntitySet<WIForOPCUA_AutomationChannel> AutomationChannels { get; } = new(OpcenterApps.WIForOPCUA, nameof(WIForOPCUA_AutomationChannel));

    /// <summary>
    /// Queries the WIForOPCUA_AutomationNodeInstanceParameter entity set.
    /// </summary>
    public static ODataEntitySet<WIForOPCUA_AutomationNodeInstanceParameter> AutomationNodeInstanceParameters { get; } = new(OpcenterApps.WIForOPCUA, nameof(WIForOPCUA_AutomationNodeInstanceParameter));

    /// <summary>
    /// Queries the WIForOPCUA_AutomationNodeInstance entity set.
    /// </summary>
    public static ODataEntitySet<WIForOPCUA_AutomationNodeInstance> AutomationNodeInstances { get; } = new(OpcenterApps.WIForOPCUA, nameof(WIForOPCUA_AutomationNodeInstance));

    /// <summary>
    /// Queries the WIForOPCUA_AutomationNodeTypeParameter entity set.
    /// </summary>
    public static ODataEntitySet<WIForOPCUA_AutomationNodeTypeParameter> AutomationNodeTypeParameters { get; } = new(OpcenterApps.WIForOPCUA, nameof(WIForOPCUA_AutomationNodeTypeParameter));

    /// <summary>
    /// Queries the WIForOPCUA_AutomationNodeType entity set.
    /// </summary>
    public static ODataEntitySet<WIForOPCUA_AutomationNodeType> AutomationNodeTypes { get; } = new(OpcenterApps.WIForOPCUA, nameof(WIForOPCUA_AutomationNodeType));

    /// <summary>
    /// Queries the WIForOPCUA_EquipmentConfigurationToAutomationNodeInstance entity set.
    /// </summary>
    public static ODataEntitySet<WIForOPCUA_EquipmentConfigurationToAutomationNodeInstance> EquipmentConfigurationToAutomationNodeInstances { get; } = new(OpcenterApps.WIForOPCUA, nameof(WIForOPCUA_EquipmentConfigurationToAutomationNodeInstance));

    /// <summary>
    /// Queries the WIForOPCUA_CharacteristicRepresentationAutomationNodeInstance entity set.
    /// </summary>
    public static ODataEntitySet<CHR_OPCUA_MS.WIForOPCUA_CharacteristicRepresentationAutomationNodeInstance> WIForOPCUA_CharacteristicRepresentationAutomationNodeInstances { get; } = new(OpcenterApps.WIForOPCUA, nameof(CHR_OPCUA_MS.WIForOPCUA_CharacteristicRepresentationAutomationNodeInstance));
}
