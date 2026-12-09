using ATN_MS = Opcenter.Sdk.Librarys.ATN_MS.Entities;
using ATN_OP = Opcenter.Sdk.Librarys.ATN_OP.Entities;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the Automation App.
/// </summary>
public static class AutomationApp
{
    /// <summary>
    /// Queries the AcquisitionCycle entity set.
    /// </summary>
    public static ODataEntitySet<ATN_MS.AcquisitionCycle> AcquisitionCycles { get; } = new(OpcenterApps.Automation, nameof(ATN_MS.AcquisitionCycle));

    /// <summary>
    /// Queries the ActivationHistory entity set.
    /// </summary>
    public static ODataEntitySet<ATN_MS.ActivationHistory> ActivationHistories { get; } = new(OpcenterApps.Automation, nameof(ATN_MS.ActivationHistory));

    /// <summary>
    /// Queries the AutomationChannel entity set.
    /// </summary>
    public static ODataEntitySet<ATN_MS.AutomationChannel> AutomationChannels { get; } = new(OpcenterApps.Automation, nameof(ATN_MS.AutomationChannel));

    /// <summary>
    /// Queries the AutomationNodeInstanceParameter entity set.
    /// </summary>
    public static ODataEntitySet<ATN_MS.AutomationNodeInstanceParameter> AutomationNodeInstanceParameters { get; } = new(OpcenterApps.Automation, nameof(ATN_MS.AutomationNodeInstanceParameter));

    /// <summary>
    /// Queries the AutomationNodeInstance entity set.
    /// </summary>
    public static ODataEntitySet<ATN_MS.AutomationNodeInstance> AutomationNodeInstances { get; } = new(OpcenterApps.Automation, nameof(ATN_MS.AutomationNodeInstance));

    /// <summary>
    /// Queries the AutomationNode entity set.
    /// </summary>
    public static ODataEntitySet<ATN_OP.AutomationNode> AutomationNodes { get; } = new(OpcenterApps.Automation, nameof(ATN_OP.AutomationNode));

    /// <summary>
    /// Queries the AutomationNodeTypeParameter entity set.
    /// </summary>
    public static ODataEntitySet<ATN_MS.AutomationNodeTypeParameter> AutomationNodeTypeParameters { get; } = new(OpcenterApps.Automation, nameof(ATN_MS.AutomationNodeTypeParameter));

    /// <summary>
    /// Queries the AutomationNodeType entity set.
    /// </summary>
    public static ODataEntitySet<ATN_MS.AutomationNodeType> AutomationNodeTypes { get; } = new(OpcenterApps.Automation, nameof(ATN_MS.AutomationNodeType));
}
