namespace Opcenter.Sdk.OperationalData.Entitys.CHR_OP.Apps.PICore;

/// <summary>
/// The Containers associated with the Inspection Execution Engine.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class PartBasedChrReprContainer : Entity<PartBasedChrReprContainer>
{
    /// <summary>
    /// The natural identifier of the related Container. Maximum length: 255
    /// </summary>
    public string? ContainerNId { get; set; }

    /// <summary>
    /// The Opcenter TimeBasedInspectionExecutionEngine field.
    /// </summary>
    public List<TimeBasedInspectionExecutionEngine>? TimeBasedInspectionExecutionEngine { get; set; }
}
