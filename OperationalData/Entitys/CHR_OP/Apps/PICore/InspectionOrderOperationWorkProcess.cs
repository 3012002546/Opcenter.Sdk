namespace Opcenter.Sdk.OperationalData.Entitys.CHR_OP.Apps.PICore;

/// <summary>
/// Represents the information on the WorkProcess associated with the Inspection Order Operation.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class InspectionOrderOperationWorkProcess : Entity<InspectionOrderOperationWorkProcess>
{
    /// <summary>
    /// The natural identifier of the Process Definition. Maximum length: 255
    /// </summary>
    public string? ProcessDefinitionNId { get; set; }

    /// <summary>
    /// The revision of the Process Definition. Maximum length: 255
    /// </summary>
    public string? ProcessDefinitionRevision { get; set; }

    /// <summary>
    /// The natural identifier of the Inspection Order Operation. Maximum length: 255 Part of the logical key
    /// in the Opcenter model.
    /// </summary>
    public string InspectionOrderOperationNId { get; set; } = string.Empty;

    /// <summary>
    /// A flag to indicate whether a Sample is created. The system uses this flag to reduce the inspection
    /// execution engine counter. Such as, when a Sample is created the flag is set to True and the counter is
    /// reduced. For workflows where Sample is not getting created, the flag is set to False and the counter
    /// is reduced when the Work Process completes.
    /// </summary>
    public bool? IsSampleCreated { get; set; }

    /// <summary>
    /// Natural Identifier of Runtime Characteristic Container. Maximum length: 255
    /// </summary>
    public string? RuntimeCharacteristicRepresentationContainerNId { get; set; }

    /// <summary>
    /// The identifier of the Work Process.
    /// </summary>
    public Guid WorkProcessId { get; set; }

    /// <summary>
    /// A unique identifier for a chain of commands that get triggered for executing an inspection engine when
    /// inspection frequency (Part based, Unit based or Time based), Manufacturing Equipment and Referenced
    /// Material are same across Inspection Operations. Part of the logical key in the Opcenter model.
    /// </summary>
    public Guid TriggeredCommandChainId { get; set; }

    /// <summary>
    /// A count that specifies the number of inspections happened when inspection frequency, Manufacturing
    /// Equipment and Referenced Material are same across Inspection Operations. Part of the logical key in
    /// the Opcenter model.
    /// </summary>
    public int InspectionCounter { get; set; }
}
