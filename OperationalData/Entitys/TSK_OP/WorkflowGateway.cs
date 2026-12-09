namespace Opcenter.Sdk.OperationalData.Entitys.TSK_OP;

/// <summary>
/// FOR INTERNAL USE ONLY.
/// </summary>
[OpcenterApp(OpcenterApps.Task)]
public class WorkflowGateway : Entity<WorkflowGateway>
{
    /// <summary>
    /// The natural key identifier of the Workflow Gateway. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The count of the 'Continue' token. Default: 0
    /// </summary>
    public int ContinueCount { get; set; }

    /// <summary>
    /// The count of the 'Block' token. Default: 0
    /// </summary>
    public int BlockCount { get; set; }

    /// <summary>
    /// The count of the 'Sibling' token. Default: 0
    /// </summary>
    public int SiblingCount { get; set; }
}
