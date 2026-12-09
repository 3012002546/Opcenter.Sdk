namespace Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Contracts;

/// <summary>
/// The parameter type of the activation status.
/// </summary>
public class ActivationStatusParameterType
{
    /// <summary>
    /// The Automation Node has been created, modified or deleted but the operation has not been activated
    /// yet.
    /// </summary>
    public bool Dirty { get; set; }

    /// <summary>
    /// The approved Automation Node has been activated.
    /// </summary>
    public bool Activated { get; set; }

    /// <summary>
    /// The Automation Node has been created, modified or deleted, the operation has been approved and is
    /// ready to be activated.
    /// </summary>
    public bool Ready { get; set; }

    /// <summary>
    /// The Automation Node has been marked for deletion and the Automation Gateway Server has to be aligned.
    /// </summary>
    public bool Dismissed { get; set; }

    /// <summary>
    /// The time the activate is confirmed.
    /// </summary>
    public DateTimeOffset ConfirmedOn { get; set; }
}
