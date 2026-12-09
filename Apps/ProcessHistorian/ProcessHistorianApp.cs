using ATN_MS = Opcenter.Sdk.Librarys.ATN_MS.Entities;
using ProcessHistorian_OP = Opcenter.Sdk.Librarys.ProcessHistorian_OP.Entities;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the ProcessHistorian App.
/// </summary>
public static class ProcessHistorianApp
{
    /// <summary>
    /// Queries the AutomationNodeInstanceParameter entity set.
    /// </summary>
    public static ODataEntitySet<ATN_MS.AutomationNodeInstanceParameter> AutomationNodeInstanceParameters { get; } = new(OpcenterApps.ProcessHistorian, nameof(ATN_MS.AutomationNodeInstanceParameter));

    /// <summary>
    /// Queries the AutomationNodeInstance entity set.
    /// </summary>
    public static ODataEntitySet<ATN_MS.AutomationNodeInstance> AutomationNodeInstances { get; } = new(OpcenterApps.ProcessHistorian, nameof(ATN_MS.AutomationNodeInstance));

    /// <summary>
    /// Queries the AutomationNodeTypeParameter entity set.
    /// </summary>
    public static ODataEntitySet<ATN_MS.AutomationNodeTypeParameter> AutomationNodeTypeParameters { get; } = new(OpcenterApps.ProcessHistorian, nameof(ATN_MS.AutomationNodeTypeParameter));

    /// <summary>
    /// Queries the AutomationNodeType entity set.
    /// </summary>
    public static ODataEntitySet<ATN_MS.AutomationNodeType> AutomationNodeTypes { get; } = new(OpcenterApps.ProcessHistorian, nameof(ATN_MS.AutomationNodeType));

    /// <summary>
    /// Queries the HistorianContextHistory entity set.
    /// </summary>
    public static ODataEntitySet<ProcessHistorian_OP.HistorianContextHistory> HistorianContextHistories { get; } = new(OpcenterApps.ProcessHistorian, nameof(ProcessHistorian_OP.HistorianContextHistory));
}
