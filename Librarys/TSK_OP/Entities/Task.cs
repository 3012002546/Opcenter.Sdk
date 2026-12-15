using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.TSK_OP.Reading;
using Opcenter.Sdk.Librarys.UDM_RF.Reading;

namespace Opcenter.Sdk.Librarys.TSK_OP.Entities;

/// <summary>
/// Defines a task during the runtime phase.
/// </summary>
[OpcenterApp(OpcenterApps.Task)]
public class Task : Entity<Task>
{
    private List<TaskFacet>? _facets;

    /// <summary>
    /// The natural key identifier of the Task. Maximum length: 255 Part of the logical key in the Opcenter
    /// model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Task.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Task.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The natural key identifier of the Task Type. Maximum length: 255
    /// </summary>
    public string? TaskTypeNId { get; set; }

    /// <summary>
    /// The custom UI used for the execution of the task. Maximum length: 255
    /// </summary>
    public string? TaskUI { get; set; }

    /// <summary>
    /// The custom message displayed when an error occurrs during execution of the Task. Maximum length: 255
    /// </summary>
    public string? TaskMessageUI { get; set; }

    /// <summary>
    /// The natural key identifier of the Task Definition. Maximum length: 255
    /// </summary>
    public string? TaskDefinitionNId { get; set; }

    /// <summary>
    /// The revision of the Task Definition related to the Task.
    /// </summary>
    public string? TaskDefinitionRevision { get; set; }

    /// <summary>
    /// The status of the Task.
    /// </summary>
    public StatusType? Status { get; set; }

    /// <summary>
    /// Data that identifies a task within a Task Flow.
    /// </summary>
    public TaskFlowType_Siemens_SimaticIT_OperationalData_TSK_OP_OPModel_Types? TaskFlow { get; set; }

    /// <summary>
    /// The custom UI to be used for creating editing or view a specific Task. Maximum length: 255
    /// </summary>
    public string? TaskInstanceUI { get; set; }

    /// <summary>
    /// The icon used to rapresents a Task in Operator Task Administration. Maximum length: 255
    /// </summary>
    public string? TaskTypeIcon { get; set; }

    /// <summary>
    /// The natural key identifier of the Equipment. Maximum length: 255
    /// </summary>
    public string? EquipmentNId { get; set; }

    /// <summary>
    /// The value of the Error Count to be set. Default: 0
    /// </summary>
    public int? ErrorCount { get; set; }

    /// <summary>
    /// Defines if the Task can be skipped. The default value is True.
    /// </summary>
    public bool? IsSkippable { get; set; }

    /// <summary>
    /// The Opcenter Contexts field.
    /// </summary>
    [PublishedIn(OpcenterApps.OPCTasks, OpcenterApps.Task, OpcenterApps.WITask)]
    public List<TaskContext>? Contexts { get; set; }

    /// <summary>
    /// The Opcenter TaskParameters field.
    /// </summary>
    [PublishedIn(OpcenterApps.OPCTasks, OpcenterApps.PICore, OpcenterApps.SBTask, OpcenterApps.Task, OpcenterApps.UDM, OpcenterApps.WITask)]
    public List<TaskParameter>? TaskParameters { get; set; }

    /// <summary>
    /// The facets loaded for this Task. Use OfType to select a particular extension.
    /// </summary>
    [JsonIgnore]
    [PublishedIn(OpcenterApps.BPFlow, OpcenterApps.PICore, OpcenterApps.SBTask, OpcenterApps.Task, OpcenterApps.UDM)]
    public List<TaskFacet>? Facets
    {
        get => _facets;
        set => _facets = Facet<Task>.Attach(this, value);
    }
}
