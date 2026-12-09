namespace Opcenter.Sdk.MasterData.Entitys.TSK_MS.Apps.SearchTask;

/// <summary>
/// Defines a group of Task Definitions with common characteristics and behavior.
/// </summary>
[OpcenterApp(OpcenterApps.SearchTask)]
public class SearchTask_TaskType : Entity<SearchTask_TaskType>
{
    /// <summary>
    /// The custom UI to be used for creating editing or view a specific Task Definition. Maximum length: 255
    /// </summary>
    public string? TaskDefinitionUI { get; set; }

    /// <summary>
    /// The name assigned to the Task Type.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Task Type.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The natural key identifier of the Task Type. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The custom message displayed when an error occurs during the execution of the Task. Maximum length:
    /// 255
    /// </summary>
    public string? TaskMessageUI { get; set; }

    /// <summary>
    /// The custom UI used for the execution of the Task. Maximum length: 255
    /// </summary>
    public string? TaskUI { get; set; }

    /// <summary>
    /// The name of the type of the specialized Task Entity in the writing Model. Maximum length: 255
    /// </summary>
    public string? TaskEntityType { get; set; }

    /// <summary>
    /// The custom UI to be used for creating editing or view a specific Task. Maximum length: 255
    /// </summary>
    public string? TaskInstanceUI { get; set; }

    /// <summary>
    /// The icon used to rapresents a Task in Operator Task List. Maximum length: 25
    /// </summary>
    public string? TaskTypeIcon { get; set; }
}
