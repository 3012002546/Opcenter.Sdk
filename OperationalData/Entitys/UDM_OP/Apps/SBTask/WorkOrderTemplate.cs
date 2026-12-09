namespace Opcenter.Sdk.OperationalData.Entitys.UDM_OP.Apps.SBTask;

/// <summary>
/// Defines a Work Order Template (see Operational Data Template entity for details).
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public class WorkOrderTemplate : Entity<WorkOrderTemplate>
{
    /// <summary>
    /// The Opcenter NId field.
    /// </summary>
    public string? NId { get; set; }

    /// <summary>
    /// The Opcenter Name field.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The Opcenter Description field.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The Opcenter IsDefault field.
    /// </summary>
    public bool? IsDefault { get; set; }

    /// <summary>
    /// The Opcenter StateMachineNId field.
    /// </summary>
    public string? StateMachineNId { get; set; }

    /// <summary>
    /// The Opcenter UserFields field.
    /// </summary>
    public List<OperationalDataTemplateUserField>? UserFields { get; set; }
}
