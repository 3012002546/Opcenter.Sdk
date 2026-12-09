using StepFlow_MS = Opcenter.Sdk.Librarys.StepFlow_MS.Entities;
using StepFlow_OP = Opcenter.Sdk.Librarys.StepFlow_OP.Entities;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the StepFlow App.
/// </summary>
public static class StepFlowApp
{
    /// <summary>
    /// Queries the StepDefinition entity set.
    /// </summary>
    public static ODataEntitySet<StepFlow_MS.StepDefinition> StepDefinitions { get; } = new(OpcenterApps.StepFlow, nameof(StepFlow_MS.StepDefinition));

    /// <summary>
    /// Queries the StepDefinitionTransition entity set.
    /// </summary>
    public static ODataEntitySet<StepFlow_MS.StepDefinitionTransition> StepDefinitionTransitions { get; } = new(OpcenterApps.StepFlow, nameof(StepFlow_MS.StepDefinitionTransition));

    /// <summary>
    /// Queries the StepFlowDefinition entity set.
    /// </summary>
    public static ODataEntitySet<StepFlow_MS.StepFlowDefinition> StepFlowDefinitions { get; } = new(OpcenterApps.StepFlow, nameof(StepFlow_MS.StepFlowDefinition));

    /// <summary>
    /// Queries the StepFlow entity set.
    /// </summary>
    public static ODataEntitySet<StepFlow_OP.StepFlow> StepFlows { get; } = new(OpcenterApps.StepFlow, nameof(StepFlow_OP.StepFlow));

    /// <summary>
    /// Queries the Step entity set.
    /// </summary>
    public static ODataEntitySet<StepFlow_OP.Step> Steps { get; } = new(OpcenterApps.StepFlow, nameof(StepFlow_OP.Step));

    /// <summary>
    /// Queries the StepTemplate entity set.
    /// </summary>
    public static ODataEntitySet<StepFlow_MS.StepTemplate> StepTemplates { get; } = new(OpcenterApps.StepFlow, nameof(StepFlow_MS.StepTemplate));

    /// <summary>
    /// Queries the StepTemplateTransition entity set.
    /// </summary>
    public static ODataEntitySet<StepFlow_MS.StepTemplateTransition> StepTemplateTransitions { get; } = new(OpcenterApps.StepFlow, nameof(StepFlow_MS.StepTemplateTransition));

    /// <summary>
    /// Queries the StepTransition entity set.
    /// </summary>
    public static ODataEntitySet<StepFlow_OP.StepTransition> StepTransitions { get; } = new(OpcenterApps.StepFlow, nameof(StepFlow_OP.StepTransition));
}
