using BPF_MS = Opcenter.Sdk.Librarys.BPF_MS.Entities;
using BPF_OP = Opcenter.Sdk.Librarys.BPF_OP.Entities;
using TSK_MS = Opcenter.Sdk.Librarys.TSK_MS.Entities;
using TSK_OP = Opcenter.Sdk.Librarys.TSK_OP.Entities;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the BPFlow App.
/// </summary>
public static class BPFlowApp
{
    /// <summary>
    /// Queries the ProcessContextDefinition entity set.
    /// </summary>
    public static ODataEntitySet<BPF_MS.ProcessContextDefinition> ProcessContextDefinitions { get; } = new(OpcenterApps.BPFlow, nameof(BPF_MS.ProcessContextDefinition));

    /// <summary>
    /// Queries the ProcessContextDefinitionUserField entity set.
    /// </summary>
    public static ODataEntitySet<BPF_MS.ProcessContextDefinitionUserField> ProcessContextDefinitionUserFields { get; } = new(OpcenterApps.BPFlow, nameof(BPF_MS.ProcessContextDefinitionUserField));

    /// <summary>
    /// Queries the ProcessDefinitionParameter entity set.
    /// </summary>
    public static ODataEntitySet<BPF_MS.ProcessDefinitionParameter> ProcessDefinitionParameters { get; } = new(OpcenterApps.BPFlow, nameof(BPF_MS.ProcessDefinitionParameter));

    /// <summary>
    /// Queries the ProcessDefinition entity set.
    /// </summary>
    public static ODataEntitySet<BPF_MS.ProcessDefinition> ProcessDefinitions { get; } = new(OpcenterApps.BPFlow, nameof(BPF_MS.ProcessDefinition));

    /// <summary>
    /// Queries the ProcessTemplateParameter entity set.
    /// </summary>
    public static ODataEntitySet<BPF_MS.ProcessTemplateParameter> ProcessTemplateParameters { get; } = new(OpcenterApps.BPFlow, nameof(BPF_MS.ProcessTemplateParameter));

    /// <summary>
    /// Queries the ProcessTemplate entity set.
    /// </summary>
    public static ODataEntitySet<BPF_MS.ProcessTemplate> ProcessTemplates { get; } = new(OpcenterApps.BPFlow, nameof(BPF_MS.ProcessTemplate));

    /// <summary>
    /// Queries the TaskContextDefinition entity set.
    /// </summary>
    public static ODataEntitySet<TSK_MS.TaskContextDefinition> TaskContextDefinitions { get; } = new(OpcenterApps.BPFlow, nameof(TSK_MS.TaskContextDefinition));

    /// <summary>
    /// Queries the TaskContextDefinitionUserField entity set.
    /// </summary>
    public static ODataEntitySet<TSK_MS.TaskContextDefinitionUserField> TaskContextDefinitionUserFields { get; } = new(OpcenterApps.BPFlow, nameof(TSK_MS.TaskContextDefinitionUserField));

    /// <summary>
    /// Queries the TaskDefinitionParameter entity set.
    /// </summary>
    public static ODataEntitySet<TSK_MS.TaskDefinitionParameter> TaskDefinitionParameters { get; } = new(OpcenterApps.BPFlow, nameof(TSK_MS.TaskDefinitionParameter));

    /// <summary>
    /// Queries the TaskDefinition entity set.
    /// </summary>
    public static ODataEntitySet<TSK_MS.TaskDefinition> TaskDefinitions { get; } = new(OpcenterApps.BPFlow, nameof(TSK_MS.TaskDefinition));

    /// <summary>
    /// Queries the Task entity set.
    /// </summary>
    public static ODataEntitySet<TSK_OP.Task> Tasks { get; } = new(OpcenterApps.BPFlow, nameof(TSK_OP.Task));

    /// <summary>
    /// Queries the WorkProcessContext entity set.
    /// </summary>
    public static ODataEntitySet<BPF_OP.WorkProcessContext> WorkProcessContexts { get; } = new(OpcenterApps.BPFlow, nameof(BPF_OP.WorkProcessContext));

    /// <summary>
    /// Queries the WorkProcessContextUserField entity set.
    /// </summary>
    public static ODataEntitySet<BPF_OP.WorkProcessContextUserField> WorkProcessContextUserFields { get; } = new(OpcenterApps.BPFlow, nameof(BPF_OP.WorkProcessContextUserField));

    /// <summary>
    /// Queries the WorkProcessElement entity set.
    /// </summary>
    public static ODataEntitySet<BPF_OP.WorkProcessElement> WorkProcessElements { get; } = new(OpcenterApps.BPFlow, nameof(BPF_OP.WorkProcessElement));

    /// <summary>
    /// Queries the WorkProcess entity set.
    /// </summary>
    public static ODataEntitySet<BPF_OP.WorkProcess> WorkProcesses { get; } = new(OpcenterApps.BPFlow, nameof(BPF_OP.WorkProcess));

    /// <summary>
    /// Queries the WorkProcessFlowElementToken entity set.
    /// </summary>
    public static ODataEntitySet<BPF_OP.WorkProcessFlowElementToken> WorkProcessFlowElementTokens { get; } = new(OpcenterApps.BPFlow, nameof(BPF_OP.WorkProcessFlowElementToken));

    /// <summary>
    /// Queries the WorkProcessLink entity set.
    /// </summary>
    public static ODataEntitySet<BPF_OP.WorkProcessLink> WorkProcessLinks { get; } = new(OpcenterApps.BPFlow, nameof(BPF_OP.WorkProcessLink));

    /// <summary>
    /// Queries the WorkProcessModel entity set.
    /// </summary>
    public static ODataEntitySet<BPF_OP.WorkProcessModel> WorkProcessModels { get; } = new(OpcenterApps.BPFlow, nameof(BPF_OP.WorkProcessModel));

    /// <summary>
    /// Queries the WorkProcessSequenceFlowToken entity set.
    /// </summary>
    public static ODataEntitySet<BPF_OP.WorkProcessSequenceFlowToken> WorkProcessSequenceFlowTokens { get; } = new(OpcenterApps.BPFlow, nameof(BPF_OP.WorkProcessSequenceFlowToken));

    /// <summary>
    /// Queries the WorkProcessVariable entity set.
    /// </summary>
    public static ODataEntitySet<BPF_OP.WorkProcessVariable> WorkProcessVariables { get; } = new(OpcenterApps.BPFlow, nameof(BPF_OP.WorkProcessVariable));
}
